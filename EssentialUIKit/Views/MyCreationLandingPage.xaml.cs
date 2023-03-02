using EssentialUIKit.Models;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyCreationLandingPage : ContentPage
    {
        int counter ;
        public string EmpId, BaseLink;
        public SQLiteConnection conn;
        public MyCreationLandingPage(string Param)
        {
            InitializeComponent(); 
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<toggleswitchModel>();
            conn.CreateTable<PageDeciderDataModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            if (Param.Equals("Active"))
            {
              //  Funcn();
                callActiveTask();

                toggleswitchModel ts = new toggleswitchModel();
                int x = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

                if (xy.Count() == 0)
                {
                    ts.count = "1";
                    x = conn.Insert(ts);
                }
                else
                {
                    var id = xy.SingleOrDefault();
                    ts.count = "1";
                    ts.Id = id;
                    x = conn.Update(ts);
                }

            }
            else
            {
                createTask.IsVisible = false;
                //ClosedFuncn();
                callCloseTask();

                toggleswitchModel ts = new toggleswitchModel();
                int x = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

                if (xy.Count() == 0)
                {
                    ts.count = "0";
                    x = conn.Insert(ts);
                }
                else
                {
                    var id = xy.SingleOrDefault();
                    ts.count = "0";
                    ts.Id = id;
                    x = conn.Update(ts);
                }
            }

            

        }
        async void callActiveTask()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetMyCreationActive?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<Tasks>>(result);
                EventListView.ItemsSource = ResultList;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        async void callCloseTask()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetMyCreationClose?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<Tasks>>(result);
                EventListView.ItemsSource = ResultList;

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
        private async void ImageButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TaskCreationPage());
        }

        private async void OnItemTapped(object sender, SelectedItemChangedEventArgs e)
        {
            var selected = e.SelectedItem as Tasks;
            string id = selected.Id;
            string TaskHeading = selected.TaskDescription;
            string TaskDetail = selected.TaskDetailDescription;
            string CreateDate = selected.AddedDate;
            string DueDate = selected.DueDate;
            string CommitmentDate = selected.CommitmentDate;
            try
            {
                var x = e.SelectedItem as Tasks;
                var id1 = x.Id;

                MasterIdFetchTable dp = new MasterIdFetchTable();
                var ID = (from y in conn.Table<MasterIdFetchTable>() select y.Id).ToList();
                var xz = ID.Count();
                if (xz == 1)
                {
                    var val = ID.FirstOrDefault();
                    dp.MasterId = id1;
                    dp.Id = val;
                    conn.Update(dp);
                }

                else
                {
                    dp.MasterId = id1;
                    conn.Insert(dp);
                }
            }
            catch (Exception)
            {

            }

            await Navigation.PushAsync(new TaskShowingDetails(id, TaskHeading, TaskDetail, CreateDate, DueDate, CommitmentDate));
        }
    }
}