using EssentialUIKit.Models;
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
    public partial class GoodWorkEntry : ContentPage
    {
        string Date, BaseLink;
        public SQLiteConnection conn;
        public GoodWorkEntry()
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
            BaseLink = value.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            OTLbl.Text = IDz.SingleOrDefault();


            DateEntry.MaximumDate = DateTime.Now;
            DateEntry.MinimumDate = DateTime.Now.AddDays(-1);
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

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");           
        }
        private async void Button_Click(object sender, EventArgs e)
        { 
        
        }
       
    }
}