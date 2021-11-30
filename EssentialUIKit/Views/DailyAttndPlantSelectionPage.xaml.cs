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
    public partial class DailyAttndPlantSelectionPage : ContentPage
    {
        public SQLiteConnection conn;
        string CompanyName, CompanyId;
        public DailyAttndPlantSelectionPage()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var val = (from y in conn.Table<DailyAttendanceModel>() select y.CompanyName).ToList();
            CompanyName = val.SingleOrDefault();

            var valx = (from y in conn.Table<DailyAttendanceModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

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

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            try
            {
                var x = (((TappedEventArgs)e).Parameter) as MyClass;
                var b = x.PlantName;
                var a = x.PlantId;

                var valx = (from y in conn.Table<DailyAttendanceModel>() select y.Id).ToList();
                var id = valx.SingleOrDefault();
                DailyAttendanceModel data = new DailyAttendanceModel();

                data.Id = id;
                data.CompanyId = CompanyId;
                data.CompanyName = CompanyName;
                data.PlantId = a;
                data.PlantName = b;
                int z = 0;
                try
                {
                    z = conn.Update(data);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                if (z == 1)
                {
                    await Navigation.PushAsync(new DailyAttendanceHomePage());
                }
            }
            catch(Exception)
            {

            }
        }
    }
}