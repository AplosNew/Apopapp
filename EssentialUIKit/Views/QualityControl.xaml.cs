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
    public partial class QualityControl : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, ResponsiblePersonID, status , path = "/api/ItemScan/";
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, EmployeeId, Remarks, WkCenterId;
        string POID, PeriodId, IssueID,LotNo,PlantType;
        List<QualityHeader> DataToSave = new List<QualityHeader>();
        public QualityControl(string Entity, string EntityId, string Process, string ProcessId, string Issue, string IssueId,string QualityIssueDate,string Planttype)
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
            calluserinfo(UserId);

            PlantLbl.Text = "Plant:- " + Pname;
            produrl = "/api/ProductionSummary/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            EntityPicker.Text = Entity;
            ProcessPicker.Text = Process;
            IssuePicker.Text = Issue;
            this.EntityId = EntityId;
            this.ProcessId = ProcessId;
            this.PlantType = Planttype;
            IssueID = IssueId;
            DateEntry.Date = DateTime.Parse(QualityIssueDate);
            Date = QualityIssueDate;
            CallUserInfo();
            CallAssignedTo();
            Callshift(ProcessId);
            CallGeneralPO(IssueId);
            CallPeriod(IssueId);
            CallWorkCenter();
            remarks.TextChanged += Remarks_Change;
            lotno.TextChanged += Lotno_Change;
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
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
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
                    EmployeeId = w;
                    EmployeePicker.Text = z;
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

        async void CallUserInfo()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetUserId?UserId=" + Userid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data.ToArray();
                var y = x[0].Value;
                UserInfo = y;
               // CallEntity(UserInfo);
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        async void CallEntity(string user)
        {
            try
            {
                string Url = BaseLink + produrl + "GetEntity?PlantId=" + PlantId + "&userId=" + user + "&IsSysAdmin=" + sysadmin;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                EntityPicker.DataSource = data;
                EntityPicker.DisplayMemberPath = "UserName";
                EntityPicker.SelectionChanged += Entity_item_select;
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
            var selected = (MyClass)EntityPicker.SelectedItem;
            EntityId = selected.Id;
            EntityName = selected.UserName;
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
            EmployeeId = Id;
        }

        async void CallGeneralPO(string IssueId)
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetQualityPO?IssueId=" + IssueId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                POPicker.DataSource = data;
                POPicker.DisplayMemberPath = "Text";
                POPicker.Margin = new Thickness(8, 3, 0, -3);
                POPicker.SelectionChanged += GeneralPo_select;
                POPicker.HeightRequest = 40;
                POPicker.TextSize = 16;
                POPicker.ShowBorder = true;
                POPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void GeneralPo_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default)POPicker.SelectedItem;
            var Id = selected.Value;
            POID = Id;
        }

        async void Callshift(string ProcessId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetQualityShift?processId=" + ProcessId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "Text";
                ShiftPicker.SelectionChanged += Shift_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
        }

        async void CallPeriod(string IssueId)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetQualityPeriod?IssueId=" + IssueId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default>>();
                if(data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].Value !=  null)
                        {
                            PeriodPicker.Text = x[i].Text;
                            PeriodId = x[i].Value;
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

       
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        void Lotno_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            LotNo = newText;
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

        void LoadData()
        {

            if (Date != null && ShiftId != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityHeader();
                    scan.PlantId = "202034";
                    scan.EntityId = EntityId; 
                    string DateTime = Date + " " + "00:00:00.000";
                    scan.ProductionDate = DateTime;
                    scan.ProcessId = ProcessId;
                    scan.ProductionShiftId = ShiftId;
                    scan.ProductionOrderId = POID;
                    scan.IssueId = IssueID;
                    scan.PeriodId = PeriodId;
                    scan.ProductionInchargeId = EmployeeId;
                    scan.LotNumber = LotNo;
                    scan.Remarks = Remarks;
                    scan.PlanType = PlantType;
                    scan.WorkCenterId = WkCenterId;
                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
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
        private async void Button_Click(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Date != null && ShiftId != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostQualityHeader";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Convert.ToInt32(Md) > 0)
                        {
                            DataToSave.Clear();
                           /* Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Submit Successfully !!", "OK");
                            });*/
                            await Navigation.PushAsync(new QualityControlChild(Md.ToString(),IssueID));
                           // submit.IsEnabled = false;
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
    }
}