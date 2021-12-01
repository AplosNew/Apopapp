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
    public partial class ToCrossCheckDetails : ContentPage
    {
        public SQLiteConnection conn; 
        string uid;
        public ToCrossCheckDetails()
        {
            InitializeComponent(); 
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<ChoosePage>();
            var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Page).ToList();
            uid = xy.SingleOrDefault();
            lbl.Text = uid + " Tasks";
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
            try
            {
                var x = (TaskDetailData)e.ItemData;
                var id = x.Id;

                MasterIdFetchTable dp = new MasterIdFetchTable();
                var ID = (from y in conn.Table<MasterIdFetchTable>() select y.Id).ToList();
                var xz = ID.Count();
                ChoosePage p = new ChoosePage();
                var IDx = (from y in conn.Table<ChoosePage>() select y.Id).ToList();
                var zx = IDx.Count();

                if (xz == 1)
                {
                    var val = ID.FirstOrDefault();
                    dp.MasterId = id;
                    dp.Id = val;
                    conn.Update(dp);
                }

                else
                {
                    dp.MasterId = id;
                    conn.Insert(dp);
                }
                if (uid.Contains("Active"))
                {
                    if (zx == 1)
                    {
                        var val = IDx.FirstOrDefault();
                        p.Page = "CrossCheck Active";
                        p.Id = val;
                        conn.Update(p);
                    }

                    else
                    {
                        p.Page = "CrossCheck Active";
                        conn.Insert(p);
                    }
                }
                else
                {
                    if (zx == 1)
                    {
                        var val = IDx.FirstOrDefault();
                        p.Page = "CrossCheck Close";
                        p.Id = val;
                        conn.Update(p);
                    }

                    else
                    {
                        p.Page = "CrossCheck Close";
                        conn.Insert(p);
                    }
                }
                await Navigation.PushAsync(new ModificationNav());
            }catch(Exception)
            {

            }
        }

    }
}