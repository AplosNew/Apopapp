using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.XForms.Buttons;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyTaskHomeClosed
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink;
        public string Date, numbers;
        public MyTaskHomeClosed()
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
            conn.CreateTable<toggleswitchModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            callTask();
            callAssignetTask();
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

        async void callTask()
        {
            string url = BaseLink + "/api/MyTask/GetMenu?EmpId=" + EmpId + "&taskstatus=Closed";

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].TaskType == "CrossCheckBy")
                        {
                            crosscheck.Text = x[i].NoOfTasks;
                        }
                        if (x[i].TaskType == "CheckBy")
                        {
                            check.Text = x[i].NoOfTasks;
                        }
                        if (x[i].TaskType == "ApproveBy")
                        {
                            approved.Text = x[i].NoOfTasks;
                        }
                        if (x[i].TaskType == "MyTasks")
                        {
                            task.Text = x[i].NoOfTasks;
                        }
                        if (x[i].TaskType == "Home")
                        {
                            creation.Text = x[i].NoOfTasks;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }

        }

        async void callMyCreation()
        {
            string url = BaseLink + "/api/DetentionAPI/GetCloseTask?UserId=" + EmpId ;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ActiveList>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].Dated == "OnTimeTaskCreation")
                        {
                            ontimetask.Text = x[i].Counted + " tasks" + " >";
                        }
                        if (x[i].Dated == "LateTaskCreation")
                        {
                            latetask.Text = x[i].Counted + " tasks" + " >";
                        }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        async void callAssignetTask()
        {
            string url = BaseLink + "/api/DetentionAPI/GetCloseTask?UserId=" + EmpId;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ActiveList>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].Dated == "OnTimeTaskAssigned")
                        {
                            ontimetask.Text = x[i].Counted + " tasks" + " >";
                        }
                        if (x[i].Dated == "LateTaskAssigned")
                        {
                            latetask.Text = x[i].Counted + " tasks" + " >";
                        }
                       
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }


       
        private async void active(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyTaskHomePage());
        }

        private void mycreation(object sender, EventArgs e)
        {
            callAssignetTask();
            assignedtasktext.TextColor = Color.Gray;
            assigntaskbox.IsVisible = false;
            mycreationbox.IsVisible = true;
            mycreationtext.TextColor = Color.Black;
        }

        private void assignedtask(object sender, EventArgs e)
        {
            callMyCreation();
            assignedtasktext.TextColor = Color.Black;
            assigntaskbox.IsVisible = true;
            mycreationbox.IsVisible = false;
            mycreationtext.TextColor = Color.Gray;
        }

        private async void mycreationicon(object sender, EventArgs e)
        {
            try
            {
                toggleswitchModel ts = new toggleswitchModel();
                int z = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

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
                await Navigation.PushAsync(new MyCreationLandingPage("Closed"));

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        private async void mytask(object sender, EventArgs e)
        {
            try
            {
                toggleswitchModel ts = new toggleswitchModel();
                int z = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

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
                await Navigation.PushAsync(new MyTasksLandingPage("Closed"));
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        private async void tocheck(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyTaskToCheck("Closed"));
        }

        private async void tocrosscheck(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyTaskToCrossCheck("Closed"));
        }

        private async void toapproved(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyTaskToApprove("Closed"));
        }

        private async void ontime(object sender, EventArgs e)
        {
            if (mycreationbox.IsVisible == false)
            {
                await Navigation.PushAsync(new TaskShowing("CloseOnDueDateCreation"));
            }
            else
            {
                await Navigation.PushAsync(new TaskShowing("CloseOnDueDateAssiged"));
            }
        }
        private async void late(object sender, EventArgs e)
        {
            if (mycreationbox.IsVisible == false)
            {
                await Navigation.PushAsync(new TaskShowing("CloseAfterDueDateCreation"));
            }
            else
            {
                await Navigation.PushAsync(new TaskShowing("CloseAfterDueDateAssiged"));
            }
        }
    }
}