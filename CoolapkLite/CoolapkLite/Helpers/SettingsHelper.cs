using CoolapkLite.Common;
using CoolapkLite.Models;
using CoolapkLite.Models.Network;
using MetroLog;
using Microsoft.Toolkit.Uwp.Helpers;
using Newtonsoft.Json;
using System;
using System.Collections.Immutable;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.UI.StartScreen;
using Windows.UI.Xaml;
using Windows.Web.Http;
using Windows.Web.Http.Filters;
using IObjectSerializer = Microsoft.Toolkit.Helpers.IObjectSerializer;

namespace CoolapkLite.Helpers
{
    public static partial class SettingsHelper
    {
        public const string TileUrl = nameof(TileUrl);
        public const string CustomUA = nameof(CustomUA);
        public const string Bookmark = nameof(Bookmark);
        public const string IsUseAPI2 = nameof(IsUseAPI2);
        public const string CustomAPI = nameof(CustomAPI);
        public const string IsFullLoad = nameof(IsFullLoad);
        public const string IsFirstRun = nameof(IsFirstRun);
        public const string IsCustomUA = nameof(IsCustomUA);
        public const string APIVersion = nameof(APIVersion);
        public const string DeviceInfo = nameof(DeviceInfo);
        public const string IsNoPicsMode = nameof(IsNoPicsMode);
        public const string TokenVersion = nameof(TokenVersion);
        public const string IsUseLiteHome = nameof(IsUseLiteHome);
        public const string IsUseAppWindow = nameof(IsUseAppWindow);
        public const string TileUpdateTime = nameof(TileUpdateTime);
        public const string CurrentAccount = nameof(CurrentAccount);
        public const string IsUseCompositor = nameof(IsUseCompositor);
        public const string CurrentLanguage = nameof(CurrentLanguage);
        public const string IsUseMultiWindow = nameof(IsUseMultiWindow);
        public const string SelectedAppTheme = nameof(SelectedAppTheme);
        public const string SelectedBackdrop = nameof(SelectedBackdrop);
        public const string SelectedExtension = nameof(SelectedExtension);
        public const string IsUseOldEmojiMode = nameof(IsUseOldEmojiMode);
        public const string IsUseVirtualizing = nameof(IsUseVirtualizing);
        public const string IsChangeBrowserUA = nameof(IsChangeBrowserUA);
        public const string IsExtendsTitleBar = nameof(IsExtendsTitleBar);
        public const string IsUseNoPicFallback = nameof(IsUseNoPicFallback);
        public const string ShowOtherException = nameof(ShowOtherException);
        public const string SemaphoreSlimCount = nameof(SemaphoreSlimCount);
        public const string IsUseBackgroundTask = nameof(IsUseBackgroundTask);
        public const string IsEnableLazyLoading = nameof(IsEnableLazyLoading);
        public const string IsDisplayOriginPicture = nameof(IsDisplayOriginPicture);
        public const string CheckUpdateWhenLaunching = nameof(CheckUpdateWhenLaunching);

        public static Type Get<Type>(string key) => LocalObject.Read<Type>(key);
        public static void Set<Type>(string key, Type value) => LocalObject.Save(key, value);
        public static Task<Type> GetAsync<Type>(string key) => LocalObject.ReadFileAsync<Type>($"Settings/{key}");
        public static Task SetAsync<Type>(string key, Type value) => LocalObject.CreateFileAsync($"Settings/{key}", value);

