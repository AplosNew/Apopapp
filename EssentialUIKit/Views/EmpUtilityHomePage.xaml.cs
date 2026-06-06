using EssentialUIKit.Models;
using Flurl.Http;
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


    public partial class EmpUtilityHomePage : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, Plant, BaseLink;
        public EmpUtilityHomePage()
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
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Plant = valuey.SingleOrDefault();

            #region lable text
            shiftchangelabel.Text = "Shift\nchange";
            goodworklabel.Text = "Good Work\nEntry";
            budgetcodelabel.Text = "Budget\ncode";
            employeeservicelabel.Text = "Employee\nService";
            visitorlabel.Text = "Visitor\nVerification";
            employeefeedbacklabel.Text = "Employee\nFeedback";
            dailyattendancelabel.Text = "Daily Att\nVerfi";
            #endregion lable text

            // Plntlbl.Text = Plant;
            UserLbl.Text = "UserId : " + EmpId;
            callshiftchange();
            callgoodwork();
            callbudgetcode();
            callemployeeservice();
            callvisitorverification();
            callemployeefeedback();
            calldailyattendance();
            callEmpInControll();
            callAttendanceCheck();
            callChheckAttdn();
            callScanBarcode();
            callVehicleApprove();
            callBusVerification();
        }

        #region visible

        async void callgoodwork()
        {

            string url8 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 8;
            var data8 = await url8.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data8)
            {
                if (item.Active == true)
                {
                    goodwork.IsVisible = true;
                }
                
            }

        }

        async void callbudgetcode()
        {
            string url9 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 9;
            var data9 = await url9.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data9)
            {
                if (item.Active == true)
                {
                    budgetcode.IsVisible = true;
                }
               
            }

        }

        async void callemployeeservice()
        {
            string url10 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 10;
            var data10 = await url10.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data10)
            {
                if (item.Active == true)
                {
                    employeeservice.IsVisible = true;
                }
                
            }
        }

        async void callvisitorverification()
        {
            string url13 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 13;
            var data13 = await url13.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data13)
            {
                if (item.Active == true)
                {
                    visitor.IsVisible = true;
                }
                
            }
        }
        async void callemployeefeedback()
        {
            string url11 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 11;
            var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data11)
            {
                if (item.Active == true)
                {
                    employeefeedback.IsVisible = true;
                }
                
            }
        }

        async void calldailyattendance()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 12;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    dailyattendance.IsVisible = true;
                }
                 
            }

        }
        async void callshiftchange()
        {
            string url7 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 7;
            var data7 = await url7.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data7)
            {
                if (item.Active == true)
                {
                    shiftchange.IsVisible = true;
                } 
            }

        }

        async void callEmpInControll()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 22;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    incontrol.IsVisible = true;
                }

            }

        }

        async void callAttendanceCheck()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 23;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    checkattendance.IsVisible = true;
                }

            }

        }

        async void callChheckAttdn()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 24;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    checkattdn.IsVisible = true;
                }

            }

        }

        async void callScanBarcode()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 25;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    barcodescan.IsVisible = true;
                }

            }

        }

        async void callVehicleApprove()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 29;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    //VehicleApprove.IsVisible = true;
                }

            }

        }

        async void callBusVerification()
        {
            string url12 = BaseLink + "/api/DetentionAPI/getmyappicon?userid=" + EmpId + "&Iconid=" + 41;
            var data12 = await url12.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data12)
            {
                if (item.Active == true)
                {
                    busverfy.IsVisible = true;
                }

            }

        }
        #endregion visible


        #region naviagtion
        private async void Shifychange(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ShiftChangeForm());
        }

        private async void Goodwork(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PhysicalVerifyForm());
        }

        private async void Budgetcode(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BudgetCodeForm());
        }

        private async void Employeeservice(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ServicesDetailForm());
        }
        private async void visitorverification(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GateInOutSelectionPage());
        }

        private async void Employeefeedback(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmployeeFeedbackForm());
        }

        private async void Dailyattendance(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new InOutSelectionPage());
        }

        private async void Incontrol(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new InControl());
        }

        private async void Checkattendance(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SevenDaysAttendance());
        }

        private async void checkattdnce(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CheckAttdance());
        }

        private async void scanbarcode(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ScanData());
        }

        private async void vehicleapprove(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehicleApprove());
        }

        private async void adavncetap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Advance());
        }

        private async void BusVerfyTap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TransportInOutSelectionPage());
        }

        private async void BudgetchangeTap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BudgetCodeChange());
        }


        #endregion naviagtion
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