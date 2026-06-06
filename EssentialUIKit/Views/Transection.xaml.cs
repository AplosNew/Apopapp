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
    public partial class Transection : ContentPage
    {
        string CompanyId, CompanyName;
        string PlantId, PlantName, BaseLink, PlntParam, EmpId, Plant;
        public SQLiteConnection conn;
        public Transection()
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

            #region label text
            productionlabel.Text = "Quality\nControl";
            incedentCreationabel.Text = "Incedent\nCreation";
            dailyacclabel.Text = "DailyAcc\nBalance";
            invoiceremarkslabel.Text = "Invoice\nRemarks";
            qualityactionlabel.Text = "Quality\nAction";
            qualityconfirmationlabel.Text = "Quality\nConfirmation";
            utilitytransectionlabel.Text = "Utility\nTransection";
            ordercontrollabel.Text = "Order\nControl";
            pendingdispatchlable.Text = "Pending\nDispatch";
            #endregion label text

            callqualitycontrol();
            callIncedentcontrol();
            callDailacccontrol();
            callInvoicecontrol();
            callQualitycontrol();
            callQualityConfirmcontrol();
            callUtilityTransectioncontrol();
            callOrderControlRemarks();
            callPendingDispatch();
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

        #region Visible
        async void callqualitycontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 27;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    quality.IsVisible = true;
                }
            }

        }

        async void callIncedentcontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 28;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    incidentcreation.IsVisible = true;
                }
            }

        }
        async void callDailacccontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 30;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    dailyacc.IsVisible = true;
                }
            }

        }

        async void callInvoicecontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 32;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    invoiceremarks.IsVisible = true;
                }
            }

        }

        async void callQualitycontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 33;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    qualityaction.IsVisible = true;
                }
            }

        }

        async void callQualityConfirmcontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 34;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    qualityconfirmation.IsVisible = true;
                }
            }

        }

        async void callUtilityTransectioncontrol()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 35;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    utilitytransection.IsVisible = true;
                }
            }

        }

        async void callOrderControlRemarks()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 36;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    ordercontrol.IsVisible = true;
                }
            }

        }

        async void callPendingDispatch()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 37;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    pendingdispatch.IsVisible = true;
                }
            }

        }
        #endregion Visible

        private async void qualitytap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QualityMain());
        }

        private async void incidenttap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new IncidentCreation());
        }

        private async void dailyacctap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Dailyacc());
        }
        private async void invoiceremarkstab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new InvoiceRemarks());
        }
        private async void qualityactiontab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QualityAction());
        }
        private async void qualityconfirmationtab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QualityConfirmation());
        }

        private async void utilitytransectiontab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UtilityTransection());
        }

        private async void ordercontroltab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new OrderControlReport());
        }
        private async void pendingdispatchtab(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PendingDispatch());
        }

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