        public static void SetDefaultSettings()
        {
            if (!LocalObject.KeyExists(TileUrl))
            {
                LocalObject.Save(TileUrl, "https://api.coolapk.com/v6/page/dataList?url=V9_HOME_TAB_FOLLOW&type=circle");
            }
            if (!LocalObject.KeyExists(CustomUA))
            {
                LocalObject.Save(CustomUA, UserAgent.Default);
            }
            if (!LocalObject.KeyExists(IsUseAPI2))
            {
                LocalObject.Save(IsUseAPI2, true);
            }
            if (!LocalObject.KeyExists(CustomAPI))
            {
                LocalObject.Save(CustomAPI, new APIVersion("9.2.2", 1905301));
            }
            if (!LocalObject.KeyExists(IsFullLoad))
            {
                LocalObject.Save(IsFullLoad, true);
            }
            if (!LocalObject.KeyExists(IsFirstRun))
            {
                LocalObject.Save(IsFirstRun, true);
            }
            if (!LocalObject.KeyExists(IsCustomUA))
            {
                LocalObject.Save(IsCustomUA, false);
            }
            if (!LocalObject.KeyExists(APIVersion))
            {
                LocalObject.Save(APIVersion, APIVersions.V16);
            }
            if (!LocalObject.KeyExists(DeviceInfo))
            {
                LocalObject.Save(DeviceInfo, Models.Network.DeviceInfo.Default);
            }
            if (!LocalObject.KeyExists(IsNoPicsMode))
            {
                LocalObject.Save(IsNoPicsMode, false);
            }
            if (!LocalObject.KeyExists(TokenVersion))
            {
                LocalObject.Save(TokenVersion, Common.TokenVersion.TokenV3);
            }
            if (!LocalObject.KeyExists(IsUseLiteHome))
            {
                LocalObject.Save(IsUseLiteHome, false);
            }
            if (!LocalObject.KeyExists(IsUseAppWindow))
            {
                LocalObject.Save(IsUseAppWindow, false);
            }
            if (!LocalObject.KeyExists(TileUpdateTime))
            {
                LocalObject.Save(TileUpdateTime, ApiInfoHelper.IsUniversalApiContract14Present ? 0u : 15u);
            }
            if (!LocalObject.KeyExists(CurrentAccount))
            {
                LocalObject.Save(CurrentAccount, new Account());
            }
            if (!LocalObject.KeyExists(IsUseCompositor))
            {
                LocalObject.Save(IsUseCompositor, ApiInfoHelper.IsGetElementVisualSupported);
            }
            if (!LocalObject.KeyExists(CurrentLanguage))
            {
                LocalObject.Save(CurrentLanguage, LanguageHelper.AutoLanguageCode);
            }
            if (!LocalObject.KeyExists(IsUseMultiWindow))
            {
                LocalObject.Save(IsUseMultiWindow, true);
            }
            if (!LocalObject.KeyExists(SelectedAppTheme))
            {
                LocalObject.Save(SelectedAppTheme, ElementTheme.Default);
            }
            if (!LocalObject.KeyExists(SelectedBackdrop))
            {
                LocalObject.Save(SelectedBackdrop, BackdropType.Default);
            }
            if (!LocalObject.KeyExists(SelectedExtension))
            {
                LocalObject.Save(SelectedExtension, string.Empty);
            }
            if (!LocalObject.KeyExists(IsUseOldEmojiMode))
            {
                LocalObject.Save(IsUseOldEmojiMode, false);
            }
            if (!LocalObject.KeyExists(IsUseVirtualizing))
            {
                LocalObject.Save(IsUseVirtualizing, true);
            }
            if (!LocalObject.KeyExists(IsChangeBrowserUA))
            {
                LocalObject.Save(IsChangeBrowserUA, false);
            }
            if (!LocalObject.KeyExists(IsExtendsTitleBar))
            {
                LocalObject.Save(IsExtendsTitleBar, ApiInfoHelper.IsUniversalApiContract2Present);
            }
            if (!LocalObject.KeyExists(IsUseNoPicFallback))
            {
                LocalObject.Save(IsUseNoPicFallback, false);
            }
            if (!LocalObject.KeyExists(ShowOtherException))
            {
                LocalObject.Save(ShowOtherException, true);
            }
            if (!LocalObject.KeyExists(SemaphoreSlimCount))
            {
                LocalObject.Save(SemaphoreSlimCount, Environment.ProcessorCount * 2);
            }
            if (!LocalObject.KeyExists(IsUseBackgroundTask))
            {
                LocalObject.Save(IsUseBackgroundTask, true);
            }
            if (!LocalObject.KeyExists(IsEnableLazyLoading))
            {
                LocalObject.Save(IsEnableLazyLoading, false);
            }
            if (!LocalObject.KeyExists(IsDisplayOriginPicture))
            {
                LocalObject.Save(IsDisplayOriginPicture, false);
            }
            if (!LocalObject.KeyExists(CheckUpdateWhenLaunching))
            {
                LocalObject.Save(CheckUpdateWhenLaunching, false);
            }
            _ = SetDefaultSettingsAsync();
        }

