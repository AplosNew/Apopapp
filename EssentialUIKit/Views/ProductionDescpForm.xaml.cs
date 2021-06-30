using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProductionDescpForm : ContentPage
    {
        public SQLiteConnection conn;
        public ProductionDescpForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valuex = (from y in conn.Table<Wkcentermodel>() select y.WkCenterName).ToList();
            string wk = valuex.SingleOrDefault();
            var value = (from y in conn.Table<EntityModel>() select y.Shiftname).ToList();
            string sh = value.SingleOrDefault();

            if (wk != null)
            {
                lbl.IsVisible = true;
                lbl.Text = "WorkCenter- " + wk+" |  "+sh;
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