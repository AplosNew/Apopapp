using System;
using EssentialUIKit.Models.History;
using Plugin.Connectivity;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleSelectionModeForm : ContentPage
    {
        public VehicleSelectionModeForm()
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

                if (b == "Vehicle Requisition")
                {
                    await Navigation.PushAsync(new VehicleCreationandStatus());
                }
                else
                {
                    await Navigation.PushAsync(new VehicleApprove());
                }
            }
            catch (Exception)
            {

            }
        }
    }
}