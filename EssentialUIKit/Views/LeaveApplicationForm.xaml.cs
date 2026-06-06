using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LeaveApplicationForm : ContentPage
    {
        string FDate, TDate, Reason, GpId, EmpId, EmpCode, PlantId, BaseLink, CId, PlntId, EmpType = "Local", leaveEmpCode, LeaveEmpId;
        decimal LeaveDays, counter = 0;
        string CompId, CalId, LvId, RespersonId = "", ResName, LvType = "FullDay", EmpName, EmailId, LeveType, BId, CategoryId, RO, ROEmpName, ROSysId, BCode,loginid;
        int CheckAbility = 0;

        public SQLiteConnection conn;
        List<LeaveData> DataToSave = new List<LeaveData>();
        public LeaveApplicationForm()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<CalenderIdModel>();

            var value = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = value.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            /*var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();*/

            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = IDy.SingleOrDefault();

            var IDU = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            loginid = IDx.SingleOrDefault();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            FromDateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            ToDateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            ReasonEntry.TextChanged += Reason_Text;
            FDate = DateTime.Now.ToString("yyyy-MM-dd");
            TDate = DateTime.Now.ToString("yyyy-MM-dd");
            //CalenderPicker.Text = DateTime.Now.ToString("yyyy");
            //CalId = DateTime.Now.ToString("yyyy");
            //CallAlert();
            CallCalid();
            callEmpCode();
        }

       /* void CallAlert()
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                DisplayAlert("Alert", "It's Your Responsibility To Get Leave Approved Before Proceeding On Leave.", "OK");
            });
        }*/


        // EMP Select 

        async void CallCalid()
        {
            try
            {
               
                string Url = BaseLink + "/api/LeaveSystem/GetCalendar?PlantId=" + PlantId;
                    var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    if (data != null)
                    {
                    var z = data.ToArray();
                    for (int i = 0; i < z.Count(); i++)
                    {
                        
                        if (z[i].Text == DateTime.Now.ToString("yyyy"))
                        {
                            CalId = z[i].Value;
                        }
                    }
                    
                }


                CalenderIdModel cal = new CalenderIdModel();

                var ID = (from y in conn.Table<CalenderIdModel>() select y.Id).ToList();
                var x = ID.Count();

                if (x == 1)
                {
                    var val = ID.FirstOrDefault();
                    cal.CalId = CalId;
                    cal.EmpPlantId = PlantId;
                    cal.Id = val;
                    conn.Update(cal);
                }

                else
                {
                    cal.EmpPlantId = PlantId;
                    cal.CalId = CalId;
                    conn.Insert(cal);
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

        async void callEmpCode()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Name";
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += Emp_select;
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

        private void Emp_select(object sender, EventArgs e)
        {
            var selected = (Default2)EmployeePicker.SelectedItem;
            var x = selected.Name;
            var y = selected.Value;
            leaveEmpCode = x;
            LeaveEmpId = y;
            EmpId = y;
            Callleavebalancetrn();
            calldata();
            Function();
            // calldata(EmpCode);
        }

        async void Callleavebalancetrn()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string url1 = BaseLink + "/api/LeaveSystem/GetLeaveBalance?EmpId=" + LeaveEmpId + "&CalId=" + CalId;
                    var data = await url1.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveBalanceData>>();
                    var result = await client.GetStringAsync(url1);
                    var ResultList = JsonConvert.DeserializeObject<List<LeaveBalanceData>>(result);
                    dataGrid.ItemsSource = data;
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                });
            }
        }

        // Emp scan

        private async void Scan_Clicked(object sender, EventArgs e)
        {
            try
            {
                var options = new MobileBarcodeScanningOptions();
                options.PossibleFormats = new List<ZXing.BarcodeFormat>() {
                ZXing.BarcodeFormat.QR_CODE
               };
                options.TryInverted = false;
                options.DisableAutofocus = false;
                options.AutoRotate = false;

                var scanner = new MobileBarcodeScanner();

                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                scanner.AutoFocus();

                //This will start scanning
                ZXing.Result result = await scanner.Scan(options);

                //Show the result returned.              
                if (result != null)
                {
                    string datax = result.Text;
                    LeaveEmpId = datax.Split('#')[0].ToString();
                    EmpId = datax.Split('#')[0].ToString();
                    leaveEmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    EmployeePicker.Text = leaveEmpCode;
                    Callleavebalancetrn();
                    calldata();
                    Function();
                }
                else
                {
                    await DisplayAlert("", "No Barcode !!", "Ok");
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



        /*private async void Balence_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (CalId == DateTime.Now.ToString("yyyy"))
                {
                    string Url = BaseLink + "/api/LeaveSystem/GetCalendar?PlantId=" + PlantId;
                    var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    if (data != null)
                    {
                        var z = data.ToArray();
                        for (int i = 0; i < z.Count(); i++)
                        {
                            if (z[i].Text == DateTime.Now.ToString("yyyy"))
                            {
                                CalId = z[i].Value;
                            }
                        }
                    }

                }
                else
                {

                }

                CalenderIdModel cal = new CalenderIdModel();

                var ID = (from y in conn.Table<CalenderIdModel>() select y.Id).ToList();
                var x = ID.Count();

                if (x == 1)
                {
                    var val = ID.FirstOrDefault();
                    cal.CalId = CalId;
                    cal.EmpPlantId = PlantId;
                    cal.Id = val;
                    conn.Update(cal);
                }

                else
                {
                    cal.EmpPlantId = PlantId;
                    cal.CalId = CalId;
                    conn.Insert(cal);
                }

                await Navigation.PushAsync(new LeaveBalancePage());

            }
            catch (Exception)
            {

            }
        }*/
        async void calldata()
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetEmployeeBudget?Id=" + LeaveEmpId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ROCode>>();
                if (datax != null)
                {
                    foreach (ROCode emp in datax)
                    {

                        BCode = emp.Name;
                        BId = emp.Value;
                        RO = emp.ROCodes;
                    }


                    if (RO != null)
                    {
                        CallRoName(RO);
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

        async void CallRoName(string ROId)
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetRoName?Id=" + ROId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (datax != null)
                {
                    foreach (Default2 emp in datax)
                    {

                        ROEmpName = emp.Name;
                        ROSysId = emp.Value;
                    }

                    if (ROEmpName != null)
                    {
                        ROName.Text = ROEmpName;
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
        void Reason_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Reason = newText;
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



        public async void Function()
        {
            try
            {
                string urly = BaseLink + "/api/EmployeeData/GetEmpType?EmpId=" + LeaveEmpId;
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datay.Count() > 0)
                {
                    foreach (MyClass emp in datay)
                    {
                        EmpType = emp.EmpType;

                    }

                }
                if (EmpType != "Guest")
                {

                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + LeaveEmpId;
                    var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (datax != null)
                    {
                        foreach (LeaveData emp in datax)
                        {
                            PlantId = emp.PlantID;
                            CompId = emp.CompanyId;
                            EmpName = emp.EmpName;
                        }
                    }

                    string url = BaseLink + "/api/LeaveSystem/GetEmpInfo?EmpId=" + LeaveEmpId;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (data.Count() > 0)
                    {
                        foreach (LeaveData emp in data)
                        {
                            RespersonId = emp.RespersonId;
                            ResName = emp.ResPersonName;
                            EmailId = emp.EmailId;
                        }
                    }
                    if (RespersonId.Equals(""))
                    {
                        EmpLbl.IsVisible = true;
                        EmpLbl.Text = "Please assign responsible budget code to employee's budget code !! ";
                        counter = 1;
                    }
                    else
                    {
                        counter = 0;
                        //CallCalender();
                        CallLeaveType();
                    }
                }
                else
                {
                    EmpLbl.IsVisible = true;
                    EmpLbl.Text = "Hi there, Guest User you can not apply Leave !! ";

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

        async void CallLeaveType()
        {
            try
            {
                string Url = BaseLink + "/api/LeaveSystem/GetLeaveType?PlantId=" + PlantId + "&EmpId=" + LeaveEmpId + "&GroupId=" + GpId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                LeaveTypePicker.DataSource = data;
                LeaveTypePicker.DisplayMemberPath = "Text";
                LeaveTypePicker.SelectionChanged += Lv_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Lv_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)LeaveTypePicker.SelectedItem;
            var Val = selected.Value;
            LeveType = selected.Text;
            LvId = Val;
        }

        async void CallLeaveCheck(string leavetype, decimal LeaveDays)
        {
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuea = (from y in conn.Table<CalenderIdModel>() select y.CalId).ToList();
            CalId = valuea.SingleOrDefault();
            string url1 = BaseLink + "/api/LeaveSystem/GetLeaveBalance?EmpId=" + LeaveEmpId + "&CalId=" + CalId;
            try
            {
                var data = await url1.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveBalanceData>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {

                        if (x[i].LeaveName == leavetype)
                        {
                            string balence = x[i].ClosingBalance;
                            string Appiled = x[i].AppliedLeave;
                            string Availed = x[i].AvailedDays;
                            decimal ToSub = Convert.ToDecimal(Appiled) - Convert.ToDecimal(Availed);
                            decimal Check = Convert.ToDecimal(balence) - Convert.ToDecimal(ToSub);
                            if (LeaveDays > Check)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "You Can't Apply more than your Leave Balance", "OK");
                                });
                                CheckAbility = 1;
                                LeaveTypePicker.Text = null;
                                LvId = null;
                                TDate = null;
                            }
                            else
                            {
                                CheckAbility = 0;
                            }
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
               // CalenderPicker.Text = null;
                LeaveTypePicker.Text = null;
               // CalId = null;
                LvId = null;
                TDate = null;
            }

        }

        /*async void CallCalender()
        {
            try
            {
                string Url = BaseLink + "/api/LeaveSystem/GetCalendar?PlantId=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CalenderPicker.DataSource = data;
                CalenderPicker.DisplayMemberPath = "Text";
                CalenderPicker.SelectionChanged += Cal_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Cal_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CalenderPicker.SelectedItem;
            var Val = selected.Value;
            CalId = Val;
            #region Commt
            *//*try
            {
                var selected = (MyClass)CalenderPicker.SelectedItem;
                var Val = selected.Value;
                CalId = Val;

                CalenderIdModel cal = new CalenderIdModel();

                var ID = (from y in conn.Table<CalenderIdModel>() select y.Id).ToList();
                var x = ID.Count();

                if (x == 1)
                {
                    var val = ID.FirstOrDefault();
                    cal.CalId = CalId;
                    cal.EmpPlantId = PlantId;
                    cal.Id = val;
                    conn.Update(cal);
                }

                else
                {
                    cal.EmpPlantId = PlantId;
                    cal.CalId = CalId;
                    conn.Insert(cal);
                }
                Device.BeginInvokeOnMainThread(async () =>
                {
                    string action = await DisplayActionSheet("Do you want to see your Leave Balance ?", "No", "Yes");
                    if (action == "Yes")
                    {
                        await Navigation.PushAsync(new LeaveBalancePage());
                    }

                    else
                    {
                        return;
                    }
                });
            }
            catch (Exception)
            {

            }*//*
            #endregion Commt
        }*/

        private void From_DateSelected(object sender, DateChangedEventArgs e)
        {
            FDate = e.OldDate.ToString("yyyy-MM-dd");
            FDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void To_DateSelected(object sender, DateChangedEventArgs e)
        {
            TDate = e.OldDate.ToString("yyyy-MM-dd");
            TDate = e.NewDate.ToString("yyyy-MM-dd");
            subchange();
        }

        private void subchange()
        {
            TimeSpan diff = Convert.ToDateTime(TDate) - Convert.ToDateTime(FDate);
            if (Convert.ToInt32(diff.Days) < 0)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Choose Correct Date", "OK");
                });
                counter = 2;
            }
            else
            {
                counter = 0;
                if (LvType.Equals("FirstHalfDay") || LvType.Equals("SecondHalfDay"))
                {
                    LeaveDays = Convert.ToInt32(diff.Days) + 0.5m;
                    //CallLeaveCheck(LeveType, LeaveDays);
                }
                if (LvType.Equals("FullDay"))
                {
                    LeaveDays = Convert.ToInt32(diff.Days) + 1;
                    //CallLeaveCheck(LeveType, LeaveDays);
                }
                if (LvType.Equals("ShortDay"))
                {
                    LeaveDays = Convert.ToInt32(diff.Days) + 0.25m;
                }
                if (LeveType != null)
                {
                    CallLeaveCheck(LeveType, LeaveDays);
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please Choose LeaveType", "OK");
                    });
                }
            }
        }

        private void radiobtn_CheckedChanged(object sender, Syncfusion.XForms.Buttons.CheckedChangedEventArgs e)
        {
            LvType = e.CurrentItem.Text;
        }

        private void LoadData()
        {
            if (TDate != null)
            {
                var lv = new LeaveData();
                lv.AddedBy = EmpId;
                lv.AppliedBy = EmpId;
                lv.PlantID = PlantId;
                lv.CompanyId = CompId;
                lv.EmpSystemID = LeaveEmpId;
                lv.IsAdminApproved = "false";
                lv.IsApproved = "false";
                lv.IsPostApplied = "false";
                lv.IsCancel = "false";
                lv.DateAdded = DateTime.Now.ToString();
                lv.FirstApprovingAuthority = ROSysId;
                lv.FirstApprovingStatus = "false";
                lv.LeaveDays = LeaveDays;
                lv.ApprovalPerson = ResName;
                lv.LeaveDayType = LvType;
                lv.LeaveStatus = "Pending";
                lv.LvReason = Reason;
                lv.FromDate = FDate;
                lv.BabyNo = 0;
                lv.EmailId = EmailId;
                lv.ResPersonName = ResName;
                lv.ToDate = TDate;
                lv.GroupID = GpId;
                lv.LTSystemID = LvId;
                DataToSave.Add(lv);
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Select To Date ", "OK");
                });
            }

        }

        private async void Button_Click(object sender, EventArgs e)
        {
            #region Leve Check
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuea = (from y in conn.Table<CalenderIdModel>() select y.CalId).ToList();
            CalId = valuea.SingleOrDefault();
            string url1 = BaseLink + "/api/LeaveSystem/GetLeaveBalance?EmpId=" + LeaveEmpId + "&CalId=" + CalId;
            try
            {
                var data = await url1.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveBalanceData>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {

                        if (x[i].LeaveName == LeveType)
                        {
                            string balence = x[i].ClosingBalance;
                            string Appiled = x[i].AppliedLeave;
                            string Availed = x[i].AvailedDays;
                            decimal ToSub = Convert.ToDecimal(Appiled) - Convert.ToDecimal(Availed);
                            decimal Check = Convert.ToDecimal(balence) - Convert.ToDecimal(ToSub);
                            if (LeaveDays > Check)
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "You Can't Apply more than your Leave Balance", "OK");
                                });
                                CheckAbility = 1;
                                LeaveTypePicker.Text = null;
                                LvId = null;
                                TDate = null;
                            }
                            else
                            {
                                CheckAbility = 0;
                            }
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
                //CalenderPicker.Text = null;
                LeaveTypePicker.Text = null;
               // CalId = null;
                LvId = null;
                TDate = null;
            }
            #endregion Leve Check
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (CheckAbility == 0)
                    {
                        subchange();
                        if (counter != 1 && counter != 2 && LeaveDays > 0 && LvType != null && CalId != null && Reason != null && LvId != null)
                        {
                            LoadData();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Processing, Please Wait !!", "OK");
                            });
                            Save.IsVisible = false;
                            string url = BaseLink + "/api/LeaveSystem/Create";
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await client.PostAsync(url, content);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Md = JsonConvert.DeserializeObject(resultx);
                            if (Md != null)
                            {
                                if (Md.ToString().Contains("Lt"))
                                {
                                    if (EmailId != null)
                                    {
                                        Device.BeginInvokeOnMainThread(() =>
                                        {
                                            DisplayAlert("Alert", "Mail has been sent to " + ResName + " !!", "OK");
                                        });
                                    }
                                    else
                                    {
                                        Device.BeginInvokeOnMainThread(() =>
                                        {
                                            DisplayAlert("Alert", "Information is sent to higher Authority !! ", "OK");
                                        });
                                    }
                                    await Navigation.PushAsync(new MyAppHomePage());
                                }
                                else
                                {
                                    var alert = Md.ToString().Split('#')[1].ToString();

                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        DisplayAlert("Alert", alert, "OK");
                                    });
                                }

                                Save.IsVisible = true;
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Something Wrong has happened", "OK");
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
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }
        }
    }
}