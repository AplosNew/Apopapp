using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyAppHomePage : ContentPage
    {
        string CompanyId, CompanyName;
        string PlantId, PlantName, BaseLink, PlntParam, EmpId, Plant;
        public SQLiteConnection conn;
        public MyAppHomePage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<MasterIdFetchTable>();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
           
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            UserLbl.Text = "UserId : " + EmpId;

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

            var val = (from y in conn.Table<EmpUtilityModel>() select y.CompanyName).ToList();
            CompanyName = val.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuey = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Plant = valuey.SingleOrDefault();


            #region label text
            taskmanagerlabel.Text = "Task Manager";
            leaavesystemlabel.Text = "Leave System";
            attdnsystemlabel.Text = "Attendance\nSystem";
            attdnstatuslabel.Text = "Attdance\nStatus";
            paysliplabel.Text = "Pay Slip";
            visitordetailslable.Text = "Visitor Details";
            vehiclerequisitionlable.Text = "Vehicle\nRequisition";
            overtimelable.Text = "OverTime";
            #endregion label text

            callTaskManager();
            callLeaveSystem();
            callAttdanceSystem();
            callAttdanceStatus();
            callPaySlip();
            callVisitorDetails();
            callVehicleRequisition();

        }



      /*  private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                var x = e.ItemData as HomePageModel;
                switch (x.EmployeeName)
                {
                    case "Task Manager":
                        {
                           await Navigation.PushAsync(new MyTaskHomePage());
                           break;
                        }

                    case "Leave System":
                        {
                           await Navigation.PushAsync(new LeaveSelectionModeForm());
                             break;
                        }

                    case "Attendance System":
                        {
                             await Navigation.PushAsync(new AttendanceSummary());
                             break;
                        }

                    case "Attendance Status":
                        {
                            await Navigation.PushAsync(new StatusCheckForm());
                            break;
                        }

                    case "Pay Slip":
                        {
                            await Navigation.PushAsync(new PaySlipForm());
                            break;
                        }

                    case "Visitor Details":
                        {
                            await Navigation.PushAsync(new ExpectedVisitorSelection());
                            break;
                        }

                    case "Vehicle Requisition":
                        {
                            await Navigation.PushAsync(new VehicleSelectionModeForm());
                            break;
                        }


                }
            }
            catch (Exception)
            {
                await DisplayAlert("Alert", "Please Choose Correct Service !!", "Ok");
            }
        }
       */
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

        async void callTaskManager()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 1;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    taskmanager.IsVisible = true;
                }
            }

        }

        async void callLeaveSystem()
        {
            string url9 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 2;
            var data9 = await url9.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data9)
            {
                if (item.Active == true)
                {
                    leaavesystem.IsVisible = true;
                }
            }

        }

        async void callAttdanceSystem()
        {
            string url10 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 3;
            var data10 = await url10.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data10)
            {
                if (item.Active == true)
                {
                    attdnsystem.IsVisible = true;
                }
            }
        }

        async void callAttdanceStatus()
        {
            string url13 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 4;
            var data13 = await url13.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data13)
            {
                if (item.Active == true)
                {
                    attdnstatus.IsVisible = true;
                }
            }
        }
        async void callPaySlip()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 5;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    payslip.IsVisible = true;
                }
            }
        }

        async void callVisitorDetails()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 6;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    visitordetails.IsVisible = true;
                }
            }
        }


        async void callVehicleRequisition()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappiconVisibal?userid=" + EmpId + "&Iconid=" + 38;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    vehiclerequisition.IsVisible = true;
                }
            }
        }

        #endregion visible

        #region naviagtion
        private async void TaskManager(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyTaskHomePage());
        }

        private async void LeaveSystem(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new LeaveSelectionModeForm());
        }

        private async void AttdnSystem(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AttendanceSummary());
        }

        private async void AttdnStatus(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StatusCheckForm());
        }
        private async void PaySlip(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PaySlipForm());
        }

        private async void visitordetailstapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ExpectedVisitorSelection());
        }
        private async void VehicleRequisitionTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehicleSelectionModeForm());
        }

        private async void OverTimeTapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new OverTime());
        }

        #endregion naviagtion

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