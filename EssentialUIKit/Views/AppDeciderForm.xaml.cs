using EssentialUIKit.Models;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;
using SQLite;
using System.Linq;
using Plugin.Connectivity;
using Flurl.Http;
using System.Collections.Generic;
using Xamarin.Essentials;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AppDeciderForm
    {
        string BaseLink = "",PlayStoreVersion="";
        public SQLiteConnection conn;
        Int64 CountVal1;
        public AppDeciderForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            VersionTracking.Track();

            var count1 = (from y in conn.Table<AuthModel>() select y.Id).ToList();
            CountVal1 = count1.Count();

            var countx = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = countx.SingleOrDefault();
            
            if(CountVal1>0)
            {
                callVersionChecker();
            }

        }

        async void callVersionChecker()
        {
            try
            {
                var currentVersion = VersionTracking.CurrentVersion;

                string url = BaseLink + "/api/MyTask/GetPlayStoreAppVersion";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                if(data.Count>0)
                {
                    var x = data.ToArray();
                    var y = x[0].Version;
                    PlayStoreVersion = y;
                    PlayStoreVersion = "1.8.7";
                }

                int result = Convert.ToInt32(String.Compare(currentVersion, PlayStoreVersion));

                if(result<0)
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        string Message = "You must download the newest version of apop.Would you like to do it now?";

                        string action = await DisplayActionSheet(Message, "No", "Yes");
                        if (action == "Yes")
                        {
                            string uri = "https://docs.microsoft.com/en-us/xamarin/essentials/open-browser?tabs=android";
                            await Browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
                        }

                        else
                        {
                            return;
                        }
                    });
                    
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        private void CheckConnection()
        {
            if (!CrossConnectivity.Current.IsConnected)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });

            }
            else
                return;
        }
        protected override void OnSizeAllocated(double width, double height)
        {
            base.OnSizeAllocated(width, height);

            if (width > height)
            {
                if (Search.IsVisible)
                {
                    Search.WidthRequest = width;
                }
            }
        }

        
        private void SearchButton_Clicked(object sender, EventArgs e)
        {
            this.SearchButton.IsVisible = false;
            this.Search.IsVisible = true;
            this.Title.IsVisible = false;

            if (this.TitleView != null)
            {
                double opacity;

                // Animating Width of the search box, from 0 to full width when it added to the view.
                var expandAnimation = new Animation(
                    property =>
                    {
                        Search.WidthRequest = property;
                        opacity = property / TitleView.Width;
                        Search.Opacity = opacity;
                    }, 0, TitleView.Width, Easing.Linear);
                expandAnimation.Commit(Search, "Expand", 16, 250, Easing.Linear, (p, q) => this.SearchExpandAnimationCompleted());
            }
        }

        private void BackToTitle_Clicked(object sender, EventArgs e)
        {
            this.SearchButton.IsVisible = true;
            if (this.TitleView != null)
            {
                double opacity;

                // Animating Width of the search box, from full width to 0 before it removed from view.
                var shrinkAnimation = new Animation(property =>
                {
                    Search.WidthRequest = property;
                    opacity = property / TitleView.Width;
                    Search.Opacity = opacity;
                },
                TitleView.Width, 0, Easing.Linear);
                shrinkAnimation.Commit(Search, "Shrink", 16, 250, Easing.Linear, (p, q) => this.SearchBoxAnimationCompleted());
            }

            SearchEntry.Text = string.Empty;
          //  await Navigation.PushAsync(new AuthPage());
        }

        private void SearchBoxAnimationCompleted()
        {
            this.Search.IsVisible = false;
            this.Title.IsVisible = true;
        }

        private void SearchExpandAnimationCompleted()
        {
            this.SearchEntry.Focus();
        }

        private async void backButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
        private async void BtnClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AuthPage());
        }

        private async void OnTap(object sender, EventArgs e)
        {
            try
            {
                if (CountVal1 == 1)
                {
                    var x = (((TappedEventArgs)e).Parameter) as Article;
                    var y = x.Name;
                    switch (y)
                    {
                        case "MyApp":
                            await Navigation.PushAsync(new LoginMyApp());
                            break;

                        case "Operations":
                            await Navigation.PushAsync(new LoginMainPage());
                            break;

                        case "Employee Utility":
                            await Navigation.PushAsync(new LoginUtilityForm());
                            break;

                        case "Daily Attendance":
                            await Navigation.PushAsync(new LoginDailyAttendanceForm());
                            break;
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please Configure App Config !!", "OK");
                    });
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
            
    }
}

