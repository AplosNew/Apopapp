using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RejectionDetailsForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink;
        public RejectionDetailsForm()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            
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
        private void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            var x = (QMSRejection)e.ItemData;
            var Shiftname = x.Shift;
            var Id = x.Id;
            List<QMSRejection> DataToDelete = new List<QMSRejection>();

            var rej = new QMSRejection();
            rej.Id = Id;
            DataToDelete.Add(rej);


            Device.BeginInvokeOnMainThread(async () =>
            {
                string action = await DisplayActionSheet("What do you want to do ?", "CANCEL", "DELETE");
                if (action == "DELETE")
                {
                    string urlx =BaseLink+ "/api/QMSRejection/Delete";
                    var client = new HttpClient();
                    client.BaseAddress = new Uri(urlx);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                    StringContent content = new StringContent(JsonConvert.SerializeObject(DataToDelete), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(urlx, content);

                    await Navigation.PushAsync(new RejectionDetailsForm());
                }

                else
                {
                    return;
                }
            });


        }

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RejectionEntryForm());
        }

        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HomePage("1"));
        }

    }
}