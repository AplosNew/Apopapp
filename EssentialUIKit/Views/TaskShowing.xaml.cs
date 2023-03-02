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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TaskShowing : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink;
        public string Date, numbers, today, today1, today2, idx,
            today3, today4, today5, today6, today7, today8 , create,create1,create2,create3;
        public TaskShowing(string number)
        {
            InitializeComponent();
           
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            conn = DependencyService.Get<Isqlite>().GetConnection();
            //conn.CreateTable<toggleswitchModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var xyz = (from m in conn.Table<toggleswitchModel>() select m.count).ToList();
            idx = xyz.SingleOrDefault();
            //calltasks(number);
            show.Text = number;
            calltasksshow(number);

            //callclosetask(number);


        }


        async void callOverdueAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetOverDueAssignedTask?UserId=" +EmpId+"&Date=" + Date;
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
        

        void calltasksshow(string names)
        {
               

            if (names == "OverdueAssiged")
            {
                callOverdueAssigned();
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
            if (names == "TodayAssigned")
            {
                calltodayAssigned();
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
            if (names == "FutureAssiged")
            {
                callfutureAssigned();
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
            if (names == "NextweakAssiged")
            {
                callnextweakAssigned();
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

            if (names == "OverdueCreation")
            {
                callOverdueCreation();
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
            if (names == "TodayCreation")
            {
                calltodayCreation();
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
            if (names == "FutureCreation")
            {
                callfutureCreation();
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
            if (names == "NextweakCreation")
            {
                callnextweakCreation();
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

            if (names == "CloseOnDueDateAssiged")
            {
                callontimetaskAssigned();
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

            if (names == "CloseAfterDueDateAssiged")
            {
                calllatetaskAssigned();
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

            if (names == "CloseOnDueDateCreation")
            {
                callontimecreation();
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

            if (names == "CloseAfterDueDateCreation")
            {
                calllatecreation();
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

        async void callontimetaskAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetOnTimeTaskAssigned?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<closeTask>>(result);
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


        async void calllatetaskAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetLateTaskAssigned?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<closeTask>>(result);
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


        async void callontimecreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetOnTimeTaskCreation?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<closeTask>>(result);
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


        async void calllatecreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetLateTaskCreation?UserId=" + EmpId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<closeTask>>(result);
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

        async void calltodayAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetTodayAssignedTask?UserId=" + EmpId + "&Date=" + Date;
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

        async void callfutureAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetFutureAssignedTask?UserId=" + EmpId + "&Date=" + Date;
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

        async void callnextweakAssigned()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetNextWeakAssignedTask?UserId=" + EmpId + "&Date=" + Date;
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


        async void callOverdueCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetOverDueCreateTask?UserId=" + EmpId + "&Date=" + Date;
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

        async void calltodayCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetTodayCreateTask?UserId=" + EmpId + "&Date=" + Date;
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

        async void callfutureCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetFutureCreateTask?UserId=" + EmpId + "&Date=" + Date;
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

        async void callnextweakCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetNextWeakCreateTask?UserId=" + EmpId + "&Date=" + Date;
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

        private async void OnItemTapped(object sender, SelectedItemChangedEventArgs e)
        {



            if (show.Text == "CloseOnDueDateAssiged" || show.Text == "CloseAfterDueDateAssiged" || show.Text == "CloseOnDueDateCreation" || show.Text == "CloseAfterDueDateCreation")
            {
                var selected = e.SelectedItem as closeTask;
                string id = selected.Id;
                string TaskHeading = selected.TaskDescription;
                string TaskDetail = selected.TaskDetailDescription;
                string CreateDate = selected.AddedDate;
                string DueDate = selected.DueDate;
                string CommitmentDate = selected.CommitmentDate;

                try
                {
                    var x = e.SelectedItem as closeTask;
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
            else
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
}