        public static async Task SetDefaultSettingsAsync()
        {
            StorageFolder folder = LocalObject.Folder;
            StorageFolder settings = await folder.CreateFolderAsync("Settings", CreationCollisionOption.OpenIfExists);
            if (await settings.TryGetItemAsync(Bookmark) == null)
            {
                await SetAsync(Bookmark, Models.Bookmark.GetDefaultBookmarks()).ConfigureAwait(false);
            }
        }
    }

    public static partial class SettingsHelper
    {
        public static ILogManager LogManager { get; } = LogManagerFactory.CreateLogManager();
        public static ApplicationDataStorageHelper LocalObject { get; } = ApplicationDataStorageHelper.GetCurrent(new NewtonsoftJsonObjectSerializer());

        private static ImmutableDictionary<int, string> userRemarks;
        public static ImmutableDictionary<int, string> UserRemarks
        {
            get => userRemarks;
            set
            {
                if (userRemarks != value)
                {
                    userRemarks = value;
                }
                InvokeUserRemarksChanged(value);
            }
        }

        #region LoginChanged

        private static readonly WeakEvent<bool> actions = new WeakEvent<bool>();

        public static event Action<bool> LoginChanged
        {
            add => actions.Add(value);
            remove => _ = actions.Remove(value);
        }

        private static void InvokeLoginChanged(bool args) => actions.Invoke(args);

        #endregion

        #region UserRemarksChanged

        private static readonly WeakEvent<ImmutableDictionary<int, string>> remarks = new WeakEvent<ImmutableDictionary<int, string>>();

        public static event Action<ImmutableDictionary<int, string>> UserRemarksChanged
        {
            add => remarks.Add(value);
            remove => _ = remarks.Remove(value);
        }

        private static void InvokeUserRemarksChanged(ImmutableDictionary<int, string> args) => remarks.Invoke(args);

        #endregion

        static SettingsHelper()
        {
            SetDefaultSettings();
            SetLoginCookie();
        }

        private static void SetLoginCookie()
        {
            Account account = Get<Account>(CurrentAccount);
            if (!account.IsEmpty)
            {
                if (!CheckLogin(out Account current) || current != account)
                {
                    try
                    {
                        RemoveLoginCookie();
                        using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
                        {
                            HttpCookieManager cookieManager = filter.CookieManager;
                            HttpCookie uid = new HttpCookie("uid", "coolapk.com", "/");
                            HttpCookie username = new HttpCookie("username", "coolapk.com", "/");
                            HttpCookie token = new HttpCookie("token", "coolapk.com", "/");
                            (uid.Value, username.Value, token.Value) = account;
                            uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                            cookieManager.SetCookie(uid);
                            cookieManager.SetCookie(username);
                            cookieManager.SetCookie(token);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.GetLogger(nameof(SettingsHelper)).Error(ex.ExceptionToMessage(), ex);
                        return;
                    }
                }
                InvokeLoginChanged(true);
            }
        }

        public static async Task<bool> LoginAsync()
        {
            using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
            {
                HttpCookieManager cookieManager = filter.CookieManager;
                Account account = new Account();
                foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.CoolapkUri))
                {
                    switch (item.Name)
                    {
                        case "uid":
                            account.UID = item.Value;
                            break;
                        case "username":
                            account.UserName = item.Value;
                            break;
                        case "token":
                            account.Token = item.Value;
                            break;
                        default:
                            break;
                    }
                }
                if (account.IsEmpty || !await RequestHelper.CheckLoginAsync().ConfigureAwait(false))
                {
                    Logout();
                    return false;
                }
                else
                {
                    Set(CurrentAccount, account);
                    InvokeLoginChanged(true);
                    _ = RemarkModel.GetRemarkDictionary(account.UID).ContinueWith(x => UserRemarks = x.Result);
                    return true;
                }
            }
        }

