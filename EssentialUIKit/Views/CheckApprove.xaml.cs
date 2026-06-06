using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using Flurl.Http;
using Plugin.Connectivity;
using Xamarin.Essentials;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CheckApprove : ContentPage
    {
        string CompanyId, CompanyName;
        string PlantId, PlantName, BaseLink, PlntParam, EmpId, Plant;
        public SQLiteConnection conn;
        public CheckApprove()
        {
            InitializeComponent();

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

            var val = (from y in conn.Table<EmpUtilityModel>() select y.CompanyName).ToList();
            CompanyName = val.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Plant = valuey.SingleOrDefault();
            // Plntlbl.Text = Plant;
            // CompanyLabel.Text = CompanyName;
            UserLbl.Text = "User:- " + EmpId;

            callgatepass();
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

        #region visible 
        async void callgatepass()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 31;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    gatepass.IsVisible = true;
                }
            }

        }
        #endregion visible 

        #region navigation
        private async void gatepasstap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GatePass());
        }
        #endregion navigation


        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new AppDeciderForm());
            });
            return true;
        }
    }
}