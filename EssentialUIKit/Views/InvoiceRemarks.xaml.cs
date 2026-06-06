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
    public partial class InvoiceRemarks : ContentPage
    {
        public SQLiteConnection conn;
        string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid, IncedentTitle;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId, status;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        string Remarks, Items, Details, Types, Levels, actions, points, Days, Status ,Type, InvoiceNo, Customer , ResponsiblePersonId;
        List<Incedent> DataToSave = new List<Incedent>();
        public InvoiceRemarks()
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

            var valuet = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();
            calluserinfo(UserIds);

            DEPicker.Text = "Both";
            Type = "Both";
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            CallAssignedTo();
            CallCustomer(EmployeeSysId, Type);
            CallInvoiceNo(EmployeeSysId, Type, Customer);
            
            DEPicker.SelectionChanged += DEPicker_select;
            Chekinglist.SelectionChanged += DataGrid_selectedChange;
            Updatelist.SelectionChanged += UpdateGrid_selectedChange;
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
                    GIResponsiblePersonPicker.Text = z;
                    CallUpdatlist(ResponsiblePersonId);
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
                string url = BaseLink + "/api/DetentionAPI/GetInvoiceResponsibleperson";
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
            EmployeeSysId = Id;
            CallCustomer(EmployeeSysId, Type);
            CallInvoiceNo(EmployeeSysId, Type, Customer);
        }

        async void CallCustomer(string Respr, string Type)
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetInvoiceCustomen?Respr=" + Respr + "&Type=" + Type;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                CustomerPicker.DataSource = data;
                CustomerPicker.DisplayMemberPath = "Name";
                CustomerPicker.Margin = new Thickness(8, 3, 0, -3);
                CustomerPicker.SelectionChanged += Customer_select;
                CustomerPicker.HeightRequest = 40;
                CustomerPicker.TextSize = 16;
                CustomerPicker.ShowBorder = true;
                CustomerPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Customer_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)CustomerPicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            Customer = Id;
            CallInvoiceNo(EmployeeSysId, Type, Customer);
        }


        async void CallInvoiceNo(string Respr, string Type, string Customer)
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetInvoiceNumber?Respr=" + Respr + "&Type=" + Type + "&Customer=" + Customer;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                invoicenumber.DataSource = data;
                invoicenumber.DisplayMemberPath = "Name";
                invoicenumber.Margin = new Thickness(8, 3, 0, -3);
                invoicenumber.SelectionChanged += InvoiceNo_select;
                invoicenumber.HeightRequest = 40;
                invoicenumber.TextSize = 16;
                invoicenumber.ShowBorder = true;
                invoicenumber.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void InvoiceNo_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)invoicenumber.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            InvoiceNo = Id;
        }


        private void DEPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = DEPicker.SelectedItem;
            Type = selected.ToString();
            CallCustomer(EmployeeSysId, Type);
            CallInvoiceNo(EmployeeSysId, Type, Customer);
        }

        async void CallInvoiceData(string Resper , string type, string customer , string invoiceno)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetInvoiceData?ResPer=" + Resper +"&Type=" + type + "&Customer="+ customer + "&InvoiceNo=" + invoiceno;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<InvoiceDataGetset>>(result);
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

        async void CallUpdatlist(string ResponsiblePersonId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetInvoiceRemarksData?ActionById=" + ResponsiblePersonId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<InvoiceDataEntry>>(result);
                Updatelist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private async void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                InvoiceDataGetset row = (InvoiceDataGetset)Chekinglist.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new InvoiceRemarksEntry(row.InvoiceNo , "Entry" , null , null , null , null));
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

        private async void UpdateGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                InvoiceDataEntry row = (InvoiceDataEntry)Updatelist.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new InvoiceRemarksEntry(row.SalesId, "Update" , row.Id , row.Status , row.Remarks , row.ActionToBeTakenId));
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

        private void Approving_Clicked(object sender, EventArgs e)
        {
            update.TextColor = Color.LightGreen;
            entry.TextColor = Color.White;
            Chekinglist.IsVisible = false;
            Updatescreen.IsVisible = true;
            Updatelist.IsVisible = true;
            Updatelist.IsVisible = true;
            Entryscreen.IsVisible = false;
            Inputfield.IsVisible = false;
        }

        private void Checking_Clicked(object sender, EventArgs e)
        {
            entry.TextColor = Color.LightGreen;
            update.TextColor = Color.White;
            Updatelist.IsVisible = false;
            Updatescreen.IsVisible = false;
            Entryscreen.IsVisible = true;
            Inputfield.IsVisible = true;
        }

        

        private void Go_clicked(object sender, EventArgs e)
        {
            Inputfield.IsVisible = false;
            Chekinglist.IsVisible = true;
            CallInvoiceData(EmployeeSysId, Type, Customer, InvoiceNo);
        }
        private async void Payment_clicked(object sender, EventArgs e)
        {
            if (Customer == null && InvoiceNo == null && EmployeeSysId == null)
            {
                await Navigation.PushAsync(new LoginEmailEntry(Customer, EmployeeSysId, Type));
            }
            else if (Customer != null && InvoiceNo == null && EmployeeSysId == null)
            {
                await Navigation.PushAsync(new LoginEmailEntry(Customer, EmployeeSysId, Type));
            }
            else if (Customer == null && InvoiceNo == null && EmployeeSysId != null)
            {
                await Navigation.PushAsync(new LoginEmailEntry(Customer, EmployeeSysId, Type));
            }
            else if (Customer == null && InvoiceNo == null && EmployeeSysId != null)
            {
                await Navigation.PushAsync(new LoginEmailEntry(Customer, EmployeeSysId, Type));
            }
            else if (Customer != null)
            {
                await Navigation.PushAsync(new LoginEmailEntry(Customer, EmployeeSysId, Type));
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Select Customer to view Payment Status!!", "OK");
                });
            }
        }
        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new Transection());
            });
            return true;
        }
    }
}