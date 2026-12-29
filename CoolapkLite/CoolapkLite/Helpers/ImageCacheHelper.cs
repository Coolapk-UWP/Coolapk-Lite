using CoolapkLite.Common;
using Microsoft.Toolkit.Uwp.Helpers;
using Microsoft.Toolkit.Uwp.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Windows.ApplicationModel.Resources;
using Windows.Storage;
using Windows.UI.Core;
using Windows.UI.Xaml.Media.Imaging;

namespace CoolapkLite.Helpers
{
    [Flags]
    public enum ImageType
    {
        Origin = 0x00,
        Small = 0x01,

        Image = 0x02,
        Avatar = 0x04,
        Icon = 0x08,
        Captcha = 0x16,
        Message = 0x32,

        OriginImage = Image | Origin,
        BigAvatar = Avatar | Origin,
        OriginMessage = Message | Origin,

        SmallImage = Image | Small,
        SmallAvatar = Avatar | Small,
        SmallMessage = Message | Small
    }

    public static partial class ImageCacheHelper
    {
        private static readonly Uri DarkNoPicUri = new Uri("ms-appx:///Assets/NoPic/img_placeholder_night.png");
        private static readonly Uri WhiteNoPicUri = new Uri("ms-appx:///Assets/NoPic/img_placeholder.png");

        private static readonly Dictionary<CoreDispatcher, BitmapImage> DarkNoPicMode = new Dictionary<CoreDispatcher, BitmapImage>();
        private static readonly Dictionary<CoreDispatcher, BitmapImage> WhiteNoPicMode = new Dictionary<CoreDispatcher, BitmapImage>();

        static ImageCacheHelper() => ImageCache.Factory = () => new ImageCache(NetworkHelper.Client);

