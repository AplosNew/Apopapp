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
        public SQLiteConnection conn;
        string EmpId;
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
            
        }

        

        private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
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
                            await Navigation.PushAsync(new VehicleCreationandStatus());
                            break;
                        }


                }
            }
            catch (Exception)
            {
                await DisplayAlert("Alert", "Please Choose Correct Service !!", "Ok");
            }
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