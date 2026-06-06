using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net;
using Syncfusion.XForms.Buttons;
namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QualityAction : ContentPage
    {
        public SQLiteConnection conn;
        int Count = 1;
        public string ip, PlantId, BaseLink, Userid, sysadmin, EmpId;
        public string FDate, TDate , ResponsiblePersonId;
        public QualityAction()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            // Date = DateTime.Now.ToString("yyyy-MMM-dd");
            // date.Text = Date;


            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();
            calluserinfo(UserIds);

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            DateTime NOWS = DateTime.Now;
            //ToDateEntry.Date = DateTime.Now;
            //FromDateEntry.Date = new DateTime(NOWS.Year, NOWS.Month, 1);
            FDate = DateTime.Now.AddDays(-365).ToString("dd-MMM-yyyy");
            TDate = DateTime.Now.ToString("dd-MMM-yyyy");
            CallAssignedTo();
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

        private void Action_Clicked(object sender, EventArgs e)
        {
            update.TextColor = Color.LightGreen;
            action.TextColor = Color.White;
            Chekinglist.IsVisible = false;
            Updatescreen.IsVisible = true;
            Updatelist.IsVisible = true;
            Updatelist.IsVisible = true;
            Entryscreen.IsVisible = false;
            Inputfield.IsVisible = false;
        }

        private void Update_Clicked(object sender, EventArgs e)
        {
            action.TextColor = Color.LightGreen;
            update.TextColor = Color.White;
            Updatelist.IsVisible = false;
            Updatescreen.IsVisible = false;
            Entryscreen.IsVisible = true;
            Inputfield.IsVisible = true;
        }
        private void Clear_clicked(object sender, EventArgs e)
        {
            ResponsiblePersonId = null;
            ResponsiblePicker.Text = null;
        }
        
        /*private void From_DateSelected(object sender, DateChangedEventArgs e)
        {
            FDate = e.OldDate.ToString("dd-MMM-yyyy");
            FDate = e.NewDate.ToString("dd-MMM-yyyy");
        }

        private void To_DateSelected(object sender, DateChangedEventArgs e)
        {
            TDate = e.OldDate.ToString("dd-MMM-yyyy");
            TDate = e.NewDate.ToString("dd-MMM-yyyy");
        }*/
        async void calluserinfo(string UsersysId)
        {
            try
            {
                var currentVersion = VersionTracking.CurrentVersion;

                string url = BaseLink + "/api/DetentionAPI/GetEmployeedetails?EmployeeSysId=" + UsersysId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInfo>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].EmployeeCode;
                    var z = x[0].EmployeeName;
                    var w = x[0].SystemID;
                    ResponsiblePersonId = w;
                    ResponsiblePicker.Text = z;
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
        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeQualityUpdate";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ResponsiblePicker.DataSource = data;
                ResponsiblePicker.DisplayMemberPath = "Name";
                ResponsiblePicker.Margin = new Thickness(8, 3, 0, -3);
                ResponsiblePicker.SelectionChanged += Assigned_select;
                ResponsiblePicker.HeightRequest = 40;
                ResponsiblePicker.TextSize = 16;
                ResponsiblePicker.ShowBorder = true;
                ResponsiblePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Assigned_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ResponsiblePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            ResponsiblePersonId = Id;
        }

        private void Go_clicked(object sender, EventArgs e)
        {
            Count = 2;
            Inputfield.IsVisible = false;
            Chekinglist.IsVisible = true;
            CallQualityControll(FDate, TDate, ResponsiblePersonId);
        }
        async void CallQualityControll(string FromDate, string ToDate, string ResponsiblePersonId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityControll?FromDate=" + FromDate + "&ToDate=" + ToDate + "&ResponsiblePersonId=" + ResponsiblePersonId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityControll>>(result);
                Chekinglist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
            Count = 3;
           // var PCode = e.AddedItems[0];
            try
            {

                QualityControll row = (QualityControll)Chekinglist.SelectedItem;
                if (row != null)
                {
                    QualityUpdateList.IsVisible = true;
                    Chekinglist.IsVisible = false;
                    CallQualityControllUpdate(row.HeaderId);
                }
                else
                {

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
        async void CallQualityControllUpdate(string HeaderId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityActionUpdateParameter?HeaderId=" + HeaderId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityControllUpdate>>(result);
                QualityUpdateList.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private async void QualityUpdate_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
            // var PCode = e.AddedItems[0];
            try
            {

                QualityControllUpdate row = (QualityControllUpdate)QualityUpdateList.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new QualityActionUpdate(row.ParameterId));
                }
                else
                {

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

        protected override bool OnBackButtonPressed()
        {
            if (Count == 1)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushAsync(new Transection());
                });
            }
            if(Count == 2)
            {
                QualityUpdateList.IsVisible = false;
                Chekinglist.IsVisible = false;
                Inputfield.IsVisible = true;
                Count = 1;

            }
            if (Count == 3)
            {
                Inputfield.IsVisible = false;
                QualityUpdateList.IsVisible = false;
                Chekinglist.IsVisible = true;
                Count = 2;
            }
            return true;

        }
    }
}