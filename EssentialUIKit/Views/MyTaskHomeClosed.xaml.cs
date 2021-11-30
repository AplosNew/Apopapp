using EssentialUIKit.DataService;
using EssentialUIKit.Models;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyTaskHomeClosed
    {
        public SQLiteConnection conn;
        public MyTaskHomeClosed()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<toggleswitchModel>(); 
          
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
        private async void Myview_ItemTapped(object sender, Syncfusion.ListView.XForms.ItemTappedEventArgs e)
        {
            try
            {
                var x = e.ItemData as Article;
                toggleswitchModel ts = new toggleswitchModel();
                int z = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

                switch (x.Name)
                {
                    case "My Creation":
                        if (xy.Count() == 0)
                        {
                            ts.count = "0";
                            z = conn.Insert(ts);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            ts.count = "0";
                            ts.Id = id;
                            z = conn.Update(ts);
                        }
                        await Navigation.PushAsync(new MyCreationLandingPage("Closed"));
                        break;
                    case "My Tasks":
                        if (xy.Count() == 0)
                        {
                            ts.count = "0";
                            z = conn.Insert(ts);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            ts.count = "0";
                            ts.Id = id;
                            z = conn.Update(ts);
                        }
                        await Navigation.PushAsync(new MyTasksLandingPage("Closed"));
                        break;
                    case "To Approve":
                        await Navigation.PushAsync(new MyTaskToApprove());
                        break;

                    case "To Cross-Check":
                        await Navigation.PushAsync(new MyTaskToCrossCheck());
                        break;

                    case "To Check":
                        await Navigation.PushAsync(new MyTaskToCheck());
                        break;

                }
            }
            catch(Exception)
            {

            }
        }

        private async void BackButton_Clicked(object sender, System.EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void switch_Toggled(object sender, ToggledEventArgs e)
        {
            await Navigation.PopAsync() ;
        }
    }
}