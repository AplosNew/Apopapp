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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QualityControlChild : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, ResponsiblePersonID, status, path = "/api/ItemScan/";
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, EmployeeId, Remarks, WkCenterId;
        string POID, PeriodId, IssueID, LotNo, PlantType, MasterID, Value, ResponsiblePersonId, GradeId, ActionId;
        public QualityControlChild(string masterId,string Issueid)
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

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

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();



            var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            string UserId = IDy.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            MasterID = masterId;
            IssueID = Issueid;
            CallGeneralIsue();
            CallGrade();
            CallActionTaken();
            CallWorkCenter();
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
        async void CallGeneralIsue()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityChildList?IssueId=" + IssueID + "&PId=" + MasterID;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityChild>>(result);
                //Creationlist.ItemsSource = ResultList;
                if (ResultList != null)
                {
                    var x = ResultList.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].SNO == "1.00")
                        {
                            serialno.Text = "SNO:" + " " + x[i].SNO;
                            parameter.Text = "Parameters:" + " " + x[i].ItemName;
                            uom.Text = "uom:" + " " + x[i].UOM;
                            min.Text = "min:" + " " + x[i].MinValue;
                            max.Text = "max:" + " " + x[i].MaxValue;
                        }
                        if (x[i].SNO == "2.00")
                        {
                            serialno2.Text = "SNO:" + " " + x[i].SNO;
                            parameter2.Text = "Parameters:" + " " + x[i].ItemName;
                            uom2.Text = "uom:" + " " + x[i].UOM;
                            min2.Text = "min:" + " " + x[i].MinValue;
                            max2.Text = "max:" + " " + x[i].MaxValue;
                        }
                    }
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

        async void CallGrade()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetQualityGrade";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                GradePicker.DataSource = data;
                GradePicker.DisplayMemberPath = "Text";
                GradePicker.SelectionChanged += Grade_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Grade_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default)GradePicker.SelectedItem;
            GradeId = selected.Value;
        }

        async void CallActionTaken()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetQualityActionToBeTaken";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                ActionPicker.DataSource = data;
                ActionPicker.DisplayMemberPath = "Text";
                ActionPicker.SelectionChanged += Action_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Action_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default)ActionPicker.SelectedItem;
            ActionId = selected.Value;
        }

        async void CallWorkCenter()
        {
            try
            {
                string Urlx = BaseLink + "/api/DetentionAPI/GetQualityWorkCenter?IssueId=" + IssueID + "&EntityId=" + EntityId + "&ProcessId=" + ProcessId;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                WorkCenterPicker.DataSource = data;
                WorkCenterPicker.DisplayMemberPath = "Text";
                WorkCenterPicker.Margin = new Thickness(8, 3, 0, -3);
                WorkCenterPicker.SelectionChanged += WkCenter_item_select;
                WorkCenterPicker.HeightRequest = 40;
                WorkCenterPicker.TextSize = 16;
                WorkCenterPicker.ShowBorder = true;
                WorkCenterPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void WkCenter_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default)WorkCenterPicker.SelectedItem;
            WkCenterId = selected.Value;

        }

        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Name";
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += Assigned_select;
                EmployeePicker.HeightRequest = 40;
                EmployeePicker.TextSize = 16;
                EmployeePicker.ShowBorder = true;
                EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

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
            var selected = (Default2)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            ResponsiblePersonId = Id;
        }

        void Value_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Value = newText;
        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
       
    }
}