using System;
using System.Linq;
using EssentialUIKit.Models;
using EssentialUIKit.Models.History;
using Plugin.Connectivity;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ScanningChoosePage : ContentPage
    {
        public SQLiteConnection conn;
        string GroupId;
        public ScanningChoosePage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            GroupId = value.SingleOrDefault();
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

                if (b == "Packing")
                {
                    await Navigation.PushAsync(new BarCodeMainForm());
                }
                if (b == "Booking")
                {
                    await Navigation.PushAsync(new BarcodeDespatchForm());
                }
                if (b == "Sales Return")
                {
                    await Navigation.PushAsync(new SalesReturnMain());
                }
                if (b == "Scan Raw Data")
                {
                    await Navigation.PushAsync(new PacketScan());
                }
            }
            catch(Exception)
            {

            }
        }


    }
}