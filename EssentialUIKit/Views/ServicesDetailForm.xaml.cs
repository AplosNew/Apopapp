using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using EssentialUIKit.Models;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ServicesDetailForm : ContentPage
    {
        public ServicesDetailForm()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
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

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BillingForm());
        }

        //private async void Iconexample_Activated(object sender, EventArgs e)
        //{
        //    await Navigation.PushAsync(new MyAppHomePage());
        //}
     
        //private void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        //{
        //    var x = (EmployeeData)e.ItemData;
        //    var Id = x.Id;
        //    List<EmployeeData> DataToDelete = new List<EmployeeData>();

        //    var empx = new EmployeeData();
        //    empx.Id = Id;
        //    DataToDelete.Add(empx);

            
        //    Device.BeginInvokeOnMainThread(async () =>
        //    {
        //        string action = await DisplayActionSheet("What do u want to do ?", "CANCEL", "DELETE");
        //        if (action == "DELETE")
        //        {
        //            string urlx = BaseLink + "/api/EmployeeData/Delete";
        //            var client = new HttpClient();
        //            client.BaseAddress = new Uri(urlx);

        //            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToDelete), Encoding.UTF8, "application/json");
        //            HttpResponseMessage response = await client.PostAsync(urlx, content);

        //            if(response.IsSuccessStatusCode)
        //            {
        //                await Navigation.PushAsync(new ServicesDetailForm());
        //            }
                   
        //        }
        //        else
        //        {
        //            return;
        //        }
        //    });

        //}
    }
}