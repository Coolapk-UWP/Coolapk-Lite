using CoolapkLite.Common;
using CoolapkLite.Helpers;
using CoolapkLite.Pages.BrowserPages;
using CoolapkLite.Pages.SettingsPages;
using CoolapkLite.ViewModels.BrowserPages;
using CoolapkLite.ViewModels.SettingsPages;
using Microsoft.Toolkit.Uwp.UI.Controls;
using System;
using System.Threading.Tasks;
using Windows.Storage;
using Windows.System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media.Animation;

//https://go.microsoft.com/fwlink/?LinkId=234236 上介绍了“用户控件”项模板

namespace CoolapkLite.Controls
{
    public sealed partial class SettingsFlyoutControl : SettingsFlyout
    {
        private readonly SettingsViewModel Provider;

        public SettingsFlyoutControl()
        {
            InitializeComponent();
            Provider = SettingsViewModel.TryGetCache(Dispatcher, out SettingsViewModel provider) ? provider : new SettingsViewModel(Dispatcher);
            ResourceDictionary resources = new ResourceDictionary { Source = new Uri("ms-appx:///Styles/SettingsFlyout.xaml") };
            Style = (Style)resources["DefaultSettingsFlyoutStyle"];
        }

        private void SettingsFlyout_Loaded(object sender, RoutedEventArgs e)
        {
            ThemeHelper.UISettingChanged += OnUISettingChanged;
            UpdateThemeRadio();
            _ = Refresh();
        }

        private void SettingsFlyout_Unloaded(object sender, RoutedEventArgs e)
        {
            ThemeHelper.UISettingChanged -= OnUISettingChanged;
        }

        private void OnUISettingChanged(ApplicationTheme mode)
        {
            switch (mode)
            {
                case ApplicationTheme.Light:
                    RequestedTheme = ElementTheme.Light;
                    break;
                case ApplicationTheme.Dark:
                    RequestedTheme = ElementTheme.Dark;
                    break;
                default:
                    break;
            }
            UpdateThemeRadio();
        }

        private async void UpdateThemeRadio()
        {
            ElementTheme theme = await ThemeHelper.GetActualThemeAsync().ConfigureAwait(false);
            await Dispatcher.ResumeForegroundAsync();
            switch (theme)
            {
                case ElementTheme.Light:
                    Light.IsChecked = true;
                    break;
                case ElementTheme.Dark:
                    Dark.IsChecked = true;
                    break;
                case ElementTheme.Default:
                    Default.IsChecked = true;
                    break;
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element)) { return; }
            switch (element.Tag)
            {
                case "Reset":
                    await SettingsHelper.ClearAsync();
                    if (Reset.Flyout is Flyout flyout_reset)
                    {
                        flyout_reset.Hide();
                    }
                    _ = Refresh(true);
                    break;
                case "MyDevice":
                    Navigate(typeof(BrowserPage), new BrowserViewModel("https://m.coolapk.com/mp/do?c=userDevice&m=myDevice", Dispatcher));
                    Hide();
                    break;
                case "TestPage":
                    Navigate(typeof(TestPage));
                    Hide();
                    break;
                case "LogFolder":
                    _ = Launcher.LaunchFolderAsync(await SettingsHelper.LocalObject.Folder.CreateFolderAsync("MetroLogs", CreationCollisionOption.OpenIfExists));
                    break;
                case "CleanCache":
                    _ = (Provider?.CleanCacheAsync());
                    break;
                case "CheckUpdate":
                    _ = (Provider?.CheckUpdateAsync(this));
                    break;
                case "SwitchAccount":
                    Navigate(typeof(AccountsPage));
                    break;
                case "AccountLogout":
                    SettingsHelper.Logout();
                    Provider.IsLogin = false;
                    if (AccountLogout.Flyout is Flyout flyout_logout)
                    {
                        flyout_logout.Hide();
                    }
                    break;
                case "AccountSetting":
                    Navigate(typeof(BrowserPage), new BrowserViewModel("https://account.coolapk.com/account/settings", Dispatcher));
                    break;
                default:
                    break;
            }
        }

        private void Button_Checked(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element)) { return; }
            switch (element.Name)
            {
                case nameof(Dark):
                    ThemeHelper.RootTheme = ElementTheme.Dark;
                    break;
                case nameof(Light):
                    ThemeHelper.RootTheme = ElementTheme.Light;
                    break;
                case nameof(Default):
                    ThemeHelper.RootTheme = ElementTheme.Default;
                    break;
                default:
                    break;
            }
        }

        private async void MenuFlyoutItem_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element)) { return; }
            switch (element.Tag)
            {
                case "ViewCache":
                    Navigate(typeof(CachesPage));
                    break;
                case "OpenCache":
                    _ = Launcher.LaunchFolderAsync(await ApplicationData.Current.TemporaryFolder.CreateFolderAsync("ImageCache", CreationCollisionOption.OpenIfExists));
                    break;
                case "CleanLogs":
                    _ = Provider.CleanLogsAsync();
                    break;
                case "OpenLogFile":
                    _ = Provider.OpenLogFileAsync();
                    break;
                default:
                    break;
            }
        }

        private void Navigate(Type pageType, object parameter = null, NavigationTransitionInfo infoOverride = null)
        {
            _ = UIHelper.NavigateAsync(this, pageType, parameter, infoOverride);
            Hide();
        }

        public Task Refresh(bool reset = false) => Provider.Refresh(reset);

        private void MarkdownTextBlock_LinkClicked(object sender, LinkClickedEventArgs e) => _ = this.OpenLinkAsync(e.Link);
    }
}
