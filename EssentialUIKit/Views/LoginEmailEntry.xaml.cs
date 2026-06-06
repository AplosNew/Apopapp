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
    public partial class LoginEmailEntry : ContentPage
    {
        public SQLiteConnection conn;
        string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid, IncedentTitle;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId, status;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        string Remarks, Items, Details, Types, Levels, actions, points, Days, Status, Type, InvoiceNo, Customer, ResponsiblePersonId;
        string customer, employeeSysId, type,InvoiceNOS;
        public LoginEmailEntry(string Customer, string EmployeeSysId,string Type)
        {
            InitializeComponent();
            //  Preferences.Set("UserId", UserIdEntry.Text);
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

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            customer = Customer;
            employeeSysId = EmployeeSysId;
            type = Type;
            if(Customer != null && employeeSysId == null)
            {
                CallPartyWise();
            }
            if (Customer == null && employeeSysId == null)
            {
                CallPartyWise();
            }
            if(employeeSysId != null)
            {
                PartyWise.IsVisible = false;
                Invoicewise.IsVisible = true;
                back.IsVisible = false;
                CallInvoiceWise(customer, employeeSysId);
            }
            if(type == "Both")
            {
                CallPartyWise();
            }
            if (type == "Export" || type == "Local")
            {
                PartyWise.IsVisible = false;
                Invoicewise.IsVisible = true;
                back.IsVisible = false;
                CallInvoiceWise(customer, employeeSysId);
            }
            PartyWise.SelectionChanged += DataGrid_selectedChange;
            InvoiceWises.SelectionChanged += InvoiceGrid_selectedChange;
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

        async void CallPartyWise()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetPaymentStatus?PartyId=" + customer;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<PaymentStatus>>(result);
                PartyWise.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                PaymentStatus row = (PaymentStatus)PartyWise.SelectedItem;
                if (row != null)
                {
                    PartyWise.IsVisible = false;
                    Invoicewise.IsVisible = true;
                    CallInvoiceWise(row.PartyId , null);
                    //await Navigation.PushAsync(new InvoiceRemarksEntry(row.InvoiceNo, "Entry", null, null, null, null));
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
        async void CallInvoiceWise(string PartyId , string ResponPer)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetPaymentstatusInvoiceWise?PartyId=" + PartyId + "&RespId=" + employeeSysId + "&CustomerType=" + type;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<INvoiceWiseAccount>>(result);
                InvoiceWises.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void InvoiceGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                INvoiceWiseAccount row = (INvoiceWiseAccount)InvoiceWises.SelectedItem;
                if (row != null)
                {
                    InvoiceNOS = row.INVS;
                    //await Navigation.PushAsync(new InvoiceRemarksEntry(row.InvoiceNo, "Entry", null, null, null, null));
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
        private void back_Clicked(object sender, EventArgs e)
        {
            Invoicewise.IsVisible = false;
            PartyWise.IsVisible = true;
        }
        private async void Add_Remarks(object sender, EventArgs e)
        {
            if (InvoiceNOS != null)
            {
                await Navigation.PushAsync(new InvoiceRemarksEntry(InvoiceNOS, "Entry", null, null, null, null));
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Select Row!!", "OK");
                });
            }
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new InvoiceRemarks());

            });
            return true;
        }
    }
}