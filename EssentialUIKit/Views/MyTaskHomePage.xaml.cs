using EssentialUIKit.DataService;
using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Model = EssentialUIKit.Models.TaskNotificationsListModel;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{  
   
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyTaskHomePage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink;
        public MyTaskHomePage()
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
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            string url = BaseLink+"/api/MyTask/GetUnreadComments?EmpId=" + EmpId;
            string urlx = BaseLink+"/api/MyTask/GetUnreadTasks?EmpId=" + EmpId;

            Function(url,urlx);
        }
        async void Function(string url,string urlx)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Model>>();
                if (data.Count() > 0)
                {
                    bd3.IsVisible = true;
                }
                else
                {
                    bd1.IsVisible = true;
                }
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Model>>();
                if (datax.Count() > 0)
                {
                    bd4.IsVisible = true;
                }
                else
                {
                    bd2.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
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
                            ts.count = "1";
                            z = conn.Insert(ts);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            ts.count = "1";
                            ts.Id = id;
                            z = conn.Update(ts);
                        }
                        await Navigation.PushAsync(new MyCreationLandingPage("Active"));
                        break;
                    case "My Tasks":
                        if (xy.Count() == 0)
                        {
                            ts.count = "1";
                            z = conn.Insert(ts);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            ts.count = "1";
                            ts.Id = id;
                            z = conn.Update(ts);
                        }
                        await Navigation.PushAsync(new MyTasksLandingPage("Active"));
                        break;
                    case "To Approve":
                        await Navigation.PushAsync(new MyTaskToApprove());
                        break;
                    //case "Update":
                    //    await Navigation.PushAsync(new MyTaskToUpdate());
                    //    break;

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
            await Navigation.PushAsync(new MyTaskHomeClosed());
        }
        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChatConversationForm());
        }

        private async void TapGestureRecognizer_Tapped_1(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TaskNotificationPage());
        }
    }
}