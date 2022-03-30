using EssentialUIKit.Models;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class EmpWiseProdDescpForm : ContentPage
    {
        public SQLiteConnection conn;
       
        public EmpWiseProdDescpForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valuex = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterName).ToList();
            string wk = valuex.SingleOrDefault();
            
            if (wk != null)
            {
                lbl.IsVisible = true;
                lbl.Text = "WorkCenter- " + wk;
            }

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
    }
}