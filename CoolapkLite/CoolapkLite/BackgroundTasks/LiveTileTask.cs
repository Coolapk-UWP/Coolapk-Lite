using CoolapkLite.Common;
using CoolapkLite.Controls.DataTemplates;
using CoolapkLite.Helpers;
using CoolapkLite.Models;
using CoolapkLite.Models.Feeds;
using CoolapkLite.Models.Users;
using Microsoft.Toolkit.Uwp.Notifications;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Windows.ApplicationModel.Background;
using Windows.ApplicationModel.Resources;
using Windows.UI.Notifications;
using Windows.UI.StartScreen;
using mtuc = Microsoft.Toolkit.Uwp.Connectivity;

namespace CoolapkLite.BackgroundTasks
{
    public sealed class LiveTileTask : IBackgroundTask
    {
        void IBackgroundTask.Run(IBackgroundTaskInstance taskInstance) => Run(taskInstance);

        public static async void Run(IBackgroundTaskInstance taskInstance)
        {
            BackgroundTaskDeferral deferral = taskInstance.GetDeferral();
            try
            {
                await UpdateTileAsync();
            }
            catch (Exception ex)
            {
                SettingsHelper.LogManager.GetLogger(nameof(LiveTileTask)).Error(ex.ExceptionToMessage(), ex);
            }
            finally
            {
                deferral.Complete();
            }
        }

        public static async Task UpdateTileAsync()
        {
            if (mtuc.NetworkHelper.Instance.ConnectionInformation.IsInternetAvailable)
            {
                Uri uri = new Uri(SettingsHelper.Get<string>(SettingsHelper.TileUrl));
                try
                {
                    await GetDataAsync(uri).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    SettingsHelper.LogManager.GetLogger(nameof(LiveTileTask)).Error(ex.ExceptionToMessage(), ex);
                }
            }
        }

        private static async Task GetDataAsync(Uri uri)
        {
            (bool isSucceed, JToken result) = await RequestHelper.GetDataAsync(uri, true).ConfigureAwait(false);
            if (isSucceed)
            {
                await UpdateTilesAsync(
                    result.OfType<JObject>()
                          .Select(EntityTemplateSelector.GetEntity)
                          .Select(GetTileContentAsync)
                          .Take(5, Common.Enumerable.IsNotNull)
                          .Reverse()).ConfigureAwait(false);
            }
        }

        private static async Task UpdateTilesAsync(IEnumerable<Task<TileContent>> tileContents)
        {
            try
            {
                TileUpdater tileUpdater = TileUpdateManager.CreateTileUpdaterForApplication();
                tileUpdater.EnableNotificationQueue(true);
                foreach (Task<TileContent> task in tileContents)
                {
                    TileContent tileContent = await task.ConfigureAwait(false);
                    TileNotification tileNotification = new TileNotification(tileContent.GetXml());
                    tileUpdater.Update(tileNotification);
                }
            }
            catch (Exception ex)
            {
                SettingsHelper.LogManager.GetLogger(nameof(LiveTileTask)).Error(ex.ExceptionToMessage(), ex);
            }
        }

        public static async Task<bool> PinSecondaryTileAsync(string tileId, string displayName, string arguments)
        {
            ResourceLoader loader = ResourceLoader.GetForViewIndependentUse();
            bool isPinned = SecondaryTile.Exists(tileId);
            if (isPinned)
            {
                _ = UIHelper.ShowMessageAsync(loader.GetString("AlreadyPinnedTile"));
            }
            else
            {
                // InitializeAsync the tile with required arguments
                SecondaryTile tile = new SecondaryTile(
                    tileId,
                    displayName,
                    arguments,
                    new Uri("ms-appx:///Assets/Square150x150Logo.png"),
                    Windows.UI.StartScreen.TileSize.Default);

                // Enable wide and large tile sizes
                tile.VisualElements.Wide310x150Logo = new Uri("ms-appx:///Assets/Wide310x150Logo.png");
                tile.VisualElements.Square310x310Logo = new Uri("ms-appx:///Assets/LargeTile.png");

                // Add a small size logo for better looking small tile
                tile.VisualElements.Square71x71Logo = new Uri("ms-appx:///Assets/SmallTile.png");

                // Add a unique corner logo for the secondary tile
                tile.VisualElements.Square44x44Logo = new Uri("ms-appx:///Assets/Square44x44Logo.png");

                // Show the display name on all sizes
                tile.VisualElements.ShowNameOnSquare150x150Logo = true;
                tile.VisualElements.ShowNameOnWide310x150Logo = true;
                tile.VisualElements.ShowNameOnSquare310x310Logo = true;

                // Pin the tile
                isPinned = await tile.RequestCreateAsync();

                if (isPinned) { _ = UIHelper.ShowMessageAsync(loader.GetString("PinnedTileSucceeded")); }
            }
            return isPinned;
        }

