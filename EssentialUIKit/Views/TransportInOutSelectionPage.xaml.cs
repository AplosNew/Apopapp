using System;
using EssentialUIKit.Models.History;
using Plugin.Connectivity;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TransportInOutSelectionPage : ContentPage
    {
        public TransportInOutSelectionPage()
        {
            InitializeComponent(); 
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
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

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            try
            {
                var x = (((TappedEventArgs)e).Parameter) as Transactions;
                var b = x.CustomerName;

                if (b == "Bus In Verification")
                {
                    await Navigation.PushAsync(new TransportInVerification());
                }
                if (b == "Bus Out Verification")
                {
                    await Navigation.PushAsync(new TransportOutVerification());
                }
                
            }
            catch(Exception)
            {

            }
        }
        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new EmpUtilityHomePage());

            });
            return true;
        }
    }
}