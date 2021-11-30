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
    public partial class EmpWiseProdDetail : ContentPage
    {
        public SQLiteConnection conn;
        string pid, eid, sid,wkname;

        public EmpWiseProdDetail()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<Wkcentermodel>();
            conn.CreateTable<DailyPoId>();
            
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

            var valued = (from y in conn.Table<DailyProductionWkCenter>() select y.WkCenterName).ToList();
            wkname = valued.SingleOrDefault();

            if (pro != null && Entn != null && shf != null && wkname!=null)
            {
                lbl.IsVisible = true;
                lbl.Text = Entn + "  |  " + pro + "  |  " + shf+" | "+wkname;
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
   
        private void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                var x = (EmpWiseProd)e.ItemData;
                var pid = x.ProductionOrderId;
                var opid = x.OperationVariationId;

                DailyPoId dp = new DailyPoId();
                var ID = (from y in conn.Table<DailyPoId>() select y.Id).ToList();
                var xz = ID.Count();
                if (xz == 1)
                {
                    var val = ID.FirstOrDefault();
                    dp.PrId = pid;
                    dp.Id = val;
                    dp.OperationId = opid;
                    conn.Update(dp);
                }

                else
                {
                    dp.PrId = pid;
                    dp.OperationId = opid;
                    conn.Insert(dp);
                }


                Device.BeginInvokeOnMainThread(async () =>
                {
                    string action = await DisplayActionSheet("What do u want to do ?", "CANCEL", "DETAILS");
                    if (action == "DETAILS")
                    {
                        await Navigation.PushAsync(new EmpWiseProdDescpForm());
                    }

                    else
                    {
                        return;
                    }
                });
            }
            catch(Exception)
            {

            }
        }

        private async void Iconexample_Activated(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HomePage("1"));
        }

        private async void button_click(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmpWise2ndForm());
        }
    }
}