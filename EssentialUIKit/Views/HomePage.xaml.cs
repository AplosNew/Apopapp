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
        string PlantId, PlantName, BaseLink,PlntParam;
        public SQLiteConnection conn;
        public HomePage(string param)
        {
            InitializeComponent();
            PlntParam = param;

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

            var val = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyName).ToList();
            CompanyName = val.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            string Uid = valuex.SingleOrDefault();

            CompanyLabel.Text = CompanyName;
            UserLbl.Text = "User:- " + Uid;

            if (PlntParam.Equals("1"))
            {
               var valy = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
               string PlantParm = valy.SingleOrDefault();

                var valz = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
                string TempPId = valz.SingleOrDefault();

                PlantPicker.Text = PlantParm;
                PlantId = TempPId;
                CallPlant(CompanyId);
            }
            else
            {
                CallPlant(CompanyId);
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
        async void CallPlant(string CompanyId)
        {
            try
            {
                var Value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
                string BaseLinkVal = Value.SingleOrDefault();
                string url = BaseLinkVal + "/api/Organization/GetPlantList?companyId=" + CompanyId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                PlantPicker.DataSource = data;
                PlantPicker.DisplayMemberPath = "Text";
                PlantPicker.SelectionChanged += PlantPickerSelect;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        protected void PlantPickerSelect(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var item = (MyClass)PlantPicker.SelectedItem;
            var x = item.Value;
            var y = item.Text;
            PlantId = x;
            PlantName = y;

            if (PlantName != null && PlantId != null)
            {
                PlntSave.IsVisible = true;
            }

        }

        private void PlntSave_Clicked(object sender, EventArgs e)
        {
            try
            {
                var valx = (from y in conn.Table<ButtonHiderCounter>() select y.Id).ToList();
                var id = valx.SingleOrDefault();
                ButtonHiderCounter data = new ButtonHiderCounter();

                data.Id = id;
                data.CompanyId = CompanyId;
                data.CompanyName = CompanyName;
                data.PlantId = PlantId;
                data.PlantName = PlantName;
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
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Alert", "You have been LoggedIn Plant", "Ok");
                    });
                }
                PlntSave.IsVisible = false;
            }catch(Exception)
            {

            }
        }

        private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                var x = e.ItemData as HomePageModel;
                if (PlantId != null)
                {
                    switch (x.EmployeeName)
                    {
                        case "Production Form":
                            await Navigation.PushAsync(new ProductionBookingForm());
                            break;

                        //case "Inspection Form":
                        //    await Navigation.PushAsync(new InspectionDetailsForm());
                        //    break;

                        //case "Rejection Form":
                        //    await Navigation.PushAsync(new RejectionDetailsForm());
                        //    break;

                        case "Order Control Status":
                            await Navigation.PushAsync(new OrderControlStatusPage());
                            break;

                        case "EmpWise Production":
                            await Navigation.PushAsync(new EmpWiseProduction());
                            break;

                        case "Sauda Booking":
                            await Navigation.PushAsync(new FarmingSauda());
                            break;

                        case "Packet Scan":
                            await Navigation.PushAsync(new ScanningChoosePage());
                            break;

                        case "Waste Entry":
                            await Navigation.PushAsync(new WasteTransactionForm());
                            break;

                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Alert", "Please choose your Plant !", "Ok");
                    });
                }
            }catch(Exception)
            {

            }
        }

        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            conn.Execute("delete from ButtonHiderCounter");
            await Navigation.PushAsync(new AppDeciderForm());
        }
    }
}