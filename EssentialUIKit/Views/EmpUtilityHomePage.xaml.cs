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
    public partial class EmpUtilityHomePage : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId,Plant;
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
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Plant = valuey.SingleOrDefault();
            Plntlbl.Text = Plant;
            UserLbl.Text = "UserId : " + EmpId;
        }
        private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            var x = e.ItemData as HomePageModel;
          try
          { 
                switch (x.EmployeeName)
            {
                case "Shift Change":
                    await Navigation.PushAsync(new ShiftAttndForm());
                    break;

                case "Good Work Entry ":
                    await Navigation.PushAsync(new PhysicalVerifyForm());
                    break;

                case "Budget Code":
                    await Navigation.PushAsync(new BudgetCodeForm());
                    break;
               
                case "Employee Services":
                    await Navigation.PushAsync(new ServicesDetailForm());
                    break;

                case "Daily Attendance":
                        await Navigation.PushAsync(new StatusCheckForm());
                        break;
                case "Shift Change New":
                        await Navigation.PushAsync(new ShiftChangeForm());
                        break;

                case "Good Work Entry":
                        await Navigation.PushAsync(new GoodWorkEntry());
                        break;
                }


          }
          catch (Exception)
          {
                await DisplayAlert("Alert", "Please Choose Correct Service !!", "Ok");
          }
        
        }
        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            conn.Execute("delete from EmpUtilityModel");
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