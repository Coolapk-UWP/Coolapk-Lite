using CoolapkLite.Helpers;
using CoolapkLite.Models.Network;
using CoolapkLite.Models.Pages;
using CoolapkLite.ViewModels.NavigatePages;
using System;
using System.Net;
using Windows.ApplicationModel.Resources;
using Windows.UI.Xaml.Controls;
using Windows.Web.Http;
using Windows.Web.Http.Filters;

//https://go.microsoft.com/fwlink/?LinkId=234236 上介绍了“用户控件”项模板

namespace CoolapkLite.Controls.Dialogs
{
    public sealed partial class LoginDialog : ContentDialog
    {
        private Account account = SettingsHelper.Get<Account>(SettingsHelper.CurrentAccount);

        public string UID
        {
            get => account.UID;
            private set
            {
                if (account.UID != value)
                {
                    account.UID = value;
                    CheckText();
                }
            }
        }

        public string UserName
        {
            get => account.UserName;
            private set
            {
                if (account.UserName != value)
                {
                    account.UserName = value;
                    CheckText();
                }
            }
        }

        public string Token
        {
            get => account.Token;
            private set
            {
                if (account.Token != value)
                {
                    account.Token = value;
                    CheckText();
                }
            }
        }

        public LoginDialog()
        {
            InitializeComponent();
            if (ApiInfoHelper.IsDefaultButtonSupported)
            {
                DefaultButton = ContentDialogButton.Primary;
            }
            if (ApiInfoHelper.IsCloseButtonTextSupported)
            {
                CloseButtonText = ResourceLoader.GetForViewIndependentUse().GetString("Cancel");
            }
            else
            {
                SecondaryButtonText = ResourceLoader.GetForViewIndependentUse().GetString("Cancel");
            }
            CheckText();
        }

        private void OnClosing(ContentDialog sender, ContentDialogClosingEventArgs args)
        {
            if (args.Result == ContentDialogResult.Primary)
            {
                if (string.IsNullOrWhiteSpace(UID) && !string.IsNullOrWhiteSpace(UserName))
                {
                    GetText(UserName);
                }
                else if (string.IsNullOrWhiteSpace(UserName) && !string.IsNullOrWhiteSpace(UID))
                {
                    GetText(UID);
                }

                if (!account.IsEmpty)
                {
                    SettingsHelper.Set(SettingsHelper.CurrentAccount, account);
                    SettingsHelper.RemoveLoginCookie();
                    using (HttpBaseProtocolFilter filter = new HttpBaseProtocolFilter())
                    {
                        HttpCookieManager cookieManager = filter.CookieManager;
                        HttpCookie uid = new HttpCookie("uid", "coolapk.com", "/");
                        HttpCookie username = new HttpCookie("username", "coolapk.com", "/");
                        HttpCookie token = new HttpCookie("token", "coolapk.com", "/");
                        uid.Value = UID;
                        username.Value = UserName;
                        token.Value = Token;
                        uid.Expires = username.Expires = token.Expires = DateTimeOffset.MaxValue;
                        cookieManager.SetCookie(uid);
                        cookieManager.SetCookie(username);
                        cookieManager.SetCookie(token);
                    }
                }
            }
        }

        private void CheckText() => IsPrimaryButtonEnabled = !string.IsNullOrEmpty(Token) && (!string.IsNullOrEmpty(UID) || !string.IsNullOrEmpty(UserName));

        private void GetText(string name)
        {
            if (ProfileViewModel.GetProfileDetailAsync(name).AwaitByTaskCompleteSource() is ProfileDetailModel results)
            {
                UID = results.UID.ToString();
                if (!string.IsNullOrWhiteSpace(results.UserName))
                {
                    UserName = WebUtility.UrlEncode(results.UserName);
                }
            }
            else
            {
                this.ShowMessageAsync(ResourceLoader.GetForViewIndependentUse("BrowserPage").GetString("GetUserInfoFailed"));
            }
        }
    }
}