        public static async Task<BitmapImage> GetImageAsync(ImageType type, string url, CoreDispatcher dispatcher)
        {
            Uri uri = type.HasFlag(ImageType.Message)
                ? await GetMessageImageUriAsync(type, url).ConfigureAwait(false)
                : url.TryGetUri();

            if (uri == null)
            {
                return null;
            }
            else if (uri.IsFile
                || uri.Scheme.Equals("ms-appx", StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals("ms-appdata", StringComparison.OrdinalIgnoreCase))
            {
                await dispatcher.ResumeForegroundAsync();
                return new BitmapImage(uri);
            }
            else
            {
                if (!type.HasFlag(ImageType.Message) && type.HasFlag(ImageType.Small))
                {
                    if (url.Contains("image.coolapk.com", StringComparison.OrdinalIgnoreCase)) { url += ".s.jpg"; }
                    uri = url.TryGetUri();
                }

                ImageCache cache = await dispatcher.AwaitableRunAsync(() => ImageCache.Instance);

                try
                {
                    BitmapImage image = await cache.GetFromCacheAsync(uri, true);
                    return image;
                }
                catch (FileNotFoundException)
                {
                    try
                    {
                        await cache.RemoveAsync(new[] { uri });
                        BitmapImage image = await cache.GetFromCacheAsync(uri, true);
                        return image;
                    }
                    catch (Exception)
                    {
                        string str = ResourceLoader.GetForViewIndependentUse().GetString("ImageLoadError");
                        _ = dispatcher.ShowMessageAsync(str);
                        return null;
                    }
                }
                catch (Exception)
                {
                    string str = ResourceLoader.GetForViewIndependentUse().GetString("ImageLoadError");
                    _ = dispatcher.ShowMessageAsync(str);
                    return null;
                }
            }
        }

        public static async Task<StorageFile> GetImageFileAsync(ImageType type, string url)
        {
            Uri uri = type.HasFlag(ImageType.Message)
                ? await GetMessageImageUriAsync(type, url).ConfigureAwait(false)
                : url.TryGetUri();

            if (uri == null)
            {
                return null;
            }
            else if (uri.IsFile)
            {
                return await StorageFile.GetFileFromPathAsync(url);
            }
            else if (uri.Scheme.Equals("ms-appx", StringComparison.OrdinalIgnoreCase)
                || uri.Scheme.Equals("ms-appdata", StringComparison.OrdinalIgnoreCase))
            {
                return await StorageFile.GetFileFromApplicationUriAsync(uri);
            }
            else
            {
                if (!type.HasFlag(ImageType.Message) && type.HasFlag(ImageType.Small))
                {
                    if (url.Contains("image.coolapk.com", StringComparison.OrdinalIgnoreCase)) { url += ".s.jpg"; }
                    uri = url.TryGetUri();
                }

                try
                {
                    StorageFile image = await ImageCache.Instance.GetFileFromCacheAsync(uri);
                    if (image == null)
                    {
                        await ImageCache.Instance.PreCacheAsync(uri, true);
                        image = await ImageCache.Instance.GetFileFromCacheAsync(uri);
                    }
                    return image;
                }
                catch (FileNotFoundException)
                {
                    try
                    {
                        await ImageCache.Instance.RemoveAsync(new[] { uri });
                        await ImageCache.Instance.PreCacheAsync(uri, true);
                        StorageFile image = await ImageCache.Instance.GetFileFromCacheAsync(uri);
                        return image;
                    }
                    catch (Exception)
                    {
                        string str = ResourceLoader.GetForViewIndependentUse().GetString("ImageLoadError");
                        _ = UIHelper.ShowMessageAsync(str);
                        return null;
                    }
                }
                catch (Exception)
                {
                    string str = ResourceLoader.GetForViewIndependentUse().GetString("ImageLoadError");
                    _ = UIHelper.ShowMessageAsync(str);
                    return null;
                }
            }
        }

        public static Task CleanCacheAsync() => ImageCache.Instance.ClearAsync();

        public static BitmapImage GetNoPic(CoreDispatcher dispatcher)
        {
            if (dispatcher == null) { return null; }

            if (!DarkNoPicMode.ContainsKey(dispatcher))
            {
                if (!dispatcher.HasThreadAccess) { return null; }
                BitmapImage dark = DarkNoPicMode[dispatcher] = new BitmapImage(DarkNoPicUri) { DecodePixelHeight = 768, DecodePixelWidth = 768 };
                BitmapImage light = WhiteNoPicMode[dispatcher] = new BitmapImage(WhiteNoPicUri) { DecodePixelHeight = 768, DecodePixelWidth = 768 };
                return ThemeHelper.IsDarkTheme() ? dark : light;
            }

            return ThemeHelper.IsDarkTheme() ? DarkNoPicMode[dispatcher] : WhiteNoPicMode[dispatcher];
        }

        public static async Task<BitmapImage> GetNoPicAsync(CoreDispatcher dispatcher)
        {
            await dispatcher.ResumeForegroundAsync();

            if (!DarkNoPicMode.ContainsKey(dispatcher))
            {
                BitmapImage dark = DarkNoPicMode[dispatcher] = new BitmapImage(DarkNoPicUri) { DecodePixelHeight = 768, DecodePixelWidth = 768 };
                BitmapImage light = WhiteNoPicMode[dispatcher] = new BitmapImage(WhiteNoPicUri) { DecodePixelHeight = 768, DecodePixelWidth = 768 };
                return await ThemeHelper.IsDarkThemeAsync().ConfigureAwait(false) ? dark : light;
            }

            return await ThemeHelper.IsDarkThemeAsync().ConfigureAwait(false)
                ? DarkNoPicMode[dispatcher]
                : WhiteNoPicMode[dispatcher];
        }

        public static async Task<Uri> GetRedirectUriAsync(Uri uri)
        {
            using (HttpClientHandler handler = new HttpClientHandler
            {
                AllowAutoRedirect = false
            })
            using (HttpClient client = new HttpClient(handler))
            {
                NetworkHelper.SetRequestHeaders(client, handler);
                client.DefaultRequestHeaders.Add("X-App-Token", NetworkHelper.TokenCreator.GetToken());
                client.DefaultRequestHeaders.Add("X-Requested-With", NetworkHelper.XMLHttpRequest);

                HttpResponseMessage response = await client.GetAsync(uri).ConfigureAwait(false);
                return response?.Headers.Location;
            }
        }

        private static Task<Uri> GetMessageImageUriAsync(ImageType type, string url)
        {
            url += type.HasFlag(ImageType.Small) ? "&type=s" : "&type=n";
            return !url.TryGetUri(out Uri uri) ? null : GetRedirectUriAsync(uri);
        }
    }
}
