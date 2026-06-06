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
using Syncfusion.SfDataGrid.XForms;
using System.Text.RegularExpressions;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OrderControlReport : ContentPage
    {
        public SQLiteConnection conn;
        string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid, IncedentTitle;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId = "null", status;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        string Remarks, Items, Details, Types, Levels, actions, points, Days = "null", Status, Type, InvoiceNo, Customer, ResponsiblePersonId;
        string OrderStatus = "null", ActiontakenId, OrderControlId, DateSelect = "8", ActionTaken, MarketingRemarks, ShippingCommt = "null", ShippedRemarks, SalesOrderId;
        int View = 1;
        List<OrderControlRemarksGet> DataToSave = new List<OrderControlRemarksGet>();
        List<ShippingRemarksGet> DataToSavePlane = new List<ShippingRemarksGet>();
        List<ShippingRemarksGet> DataToSaveShipping = new List<ShippingRemarksGet>();
        public OrderControlReport()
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

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            CallAssignedTo();
            //CallOrderStatus();
            CallActionToBeTaken();
            remarks.TextChanged += Remarks_Change;
            remarksmarketing.TextChanged += RemarksMarketing_Change;
            remarksshipped.TextChanged += RemarksShipped_Change;
            actiontobetaken.TextChanged += ActionToBeTaken_Change;
            lessthendays.TextChanged += LesstenDays_Change;
            DEPicker.Text = "Both";
            Type = "Both";
            lessthendays.Text = "8";
            DatePicker.Text = "CommitmentDate";
            Days = "CommitmentDate";
            DEPicker.SelectionChanged += DEPicker_select;
            SCPicker.SelectionChanged += SCPicker_select;
            DatePicker.SelectionChanged += DatePicker_select;

            this.Orderlist.QueryCellStyle += DataGrid_QueryCellStyle;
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

        private void Entry_Clicked(object sender, EventArgs e)
        {
            Entryscreen.IsVisible = true;
            SOAPPROVESCREEN.IsVisible = false;
            socheck.TextColor = Color.White;
            entry.TextColor = Color.LightGreen;
        }

        private void Socheck_Clicked(object sender, EventArgs e)
        {
            Entryscreen.IsVisible = false;
            SOAPPROVESCREEN.IsVisible = true;
            socheck.TextColor = Color.LightGreen;
            entry.TextColor = Color.White;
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
                    EmployeeSysId = w;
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
                string url = BaseLink + "/api/DetentionAPI/GetMoResPer";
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

        }

        /*async void CallOrderStatus()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetOrderStatus";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                OrderStatusPicker.DataSource = data;
                OrderStatusPicker.DisplayMemberPath = "Name";
                OrderStatusPicker.SelectionChanged += Entity_item_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Entity_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)OrderStatusPicker.SelectedItem;
            OrderStatus = selected.Value;
            
        }*/
        private void DEPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = DEPicker.SelectedItem;
            Type = selected.ToString();

        }

        private void DatePicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = DEPicker.SelectedItem;
            Days = selected.ToString();

        }

        private void Next_clicked(object sender, EventArgs e)
        {
            View = 2;
            GridScreen.IsVisible = true;
            Buttons.IsVisible = false;
            Inputfield.IsVisible = false;
            if (ResponsiblePicker.Text == "" || ResponsiblePicker.Text == null)
            {
                EmployeeSysId = "null";
            }
            CallOrderStatuslist("ToShip");
        }

        async void CallOrderStatuslist(string TSP)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetOrderControlReportDetail?ResPer=" + EmployeeSysId + "&Type=" + Type + "&Status=" + OrderStatus + "&Date=" + DateSelect + "&Days=" + Days + "&ToSP=" + TSP;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<OederControllGetSet>>(result);
                    Orderlist.ItemsSource = ResultList;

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
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                });
            }
        }

        async void CallPlanedatelist(string TSP)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetOrderControlReportDetail?ResPer=" + EmployeeSysId + "&Type=" + Type + "&Status=" + OrderStatus + "&Date=" + DateSelect + "&Days=" + Days + "&ToSP=" + TSP;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<OederControllGetSet>>(result);
                    PlanedateList.ItemsSource = ResultList;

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
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                });
            }
        }

        private void ToShip_Clicked(object sender, EventArgs e)
        {
            toship.TextColor = Color.LightGreen;
            pendingdispatch.TextColor = Color.White;
            pending.TextColor = Color.White;
            toplane.TextColor = Color.White;
            toschedul.TextColor = Color.White;
            Orderlist.IsVisible = true;
            PlanedateList.IsVisible = false;
            CallOrderStatuslist("ToShip");
        }

        private void Pending_Clicked(object sender, EventArgs e)
        {
            toship.TextColor = Color.White;
            pendingdispatch.TextColor = Color.White;
            pending.TextColor = Color.LightGreen;
            toplane.TextColor = Color.White;
            toschedul.TextColor = Color.White;
            Orderlist.IsVisible = true;
            PlanedateList.IsVisible = false;
            CallOrderStatuslist("Pending");
        }
        private void ToPlane_Clicked(object sender, EventArgs e)
        {
            toship.TextColor = Color.White;
            pending.TextColor = Color.White;
            pendingdispatch.TextColor = Color.White;
            toplane.TextColor = Color.LightGreen;
            toschedul.TextColor = Color.White;
            Orderlist.IsVisible = true;
            PlanedateList.IsVisible = false;
            CallOrderStatuslist("ToPlane");
        }

        private void ToSchedul_Clicked(object sender, EventArgs e)
        {

            toship.TextColor = Color.White;
            pending.TextColor = Color.White;
            toplane.TextColor = Color.White;
            pendingdispatch.TextColor = Color.White;
            toschedul.TextColor = Color.LightGreen;
            Orderlist.IsVisible = true;
            PlanedateList.IsVisible = false;
            CallOrderStatuslist("ToSchedul");
        }
        private void PendingDispatch_Clicked(object sender, EventArgs e)
        {

            toship.TextColor = Color.White;
            pending.TextColor = Color.White;
            toplane.TextColor = Color.White;
            toschedul.TextColor = Color.White;
            pendingdispatch.TextColor = Color.LightGreen;
            Orderlist.IsVisible = false;
            PlanedateList.IsVisible = true;
            CallPlanedatelist("PendingDispatch");

        }
        async void CallActionToBeTaken()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumnWithoutAssociate";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Name";
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += ActionToBeTaken_select;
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

        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {

            // var PCode = e.AddedItems[0];
            try
            {

                OederControllGetSet row = (OederControllGetSet)Orderlist.SelectedItem;
                if (row != null)
                {
                    if (row.OCId != null)
                    {
                        View = 3;
                        RemarksScreen.IsVisible = true;
                        GridScreen.IsVisible = false;
                        Inputfield.IsVisible = false;
                        OrderControlId = row.OCId;
                        SalesOrderId = row.SalesOrderId;
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "There is no OrderControl for this Saleorder!!", "OK");
                        });
                    }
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

        private void PlaneDataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {

            // var PCode = e.AddedItems[0];
            try
            {

                OederControllGetSet row = (OederControllGetSet)PlanedateList.SelectedItem;
                if (row != null)
                {
                    if (row.SalesOrderId != null)
                    {
                        View = 3;
                        RemarksScreen.IsVisible = true;
                        GridScreen.IsVisible = false;
                        Inputfield.IsVisible = false;
                        OrderControlId = row.OCId;
                        SalesOrderId = row.SalesOrderId;
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "There is no OrderControl for this Saleorder!!", "OK");
                        });
                    }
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

        private void ActionToBeTaken_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            ActiontakenId = Id;
        }

        void ActionToBeTaken_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken = newText;
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        void LesstenDays_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            DateSelect = newText;
        }

        void LoadData()
        {
            var scan = new OrderControlRemarksGet();
            scan.OrderControlId = OrderControlId;
            scan.Remarks = Remarks;
            scan.ActionToBeTakenId = ActiontakenId;
            scan.ActionToBeTaken = ActionTaken;

            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            DataToSave.Add(scan);
        }

        private async void Submit_clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                submit.IsEnabled = false;
                if (OrderControlId != null && Remarks != null)
                {
                    LoadData();
                    string urlx = BaseLink + "/api/DetentionAPI/PostQualityControlRemarks";
                    var clientx = new HttpClient();
                    clientx.BaseAddress = new Uri(urlx);
                    clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                    StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                    HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                    var resultx = await responsex.Content.ReadAsStringAsync();
                    var Md = JsonConvert.DeserializeObject(resultx);
                    if (Md.ToString().Contains("M"))
                    {
                        DataToSave.Clear();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Save", "Data Save Successfully", "OK");
                        });
                        Remarks = null;
                        ActiontakenId = null;
                        ActionTaken = null;
                        actiontobetaken.Text = null;
                        EmployeePicker.Text = null;
                        remarks.Text = null;
                        submit.IsEnabled = true;
                    }
                }

                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                    submit.IsEnabled = true;
                }

            }

            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                submit.IsEnabled = false;
            }
        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MMM-dd");
            Date = e.NewDate.ToString("yyyy-MMM-dd");
        }

        void RemarksMarketing_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            MarketingRemarks = newText;
        }

        void LoadDataPlane()
        {
            var scan = new ShippingRemarksGet();
            scan.SalesOrderId = SalesOrderId;
            scan.PlaneDeliveryDate = Date;
            scan.PlaneRemarks = MarketingRemarks;
            scan.ShippingComment = ShippingCommt;

            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            DataToSavePlane.Add(scan);
        }

        private async void PlaneDate_clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                PlaneDatesubmit.IsEnabled = false;
                if (Date != null)
                {
                    LoadDataPlane();
                    string urlx = BaseLink + "/api/DetentionAPI/PostShippingdate";
                    var clientx = new HttpClient();
                    clientx.BaseAddress = new Uri(urlx);
                    clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                    StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavePlane), Encoding.UTF8, "application/json");
                    HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                    var resultx = await responsex.Content.ReadAsStringAsync();
                    var Md = JsonConvert.DeserializeObject(resultx);
                    if (Regex.IsMatch(Md.ToString(), @"^[0-9]+$"))
                    {
                        DataToSave.Clear();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Save", "Data Save Successfully", "OK");
                        });
                        Date = null;
                        MarketingRemarks = null;
                        ShipmentPlaneDate.Date = DateTime.Now;
                        remarksmarketing.Text = null;
                        PlaneDatesubmit.IsEnabled = true;
                    }
                }

                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                    PlaneDatesubmit.IsEnabled = true;
                }

            }

            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                PlaneDatesubmit.IsEnabled = false;
            }
        }

        private void SCPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = SCPicker.SelectedItem;
            ShippingCommt = selected.ToString();

        }

        void RemarksShipped_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ShippedRemarks = newText;
        }

        void LoadDataShipped()
        {
            var scan = new ShippingRemarksGet();
            scan.SalesOrderId = SalesOrderId;
            scan.ShippingComment = ShippingCommt;
            scan.ShippingRemarks = ShippedRemarks;
            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            DataToSaveShipping.Add(scan);
        }

        private async void shippingcomment_clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                shippingcommentsubmit.IsEnabled = false;
                if (ShippingCommt != null)
                {
                    LoadDataShipped();
                    string urlx = BaseLink + "/api/DetentionAPI/PostShippingdate";
                    var clientx = new HttpClient();
                    clientx.BaseAddress = new Uri(urlx);
                    clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                    StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSaveShipping), Encoding.UTF8, "application/json");
                    HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                    var resultx = await responsex.Content.ReadAsStringAsync();
                    var Md = JsonConvert.DeserializeObject(resultx);
                    if (Regex.IsMatch(Md.ToString(), @"^[0-9]+$"))
                    {
                        DataToSave.Clear();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Save", "Data Save Successfully", "OK");
                        });
                        ShippingCommt = null;
                        ShippedRemarks = null;
                        remarksshipped.Text = null;
                        SCPicker.Text = null;
                        shippingcommentsubmit.IsEnabled = true;
                    }
                }

                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                    shippingcommentsubmit.IsEnabled = true;
                }

            }

            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                shippingcommentsubmit.IsEnabled = false;
            }
        }

        private void DataGrid_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
        {
            if (e.CellValue.ToString() == "Over due")
            {
                e.Style.BackgroundColor = Color.OrangeRed;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "Today")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "Future")
            {
                e.Style.BackgroundColor = Color.White;
                e.Style.ForegroundColor = Color.Black;
            }

            e.Handled = true;
        }

        protected override bool OnBackButtonPressed()
        {
            if (View == 1)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushAsync(new Transection());
                });
            }
            if (View == 2)
            {
                Inputfield.IsVisible = true;
                Buttons.IsVisible = true;
                RemarksScreen.IsVisible = false;
                GridScreen.IsVisible = false;
                View = 1;

            }
            if (View == 3)
            {
                Inputfield.IsVisible = false;
                RemarksScreen.IsVisible = false;
                GridScreen.IsVisible = true;
                View = 2;
            }
            return true;

        }

    }
}