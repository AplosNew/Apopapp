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
    public partial class DailyAttendanceHomePage : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId,Plant;
        public DailyAttendanceHomePage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var valuex = (from y in conn.Table<DailyAttndUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<DailyAttendanceModel>() select y.PlantName).ToList();
            Plant = valuey.SingleOrDefault();
            Plntlbl.Text = Plant;
            UserLbl.Text = "UserId : " + EmpId;
        }
        private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                
            var x = e.ItemData as HomePageModel;
          
            switch (x.EmployeeName)
            {                             
                case "Daily Attendance Verification":
                        await Navigation.PushAsync(new InOutSelectionPage());
                        break;
               
                //case "Good Work Entry":
                //        await Navigation.PushAsync(new GoodWorkEntry());
                //        break;
             }

          }
          catch (Exception)
          {
                await DisplayAlert("Alert", "Please Choose Correct Service !!", "Ok");
          }
        
        }
        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            conn.Execute("delete from DailyAttendanceModel");
            await Navigation.PushAsync(new AppDeciderForm());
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