        public static async Task<bool> LoginAsync(Account account)
        {
            if (!account.IsEmpty)
            {
                RemoveLoginCookie();
                using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
                {
                    HttpCookieManager cookieManager = filter.CookieManager;
                    HttpCookie uid = new HttpCookie("uid", "coolapk.com", "/");
                    HttpCookie username = new HttpCookie("username", "coolapk.com", "/");
                    HttpCookie token = new HttpCookie("token", "coolapk.com", "/");
                    (uid.Value, username.Value, token.Value) = account;
                    uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                    cookieManager.SetCookie(uid);
                    cookieManager.SetCookie(username);
                    cookieManager.SetCookie(token);
                }
                if (await RequestHelper.CheckLoginAsync().ConfigureAwait(false))
                {
                    Set(CurrentAccount, account);
                    InvokeLoginChanged(true);
                    _ = RemarkModel.GetRemarkDictionary(account.UID).ContinueWith(x => UserRemarks = x.Result);
                    return true;
                }
                else
                {
                    Logout();
                    return false;
                }
            }
            return false;
        }

        public static bool CheckLogin(out Account account)
        {
            using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
            {
                HttpCookieManager cookieManager = filter.CookieManager;
                account = new Account();
                foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.CoolapkUri))
                {
                    switch (item.Name)
                    {
                        case "uid":
                            account.UID = item.Value;
                            break;
                        case "username":
                            account.UserName = item.Value;
                            break;
                        case "token":
                            account.Token = item.Value;
                            break;
                        default:
                            break;
                    }
                }
                return !account.IsEmpty;
            }
        }

        public static async Task<bool> CheckLoginAsync() => CheckLogin(out _) && await RequestHelper.CheckLoginAsync().ConfigureAwait(false);

        public static void RemoveLoginCookie()
        {
            using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
            {
                HttpCookieManager cookieManager = filter.CookieManager;
                foreach (HttpCookie item in cookieManager.GetCookies(UriHelper.Base2Uri))
                {
                    if (item.Name != "validate")
                    {
                        cookieManager.DeleteCookie(item);
                    }
                }
            }
        }

        public static void Logout()
        {
            RemoveLoginCookie();
            Set(CurrentAccount, new Account());
            InvokeLoginChanged(false);
            UserRemarks = null;
        }

        public static async Task ClearAsync()
        {
            LocalObject.Clear();
            SetDefaultSettings();
            if (ApiInfoHelper.IsJumpListSupported && JumpList.IsSupported())
            {
                JumpList jumpList = await JumpList.LoadCurrentAsync();
                jumpList.Items.Clear();
                await jumpList.SaveAsync();
            }
            Logout();
        }
    }

    public sealed class NewtonsoftJsonObjectSerializer : IObjectSerializer
    {
        // Specify your serialization settings
        private readonly JsonSerializerSettings settings = new JsonSerializerSettings { DefaultValueHandling = DefaultValueHandling.Ignore };

        public string Serialize<T>(T value)
        {
            try
            {
                return JsonConvert.SerializeObject(value, typeof(T), Formatting.Indented, settings);
            }
            catch (Exception ex)
            {
                SettingsHelper.LogManager.GetLogger(nameof(NewtonsoftJsonObjectSerializer)).Error(ex.ExceptionToMessage(), ex);
                return string.Empty;
            }
        }

        public T Deserialize<T>(string value)
        {
            try
            {
                return JsonConvert.DeserializeObject<T>(value, settings);
            }
            catch (Exception ex)
            {
                SettingsHelper.LogManager.GetLogger(nameof(NewtonsoftJsonObjectSerializer)).Error(ex.ExceptionToMessage(), ex);
                return default;
            }
        }
    }
}