        public static void UpdateTile(string tileId, TileContent tileContent)
        {
            try
            {
                TileUpdateManager.CreateTileUpdaterForSecondaryTile(tileId).Clear();
                TileUpdater tileUpdater = TileUpdateManager.CreateTileUpdaterForSecondaryTile(tileId);
                TileNotification tileNotification = new TileNotification(tileContent.GetXml());
                tileUpdater.Update(tileNotification);
            }
            catch (Exception ex)
            {
                SettingsHelper.LogManager.GetLogger(nameof(LiveTileTask)).Error(ex.ExceptionToMessage(), ex);
            }
        }

        private static Task<TileContent> GetTileContentAsync(Entity item)
        {
            switch (item)
            {
                case FeedModelBase feedModelBase:
                    return GetFeedTileAsync(feedModelBase);
                case IUserModel userModel:
                    return GetUserTileAsync(userModel);
                case IHasSubtitle subtitle:
                    return GetListTileAsync(subtitle);
                case IHasDescription description:
                    return GetListTileAsync(description);
                case IHasTitle title:
                    return Task.FromResult(GetListTile(title));
                default:
                    return null;
            }
        }

        public static async Task<TileContent> GetFeedTileAsync(FeedModelBase feedDetail)
        {
            string Message = feedDetail.Message.HtmlToString();
            return new TileContent
            {
                Visual = new TileVisual
                {
                    Branding = TileBranding.NameAndLogo,
                    DisplayName = feedDetail.Info,

                    TileMedium = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = feedDetail.Pic == null ? null : new TileBackgroundImage
                            {
                                Source = await feedDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = feedDetail.UserInfo.UserName,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = Message,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true,
                                    HintMaxLines = 3
                                }
                            }
                        }
                    },

