using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EssentialUIKit.DataService;
using EssentialUIKit.Models;
using EssentialUIKit.ViewModels;
using Plugin.Connectivity;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TaskNotificationPage : ContentPage
    {
        public SQLiteConnection conn;
        public TaskNotificationPage()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<ReadStatusModel>();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

        }
        private async void MyCards_tapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try {
                var x = (TaskNotificationsListModel)e.ItemData;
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

                ReadStatusModel rd = new ReadStatusModel();
                var IDx = (from y in conn.Table<ReadStatusModel>() select y.Id).ToList();
                var z = IDx.Count();
                if (z == 1)
                {
                    var val = IDx.FirstOrDefault();
                    rd.Status = "Task";
                    rd.Id = val;
                    conn.Update(rd);
                }

                else
                {
                    rd.Status = "Task";
                    conn.Insert(rd);
                }
                await Navigation.PushAsync(new NotificationsNavForm());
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