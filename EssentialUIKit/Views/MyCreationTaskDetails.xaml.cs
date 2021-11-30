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
    public partial class MyCreationTaskDetails : ContentPage
    {
        public SQLiteConnection conn;
        public MyCreationTaskDetails()
        {
            InitializeComponent(); 
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Page).ToList();
            var id = xy.SingleOrDefault();
            var xyz = (from m in conn.Table<toggleswitchModel>() select m.count).ToList();
            var idx = xyz.SingleOrDefault();
            if (idx.Equals("0"))
            {
                lbl.Text = id + " Closed Tasks";
            }
            else
            {
                lbl.Text = id + " Active Tasks";
            }
        }

        private async void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try {
                var x = (TaskDetailData)e.ItemData;
                var id = x.Id;

                MasterIdFetchTable dp = new MasterIdFetchTable();
                var ID = (from y in conn.Table<MasterIdFetchTable>() select y.Id).ToList();
                var xz = ID.Count();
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

                await Navigation.PushAsync(new UpdateTasksBottomNav());
            }catch(Exception)
            {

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

    }
}