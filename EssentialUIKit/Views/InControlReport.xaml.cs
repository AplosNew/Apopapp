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
using static EssentialUIKit.Models.EmpOTInfo;
using System.Net;
using Rg.Plugins.Popup.Services;
using EssentialUIKit.ViewModels;
using Syncfusion.SfDataGrid.XForms;
using Syncfusion.GridCommon.ScrollAxis;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using ZXing.Mobile;


namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class InControlReport : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, ResponsiblePersonID;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, EntityName, Date, GroupId, Location, Status;
        int totalin = 0, totaldeplo = 0;
        List<ProcessService> DataToSave = new List<ProcessService>();
        List<ProcessServiceTest> DataToSaveTest = new List<ProcessServiceTest>();
        List<AttendanceReportsecond> Attdns = new List<AttendanceReportsecond>();
        List<AttendanceReport> Budgetwise = new List<AttendanceReport>();
        List<Filter> filter1 = new List<Filter>();
        List<Filter2> filter2 = new List<Filter2>();
        StringCollection StrDifferencecolor = new StringCollection();
        StringCollection Strloteinststus = new StringCollection();
        StringCollection StrBudget = new StringCollection();
        public InControlReport(string date, string shiftid, string groupid, string locations, string entityid, string status)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            // Date = DateTime.Now.ToString("yyyy-MM-dd");
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            Date = date;

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            ShiftId = shiftid;
            GroupId = groupid;
            Location = locations;
            EntityId = entityid;
            Status = status;
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallBudgetcode();
            dataGrid3.SelectionChanged += DataGrid_selectedChange;
            //this.dataGrid.QueryCellStyle += DataGrid_QueryCellStyle;
            // this.dataGrid3.QueryCellStyle += DataGrid3_QueryCellStyle;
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

        async void CallBudgetcode()
        {

            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
             {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();

                        string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=Bugcode" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=&Budgetcodeid=";
                        var result = await client.GetStringAsync(Url);
                        var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                        dataGrid3.ItemsSource = ResultList;
                        dataGrid3.IsVisible = true;

                        
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                        });
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                }
            }
             else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                });
            }
        }

        private async void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                AttendanceReport row = (AttendanceReport)dataGrid3.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new InControlReportNew(Date, ShiftId, GroupId, Location, EntityId, row.BudgetCode, row.ManpowerBudgetId, Status));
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

        #region comment


        /* private async void Instatus(object sender, EventArgs e)
         {
             dataGrid2.IsVisible = false;
             dataGrid3.IsVisible = false;
             instatus.TextColor = Color.LightGreen;
             budget.TextColor = Color.White;
             latein.TextColor = Color.White;
             weeklyoff.TextColor = Color.White;
             inmissing.TextColor = Color.White;
             var current = Connectivity.NetworkAccess;

             if (current == NetworkAccess.Internet)
             {
                 if (Date != null && GroupId != null)
                 {
                     try
                     {
                         HttpClient client = new HttpClient();
                         if (Status == "TBS")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else if (Status == "LONG ABSENTEEISM")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;
                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                            *//* if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You have to choose required fields", "OK");
                     });
                 }
             }
             else
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                 });
             }
         }

         private async void Inmissing(object sender, EventArgs e)
         {
             dataGrid2.IsVisible = false;
             dataGrid3.IsVisible = false;
             inmissing.TextColor = Color.LightGreen;
             budget.TextColor = Color.White;
             latein.TextColor = Color.White;
             instatus.TextColor = Color.White;
             weeklyoff.TextColor = Color.White;
             var current = Connectivity.NetworkAccess;

             if (current == NetworkAccess.Internet)
             {
                 if (Date != null && GroupId != null)
                 {
                     try
                     {
                         HttpClient client = new HttpClient();

                         if (Status == "TBS")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else if (Status == "LONG ABSENTEEISM")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                            *//* if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                            *//* if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You have to choose required fields", "OK");
                     });
                 }
             }
             else
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                 });
             }
         }

         private async void Weekoff(object sender, EventArgs e)
         {
             dataGrid2.IsVisible = false;
             dataGrid3.IsVisible = false;
             weeklyoff.TextColor = Color.LightGreen;
             budget.TextColor = Color.White;
             latein.TextColor = Color.White;
             inmissing.TextColor = Color.White;
             instatus.TextColor = Color.White;
             var current = Connectivity.NetworkAccess;

             if (current == NetworkAccess.Internet)
             {
                 if (Date != null && GroupId != null)
                 {
                     try
                     {
                         HttpClient client = new HttpClient();
                         if (Status == "TBS")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else if (Status == "LONG ABSENTEEISM")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                            *//* if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
                         }
                         else
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid.ItemsSource = ResultList;
                             dataGrid.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (StrDifferencecolor.Contains(x[i].DifferenceColor))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].DifferenceColor);
                                         var fd1 = new Filter();
                                         fd1.DifferenceColor = x[i].DifferenceColor;
                                         filter1.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter1;
                             FilterPicker.SelectionChanged += Filter_item_select;*//*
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You have to choose required fields", "OK");
                     });
                 }
             }
             else
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                 });
             }
         }

         *//*private void Filter_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
         {
             var selected = (Filter)FilterPicker.SelectedItem;
             dataGrid.ItemsSource = FilterItem2(selected.DifferenceColor);
         }*//*
         IEnumerable<AttendanceReportsecond> FilterItem2(string filter = null)
         {

             if (string.IsNullOrEmpty(filter))
                 return Attdns;
             return Attdns.Where(p => p.DifferenceColor.StartsWith(filter));
         }

         private async void Late_in(object sender, EventArgs e)
         {
             dataGrid.IsVisible = false;
             dataGrid3.IsVisible = false;
             latein.TextColor = Color.LightGreen;
             budget.TextColor = Color.White;
             weeklyoff.TextColor = Color.White;
             inmissing.TextColor = Color.White;
             instatus.TextColor = Color.White;
             var current = Connectivity.NetworkAccess;

             if (current == NetworkAccess.Internet)
             {
                 if (Date != null && GroupId != null)
                 {
                     try
                     {
                         HttpClient client = new HttpClient();
                         if (Status == "TBS")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=LateIn" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid2.ItemsSource = ResultList;
                             dataGrid2.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (Strloteinststus.Contains(x[i].LateInStatus))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].LateInStatus);
                                         var fd1 = new Filter2();
                                         fd1.LateInStatus = x[i].LateInStatus;
                                         filter2.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter2;
                             FilterPicker.SelectionChanged += Filter1_item_select;*//*
                         }
                         else if (Status == "LONG ABSENTEEISM")
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=LateIn" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid2.ItemsSource = ResultList;
                             dataGrid2.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (Strloteinststus.Contains(x[i].LateInStatus))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].LateInStatus);
                                         var fd1 = new Filter2();
                                         fd1.LateInStatus = x[i].LateInStatus;
                                         filter2.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter2;
                             FilterPicker.SelectionChanged += Filter1_item_select;*//*
                         }
                         else
                         {
                             string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=LateIn" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                             var result = await client.GetStringAsync(Url);
                             var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                             dataGrid2.ItemsSource = ResultList;
                             dataGrid2.IsVisible = true;

                             *//*if (ResultList != null)
                             {
                                 var x = ResultList.ToArray();
                                 for (int i = 0; i < x.Count(); i++)
                                 {
                                     var list = new AttendanceReportsecond();
                                     list.SrNo = x[i].SrNo;
                                     list.LeaveCode = x[i].LeaveCode;
                                     list.SystemID = x[i].SystemID;
                                     list.EMPCode = x[i].EMPCode;
                                     list.EmployeeName = x[i].EmployeeName;
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Category = x[i].Category;
                                     list.Activity = x[i].Activity;
                                     list.InStatus = x[i].InStatus;
                                     list.InTime = x[i].InTime;
                                     list.InVerificationTime = x[i].InVerificationTime;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Shift = x[i].Shift;
                                     list.ShiftId = x[i].ShiftId;
                                     list.MobileNo = x[i].MobileNo;
                                     list.WeeklyStatus = x[i].WeeklyStatus;
                                     list.Residence = x[i].Residence;
                                     list.Transport = x[i].Transport;
                                     list.ManpowerBudgetId = x[i].ManpowerBudgetId;
                                     list.UserGroup = x[i].UserGroup;
                                     list.GroupId = x[i].GroupId;
                                     list.Location = x[i].Location;
                                     list.CurrentStatus = x[i].CurrentStatus;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.RawDayStatus = x[i].RawDayStatus;
                                     list.EntityId = x[i].EntityId;
                                     list.EntityName = x[i].EntityName;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     list.LateInTime = x[i].LateInTime;
                                     list.LateInStatus = x[i].LateInStatus;
                                     Attdns.Add(list);
                                     if (Strloteinststus.Contains(x[i].LateInStatus))
                                     {

                                     }
                                     else
                                     {
                                         StrDifferencecolor.Add(x[i].LateInStatus);
                                         var fd1 = new Filter2();
                                         fd1.LateInStatus = x[i].LateInStatus;
                                         filter2.Add(fd1);
                                     }

                                 }
                             }
                             FilterPicker.DataSource = filter2;
                             FilterPicker.SelectionChanged += Filter1_item_select;*//*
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You have to choose required fields", "OK");
                     });
                 }
             }
             else
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                 });
             }
         }

         private async void Budget_Code(object sender, EventArgs e)
         {
             dataGrid.IsVisible = false;
             dataGrid2.IsVisible = false;
             budget.TextColor = Color.LightGreen;
             latein.TextColor = Color.White;
             weeklyoff.TextColor = Color.White;
             inmissing.TextColor = Color.White;
             instatus.TextColor = Color.White;
             var current = Connectivity.NetworkAccess;

             if (current == NetworkAccess.Internet)
             {
                 if (Date != null && GroupId != null)
                 {
                     try
                     {
                         HttpClient client = new HttpClient();

                         string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=Bugcode" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                         var result = await client.GetStringAsync(Url);
                         var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                         dataGrid3.ItemsSource = ResultList;
                         dataGrid3.IsVisible = true;

                         if (ResultList != null)
                         {

                            // dataGrid3.IsVisible = true;
                            // dataGrid3.ItemsSource = ResultList;

                             *//*var x = ResultList.ToArray();
                             for (int i = 0; i < x.Count(); i++)
                             {
                                 if (StrBudget.Contains(x[i].BudgetCode))
                                 {

                                 }
                                 else
                                 {
                                     StrBudget.Add(x[i].BudgetCode);
                                     var list = new AttendanceReport();
                                     list.Section = x[i].Section;
                                     list.SubSection = x[i].SubSection;
                                     list.Designation = x[i].Designation;
                                     list.Activity = x[i].Activity;
                                     list.BudgetCode = x[i].BudgetCode;
                                     list.Deployment = x[i].Deployment;
                                     list.ToDayIN = x[i].ToDayIN;
                                     list.Diffenence = x[i].Diffenence;
                                     list.DifferenceColor = x[i].DifferenceColor;
                                     totalin = totalin + Convert.ToInt32(x[i].ToDayIN);
                                     totaldeplo = totaldeplo + Convert.ToInt32(x[i].Deployment);
                                     Budgetwise.Add(list);
                                     dataGrid3.IsVisible = true;
                                     dataGrid3.ItemsSource = Budgetwise;
                                 }

                             }

                             TotalDetail.IsVisible = true;
                             TotalDetail.Text = "Total In :- " + totalin.ToString() + "\n" + "Total Deploment :- " + totaldeplo.ToString();*//*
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You have to choose required fields", "OK");
                     });
                 }
             }
             else
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                 });
             }
         }*/

        /*private void Filter1_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Filter2)FilterPicker.SelectedItem;
            dataGrid2.ItemsSource = FilterItem3(selected.LateInStatus);
        }*/
        /*IEnumerable<AttendanceReportsecond> FilterItem3(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return Attdns;
            return Attdns.Where(p => p.LateInStatus.StartsWith(filter));
        }*/
        #region comment

        /* private void DataGrid_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
         {
             if (FilterPicker.SelectedItem == null)
             {
                 if (e.CellValue.ToString() == "Ok")
                 {
                     e.Style.BackgroundColor = Color.LightGreen;
                     e.Style.ForegroundColor = Color.Black;
                 }
                 if (e.CellValue.ToString() == "Short")
                 {
                     e.Style.BackgroundColor = Color.OrangeRed;
                     e.Style.ForegroundColor = Color.Black;
                 }
                 if (e.CellValue.ToString() == "Access")
                 {
                     e.Style.BackgroundColor = Color.Yellow;
                     e.Style.ForegroundColor = Color.Black;
                 }
                 e.Handled = true;
             }
             else
             {

             }
         }*/

        /*private void DataGrid3_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
        {
            if (e.CellValue.ToString() == "Ok")
            {
                e.Style.BackgroundColor = Color.LightGreen;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "Short")
            {
                e.Style.BackgroundColor = Color.OrangeRed;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "Access")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            e.Handled = true;

        }*/

        #endregion comment

        #endregion comment
    }
}