using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    
    public partial class TaskShowingDetails : ContentPage
    {
        string BaseLink, idx;
        public SQLiteConnection conn;
        public TaskShowingDetails(string id, string TaskHeading, string TaskDetail, string CreateDate, string DueDate, string CommitmentDate)
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            //conn.CreateTable<toggleswitchModel>();
            Heading.Text =TaskHeading;
            Discription.Text ="Discription : " + TaskDetail;
            createdate.Text = "Assign: " + CreateDate;
            duedate.Text = "Due: " + DueDate;
            commited.Text = "Commitment: "+ CommitmentDate;
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var xyz = (from m in conn.Table<toggleswitchModel>() select m.count).ToList();
            idx = xyz.SingleOrDefault();
            if (idx.Equals("0"))
            {
                toopenorclose.Text = "Open Task ?";
            }
            else
            {
                toopenorclose.Text = "Close Task ?";
            }

            callpersonInTask(id);
            callchats(id);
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
        

        async void callpersonInTask(string id)
        {

            string Url = BaseLink + "/api/DetentionAPI/GetTaskAssignedDetail?Id=" + id;

            try
            {
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<AssignTaskDatals>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].AuthorizationType == "CreatedBy")
                        {
                            createframe.IsVisible = true;
                            createby.Text = x[i].EmployeeName;
                            createimage.Source = BaseLink + "/POPResources/EmployeeProfiles/EmpPic/" + x[i].EmpPicPath;
                        }
                        if (x[i].AuthorizationType == "AssignTo")
                        {
                            assignframe.IsVisible = true;
                            assignto.Text = x[i].EmployeeName;
                            assignimage.Source = BaseLink + "/POPResources/EmployeeProfiles/EmpPic/" + x[i].EmpPicPath;
                        }
                        if (x[i].AuthorizationType == "CheckBy")
                        {
                            checkframe.IsVisible = true;
                            checkby.Text = x[i].EmployeeName;
                            checkimage.Source = BaseLink + "/POPResources/EmployeeProfiles/EmpPic/" + x[i].EmpPicPath;
                        }
                        if (x[i].AuthorizationType == "CrossCheckBy")
                        {
                            crosscheckframe.IsVisible = true;
                            crosscheckby.Text = x[i].EmployeeName;
                            crosscheckimage.Source = BaseLink + "/POPResources/EmployeeProfiles/EmpPic/" + x[i].EmpPicPath;
                        }

                        if (x[i].AuthorizationType == "ApproveBy")
                        {
                            approvframe.IsVisible = true;
                            approved.Text = x[i].EmployeeName;
                            approvimage.Source = BaseLink + "/POPResources/EmployeeProfiles/EmpPic/" + x[i].EmpPicPath;
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
           
        }
        async void callchats(string id)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetTaskChats?Id=" + id;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<ChatTask>>(result);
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

        private async void popteamlist(object sender, EventArgs e)
        {
            await DisplayAlert("Team Member", "Create by :" + createby.Text + "\n" + "Assign To: " + assignto.Text + "\n" + "Check by: " + checkby.Text + "\n" + "CrossCheck By: " + crosscheckby.Text + "\n" + "Approv By: " + approved.Text, "ok");
        }

        private async void ForOpenORClose(object sender, EventArgs e)
        {
            toopenorclose.IsEnabled = false;
            await Navigation.PushAsync(new UpdateTasksNav());
            toopenorclose.IsEnabled = true;
        }
    }
}