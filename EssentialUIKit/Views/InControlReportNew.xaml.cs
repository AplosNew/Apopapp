using EssentialUIKit.Models;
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
	public partial class InControlReportNew : ContentPage
	{
        public SQLiteConnection conn;
        //string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid, IncedentTitle;
        //string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId, status;
        //string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        //string Remarks, Items, Details, Types, Levels, actions, points, Days, Status, Type, InvoiceNo, Customer, ResponsiblePersonId;
        string Date, ShiftId, GroupId, Location, EntityId, BudgetCode, ManpowerBudgetId, ip, PlantId, Status;
        string BaseLink, Userid, sysadmin, EmpId, Type;
        public InControlReportNew (string Date, string ShiftId, string GroupId, string Location, string EntityId, string BudgetCode, string ManpowerBudgetId,string Status)
		{
			InitializeComponent ();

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

            var valuet = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();

            DEPicker.Text = "IM";
            Type = "IM";
            this.Date = Date; this.ShiftId = ShiftId; this.GroupId = GroupId; this.Location = Location; this.EntityId = EntityId;
            this.BudgetCode = BudgetCode; this.ManpowerBudgetId = ManpowerBudgetId; this.Status = Status;

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            BudgetLbl.Text = "Budget Code:- " + BudgetCode;
            dataGrid.IsVisible = true;
            CallIn();
            CallDEPIcker();
            //DEPicker.SelectionChanged += DEPicker_select;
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

        async void CallDEPIcker()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetHRReportList";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                DEPicker.DataSource = data;
                DEPicker.DisplayMemberPath = "Name";
                DEPicker.SelectionChanged += DEPicker_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


       /* private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)DEPicker.SelectedItem;
            ShiftId = selected.Value;
            shiftname = selected.Name;
        }*/

        private void DEPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)DEPicker.SelectedItem;
            Type = selected.Name;
            if (Type == "LateIn")
            {
                dataGrid.IsVisible = false;
                dataGrid2.IsVisible = true;
                CallLatein();
            }
            else 
            {
                dataGrid.IsVisible = true;
                dataGrid2.IsVisible = false;
                CallIn();
            }
        }

        async void CallIn()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();

                        string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=" + Type + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=&Budgetcodeid=" + ManpowerBudgetId;
                        var result = await client.GetStringAsync(Url);
                        var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                        dataGrid.ItemsSource = ResultList;
                        dataGrid.IsVisible = true;
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                        });
                    }
                }
            }
        }
        async void CallLatein()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();

                        string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=" + Type + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=&Budgetcodeid=" + ManpowerBudgetId;
                        var result = await client.GetStringAsync(Url);
                        var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                        dataGrid2.ItemsSource = ResultList;
                        dataGrid2.IsVisible = true;
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                        });
                    }
                }
            }
        }
    }
}