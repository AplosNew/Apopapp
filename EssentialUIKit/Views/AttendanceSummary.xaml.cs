using EssentialUIKit.Models;
using Plugin.Connectivity;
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
        public AttendanceSummary()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            Func();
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

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ApplyAttendanceForm());
        }
    }
}