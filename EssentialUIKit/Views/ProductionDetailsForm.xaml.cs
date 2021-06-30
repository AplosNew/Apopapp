using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.ViewModels;

namespace EssentialUIKit.Views
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class ProductionDetailsForm : ContentPage
	{
        public SQLiteConnection conn;
        string BaseLink;
        string prodorderid,pid,eid,sid;

        public ProductionDetailsForm ()
		{
			InitializeComponent ();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<Wkcentermodel>();
            
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<EntityModel>() select y.ProcessName).ToList();
            string pro = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<EntityModel>() select y.EntName).ToList();
            string Entn = valuey.SingleOrDefault();

            var valuez = (from y in conn.Table<EntityModel>() select y.Shiftname).ToList();
            string shf = valuez.SingleOrDefault();

            var valuea = (from y in conn.Table<EntityModel>() select y.entityid).ToList();
            eid = valuea.SingleOrDefault();

            var valueb = (from y in conn.Table<EntityModel>() select y.ShiftId).ToList();
            sid = valueb.SingleOrDefault();

            var valuec = (from y in conn.Table<EntityModel>() select y.ProcessId).ToList();
            pid = valuec.SingleOrDefault();

            if (pro !=null && Entn!=null && shf!=null)
            {
                lbl.IsVisible = true;
                lbl.Text =Entn+"  |  "+pro+"  |  "+shf;
            }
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
        private async void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            var x = (ProductionSummary)e.ItemData;
            var Id = x.Id;
            var Wkid = x.WorkCenterMasterId;
            var wkn = x.WorkCenter;
            var shift = x.ProductionShift;
          


            DateTime obj = DateTime.Today;
            string day = obj.Day.ToString("00");
            string month = obj.Month.ToString("00");
            string year = obj.Year.ToString();
            string sourceDateText = year.ToString() + "-" + month.ToString() + "-" + day.ToString();

            try
            {
                string url = BaseLink + "/api/ProductionSummary/GetPRSO?ProdnDate=" + sourceDateText + "&EntityId=" + eid + "&ProcessId=" + pid + "&ShiftId=" + sid + "&WkCenterId=" + Wkid;

                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ProductionSummary>>();

                if (data != null)
                {
                    foreach (ProductionSummary prod in data)
                    {
                        prodorderid = prod.ProductionOrderId;

                    }
                }

                Wkcentermodel wk = new Wkcentermodel();
                Wkcentermodel wkx = new Wkcentermodel();
                var ID = (from y in conn.Table<Wkcentermodel>() select y.Id).ToList();
                var xz = ID.Count();
                if (xz == 1)
                {
                    var val = ID.FirstOrDefault();
                    wk.WkCenterId = Wkid;
                    wk.Id = val;
                    wk.WkCenterName = wkn;
                    wk.ProductionOrderId = prodorderid;
                    conn.Update(wk);

                }

                else
                {
                    wkx.WkCenterId = Wkid;
                    wkx.WkCenterName = wkn;
                    wkx.ProductionOrderId = prodorderid;
                    conn.Insert(wkx);

                }

            }

            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
           
            Device.BeginInvokeOnMainThread(async () =>
            {
                string action = await DisplayActionSheet("What do u want to do ?", "CANCEL", "DETAILS");
                if (action == "DETAILS")
                {                  
                  await Navigation.PushAsync(new ProductionDescpForm());
                }

                else
                {
                    return;
                }
            });


        }
        //private async void Iconexample_Activated(object sender, EventArgs e)
        //{
        //    await Navigation.PushAsync(new HomePage("1"));
        //}

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new Production2ndForm());
        }

    }
}


