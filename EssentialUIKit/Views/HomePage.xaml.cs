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
    public partial class HomePage : ContentPage
    {
        string CompanyId, CompanyName;
        string PlantId, PlantName, BaseLink, PlntParam, EmpId, Plant;
        public SQLiteConnection conn;
        public HomePage()
        {
            InitializeComponent();
            // PlntParam = param;
            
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
            productionlabel.Text = "Production\nForm";
            ordercontrollabel.Text = "Order Control\nStatus";
            empwiseproductionlabel.Text = "EmpWise\nProduction";
            packetscanlabel.Text = "Packet Scan";
            wasteentrylabel.Text = "Waste Entry";
            salesreturn.Text = "Production Service";
            #endregion label text

            callproduction();
            callordercontrol();
            callempwise();
            callpacketscan();
            callwasteentry();
            callProductionservice();
            callPoWiseReport();
            callVehicleInout();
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

        async void callproduction()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 14;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    production.IsVisible = true;
                } 
            }

        }

        async void callordercontrol()
        {
            string url9 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 15;
            var data9 = await url9.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data9)
            {
                if (item.Active == true)
                {
                    ordercontrol.IsVisible = true;
                } 
            }

        }

        async void callempwise()
        {
            string url10 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 16;
            var data10 = await url10.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data10)
            {
                if (item.Active == true)
                {
                    empwise.IsVisible = true;
                } 
            }
        }

        async void callpacketscan()
        {
            string url13 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 18;
            var data13 = await url13.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
           foreach (var item in data13)
           {
               if (item.Active == true)
               {
                    packetscan.IsVisible = true;
               } 
           }
        }
        async void callwasteentry()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 17;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    wasteentry.IsVisible = true;
                } 
            }
        }

        async void callProductionservice()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 20;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    productionservice.IsVisible = true;
                }
            }
        }


        async void callPoWiseReport()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 21;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    powisestatus.IsVisible = true;
                }
            }
        }

        async void callVehicleInout()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 26;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    vehicleinoutvisible.IsVisible = true;
                }
            }
        }
        #endregion visible

        #region naviagtion
        private async void Production(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductionBookingForm());
        }

        private async void OrderControl(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new OrderControlStatusPage());
        }

        private async void EmpWise(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmpWiseProduction());
        }

        private async void PacketScan(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ScanningChoosePage());
        }
        private async void WasteEntry(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new WasteTransactionForm());
        }

        private async void salesreturntapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ProductionServiceForm());
        }
        private async void postatus(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new POWiseReport());
        }

        private async void Detention(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DetentionBook());
        }
        private async void VehicleinOut(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehicleInOut());
        }
        private async void addinfo(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddInfo());
        }
        #endregion naviagtion


        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            conn.Execute("delete from ButtonHiderCounter");
            await Navigation.PushAsync(new AppDeciderForm());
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