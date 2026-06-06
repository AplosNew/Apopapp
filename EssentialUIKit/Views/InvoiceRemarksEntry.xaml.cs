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
    public partial class InvoiceRemarksEntry : ContentPage
    {
        public SQLiteConnection conn;
        string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid, IncedentTitle;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        string Remarks, Items, Details, Types, Levels, actions, points, Days, Status , InvoiceNum , EntUd , IRId , statusIr , remarksIr , actionTOBe , CloseRemarks;
        List<InvoiceDataEntry> DataToSave = new List<InvoiceDataEntry>();
        public InvoiceRemarksEntry(string InvoiceNo , string EntUD , string IRID , string StatusIr , string RemarksIr , string ActionTOBe)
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
            InvoiceNum = InvoiceNo;
            PlantLbl.Text = "Plant:- " + Pname;
            EntUd = EntUD;
            IRId = IRID;
            Date = DateTime.Now.ToString("yyyy-MMM-dd");
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            CallAssignedTo();
            CallInvoiceData(InvoiceNo);
            statusPicker.SelectionChanged += statusPicker_select;
            remarks.TextChanged += Remarks_Change;
            closingremarks.TextChanged += ClosRemarks_Change;
            if(EntUd == "Update")
            {
                Entryfiels.IsVisible = true;
                Griffiled.IsVisible = false;
                add.IsVisible = false;
                submit.Text = "UPDATE";
                cloingrem.IsVisible = true;
                close.IsVisible = true;
                statusPicker.Text = StatusIr;
                Status = StatusIr;
                remarks.Text = RemarksIr;
                Remarks = RemarksIr;
                EmployeePicker.Text = ActionTOBe;
                EmployeeSysId = ActionTOBe;
                statusIr = StatusIr;
                remarksIr = RemarksIr;
                actionTOBe = ActionTOBe;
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

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MMM-dd");
            Date = e.NewDate.ToString("yyyy-MMM-dd");
        }

        async void CallInvoiceData(string invoiceno)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetInvoiceRemarksDataInvoice?InvoiceNo=" + invoiceno;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<InvoiceRemarksDataInvoice>>(result);
                Invoiceremarks.ItemsSource = ResultList;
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
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumnWithoutAssociate";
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
            EmployeeSysId = Id;
        }
        private void statusPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = statusPicker.SelectedItem;
            Status = selected.ToString();
        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        void ClosRemarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            CloseRemarks = newText;
        }

        void LoadData()
        {

            if (Remarks != null && EmployeeSysId != null && Status != null && InvoiceNum != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new InvoiceDataEntry();
                    scan.SalesId = InvoiceNum;
                    scan.ActionToBeTakenId = EmployeeSysId;
                    scan.Status = Status;
                    scan.CloseStatus = "false";
                    scan.Date = Date;

                    scan.Remarks = Remarks;
                    scan.AddedBy = UserId;
                    DataToSave.Add(scan);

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

        void LoadDataClose()
        {
            if (Remarks == remarksIr && EmployeeSysId == actionTOBe && Status == statusIr)
            {
                if (InvoiceNum != null && IRId != null)
                {

                    try
                    {
                        var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                        string ip = IpAddress.ToString();
                        var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                        string UserId = valuex.SingleOrDefault();
                        var scan = new InvoiceDataEntry();

                        scan.CloseStatus = "true";
                        scan.CloseRemarks = CloseRemarks;

                        scan.UpdatedBy = UserId;
                        DataToSave.Add(scan);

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
                    DisplayAlert("Alert", "You can't change anything when you want to close!", "OK");
                });
            }
        }
        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Remarks != null && EmployeeSysId != null && Status != null && InvoiceNum != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostInvoiceRemarks";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        string year = DateTime.Now.ToString("yyyy");
                        if (Md.ToString().Contains(year))
                        {
                            submit.IsEnabled = false;
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Submit Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new InvoiceRemarks());
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            submit.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        submit.IsEnabled = true;
                    });
                }
            }
        }
        private async void Close_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (InvoiceNum != null && IRId != null)
                    {
                        LoadDataClose();
                        string urlx = BaseLink + "/api/DetentionAPI/PostInvoiceRemarksClos?IRId=" + IRId;
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        string year = DateTime.Now.ToString("yyyy");
                        if (Md.ToString().Contains(year))
                        {
                            submit.IsEnabled = false;
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Close Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new InvoiceRemarks());
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            submit.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        submit.IsEnabled = true;
                    });
                }
            }
        }
        private void Add_clicked(object sender, EventArgs e)
        {
            Entryfiels.IsVisible = true;
            Griffiled.IsVisible = false;
            add.IsVisible = false;
        }

    }
}