                    TileWide = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = feedDetail.Pic == null ? null : new TileBackgroundImage
                            {
                                Source = await feedDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await feedDetail.UserInfo.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                                    HintCrop = AdaptiveImageCrop.Circle
                                                }
                                            },
                                        },
                                        new AdaptiveSubgroup
                                        {
                                            Children =
                                            {
                                                new AdaptiveText
                                                {
                                                    Id = 1,
                                                    Text = feedDetail.UserInfo.UserName,
                                                    HintStyle = AdaptiveTextStyle.Caption
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 2,
                                                    Text = Message,
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                                    HintWrap = true,
                                                    HintMaxLines = 3
                                                }
                                            },
                                        }
                                    }
                                },
                            }
                        }
                    },

                    TileLarge = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = feedDetail.Pic == null ? null : new TileBackgroundImage
                            {
                                Source = await feedDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await feedDetail.UserInfo.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                                    HintCrop = AdaptiveImageCrop.Circle
                                                },
                                            }
                                        },

                                        new AdaptiveSubgroup()
                                    }
                                },

                                new AdaptiveText
                                {
                                    Text = feedDetail.UserInfo.UserName,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = Message,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true,
                                    HintMaxLines = 3
                                }
                            }
                        }
                    }
                }
            };
        }

        public static Task<TileContent> GetUserTileAsync(JObject token)
        {
            UserModel userDetail = new UserModel(token);
            return GetUserTileAsync(userDetail);
        }

        public static async Task<TileContent> GetUserTileAsync(IUserModel userDetail)
        {
            ResourceLoader loader = ResourceLoader.GetForViewIndependentUse("FeedListPage");
            return new TileContent
            {
                Visual = new TileVisual
                {
                    Branding = TileBranding.NameAndLogo,
                    DisplayName = userDetail.UserName,

                    TileSmall = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = new TileBackgroundImage
                            {
                                Source = userDetail.Cover.Uri,
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveImage
                                {
                                    Source = await userDetail.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                    HintCrop = AdaptiveImageCrop.Circle
                                }
                            }
                        }
                    },

                    TileMedium = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = new TileBackgroundImage
                            {
                                Source = await userDetail.Cover.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            PeekImage = new TilePeekImage
                            {
                                Source = await userDetail.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                HintCrop = TilePeekImageCrop.Circle
                            },

                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = userDetail.UserName,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = $"{userDetail.FollowNum}{loader.GetString("Follow")} {userDetail.FansNum}{loader.GetString("Fan")}",
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                },

                                new AdaptiveText
                                {
                                    Text = $"{userDetail.LoginText}{loader.GetString("Active")}",
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                },

                                new AdaptiveText
                                {
                                    Text = userDetail.Bio,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true,
                                    HintMaxLines = 2
                                }
                            }
                        }
                    },

                    TileWide = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = new TileBackgroundImage
                            {
                                Source = await userDetail.Cover.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await userDetail.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                                    HintCrop = AdaptiveImageCrop.Circle
                                                }
                                            },
                                        },
                                        new AdaptiveSubgroup
                                        {
                                            Children =
                                            {
                                                new AdaptiveText
                                                {
                                                    Id = 1,
                                                    Text = userDetail.UserName,
                                                    HintStyle = AdaptiveTextStyle.Caption
                                                },

                                                new AdaptiveText
                                                {
                                                    Text = $"{userDetail.FollowNum}{loader.GetString("Follow")} {userDetail.FansNum}{loader.GetString("Fan")}",
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 2,
                                                    Text = $"{userDetail.LoginText}{loader.GetString("Active")}",
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 3,
                                                    Text = userDetail.Bio,
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                                    HintWrap = true,
                                                    HintMaxLines = 2
                                                }
                                            },
                                        }
                                    }
                                },
                            }
                        }
                    },

                    TileLarge = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            BackgroundImage = new TileBackgroundImage
                            {
                                Source = await userDetail.Cover.GetCacheUrlAsync().ConfigureAwait(false),
                                HintOverlay = 70
                            },

                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await userDetail.UserAvatar.GetCacheUrlAsync().ConfigureAwait(false),
                                                    HintCrop = AdaptiveImageCrop.Circle
                                                }
                                            }
                                        },

                                        new AdaptiveSubgroup()
                                    }
                                },

                                new AdaptiveText
                                {
                                    Text = userDetail.UserName,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = $"{userDetail.FollowNum}{loader.GetString("Follow")} {userDetail.FansNum}{loader.GetString("Fan")}",
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                },

                                new AdaptiveText
                                {
                                    Text = $"{userDetail.LoginText}{loader.GetString("Active")}",
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle
                                },

                                new AdaptiveText
                                {
                                    Text = userDetail.Bio,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                }
                            }
                        }
                    }
                }
            };
        }

        public static TileContent GetListTile(IHasTitle listDetail)
        {
            return new TileContent
            {
                Visual = new TileVisual
                {
                    Branding = TileBranding.NameAndLogo,
                    DisplayName = listDetail.Title,

                    TileMedium = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                }
                            }
                        }
                    },

                    TileWide = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveText
                                {
                                    Id = 1,
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                }
                            }
                        }
                    },

                    TileLarge = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                }
                            }
                        }
                    }
                }
            };
        }

        public static async Task<TileContent> GetListTileAsync(IHasDescription listDetail)
        {
            return new TileContent
            {
                Visual = new TileVisual
                {
                    Branding = TileBranding.NameAndLogo,
                    DisplayName = listDetail.Title,

                    TileSmall = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveImage
                                {
                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                }
                            }
                        }
                    },

                    TileMedium = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            PeekImage = new TilePeekImage
                            {
                                Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                            },

                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Description,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                }
                            }
                        }
                    },

                    TileWide = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                                }
                                            },
                                        },
                                        new AdaptiveSubgroup
                                        {
                                            Children =
                                            {
                                                new AdaptiveText
                                                {
                                                    Id = 1,
                                                    Text = listDetail.Title,
                                                    HintStyle = AdaptiveTextStyle.Caption
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 2,
                                                    Text = listDetail.Description,
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                                    HintWrap = true
                                                }
                                            },
                                        }
                                    }
                                },
                            }
                        }
                    },

                    TileLarge = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                                }
                                            }
                                        },

                                        new AdaptiveSubgroup()
                                    }
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Description,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                }
                            }
                        }
                    }
                }
            };
        }

        public static async Task<TileContent> GetListTileAsync(IHasSubtitle listDetail)
        {
            return new TileContent
            {
                Visual = new TileVisual
                {
                    Branding = TileBranding.NameAndLogo,
                    DisplayName = listDetail.Title,

                    TileSmall = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveImage
                                {
                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                }
                            }
                        }
                    },

                    TileMedium = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            PeekImage = new TilePeekImage
                            {
                                Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                            },

                            Children =
                            {
                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.SubTitle,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Description,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                }
                            }
                        }
                    },

                    TileWide = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                                }
                                            },
                                        },
                                        new AdaptiveSubgroup
                                        {
                                            Children =
                                            {
                                                new AdaptiveText
                                                {
                                                    Id = 1,
                                                    Text = listDetail.Title,
                                                    HintStyle = AdaptiveTextStyle.Caption
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 2,
                                                    Text = listDetail.SubTitle,
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                                    HintWrap = true
                                                },

                                                new AdaptiveText
                                                {
                                                    Id = 3,
                                                    Text = listDetail.Description,
                                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                                    HintWrap = true
                                                }
                                            },
                                        }
                                    }
                                },
                            }
                        }
                    },

                    TileLarge = new TileBinding
                    {
                        Content = new TileBindingContentAdaptive
                        {
                            Children =
                            {
                                new AdaptiveGroup
                                {
                                    Children =
                                    {
                                        new AdaptiveSubgroup
                                        {
                                            HintWeight = 33,
                                            Children =
                                            {
                                                new AdaptiveImage
                                                {
                                                    Source = await listDetail.Pic.GetCacheUrlAsync().ConfigureAwait(false)
                                                }
                                            }
                                        },

                                        new AdaptiveSubgroup()
                                    }
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Title,
                                    HintStyle = AdaptiveTextStyle.Caption
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.SubTitle,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                },

                                new AdaptiveText
                                {
                                    Text = listDetail.Description,
                                    HintStyle = AdaptiveTextStyle.CaptionSubtle,
                                    HintWrap = true
                                }
                            }
                        }
                    }
                }
            };
        }
    }
}
