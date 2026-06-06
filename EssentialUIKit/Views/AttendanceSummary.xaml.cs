using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AttendanceSummary : ContentPage
    {
        string EmpId, BaseLink;
        public SQLiteConnection conn;
        public AttendanceSummary()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            Func();
            callApplyAttdance();
        }
        async void Func()
        {
            try
            {
                bool gpsStatus = DependencyService.Get<ILocSettings>().isGpsAvailable();
                if (gpsStatus == false)
                {
                    var myAction = await DisplayAlert("Location", "Please Turn On Location !!", "OK", "CANCEL");
                    if (myAction)
                    {
                        DependencyService.Get<ILocSettings>().OpenSettings();
                    }
                    else
                    {
                        await DisplayAlert("Alert", "User Denied Permission !!", "OK");
                    }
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

        async void callApplyAttdance()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 39;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    addCardButton.IsVisible = true;
                }
            }
        }

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ApplyAttendanceForm());
        }
    }
}