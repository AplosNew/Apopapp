using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Telegram.Bot.Types;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OverTime : ContentPage
    {
        private ObservableCollection<EmpOTHour> empInfo;
        public ObservableCollection<EmpOTHour> EmpInfoCollection
        {
            get { return empInfo; }
            set { this.empInfo = value; }
        }
        string Date, BaseLink, OTHour, Api = "/api/ManualAttndFromApp/", UserId, GpId, CId, PlntId, Bcode, SupervisorId, Lineno, ShiftId, EntityId, UserInfo, UserIdNew;
        string PlantId, ProcessId, CompanyId;
        string produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, WkCenterId;
        string BudgetId, NewDep, NewDesg;
        decimal apd = 1;
        public SQLiteConnection conn;
        List<AttendanceOTModel> DataToSave = new List<AttendanceOTModel>();
        List<AttendanceProcessNewProcess> data = new List<AttendanceProcessNewProcess>();
        public OverTime()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            empInfo = new ObservableCollection<EmpOTHour>();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            var valuexYY = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserIdNew = valuexYY.SingleOrDefault();

            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDxy = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = IDxy.SingleOrDefault();

            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            produrl = "/api/ProductionSummary/";

            Callshift();
            othour.TextChanged += OT_Change;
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

        async void Callshift()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetShiftTimings?PlantId=" + PlntId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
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
            var selected = (MyClass)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
        }

        void OT_Change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            OTHour = newText;
        }

        private void Scanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (App.MainFunction != null)
                {
                    App.MainFunction.Invoke((IBarcodeInterface)this);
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
                    LoadData(datax);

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

        async void LoadData(string datax)
        {
            try
            {
                sub.IsVisible = true;
                dataGrid.IsVisible = true;
                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();

                string Url = BaseLink + "/api/DetentionAPI/GetActiveEmployee?EmpSysId=" + empsystemId;
                var dataxz = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (dataxz.Count > 0)
                {
                    var x = dataxz.ToArray();
                    if (x[0].Value == "Active")
                    {
                        empInfo.Add(new EmpOTHour(EmpCode, Name, OTHour));
                        dataGrid.ItemsSource = EmpInfoCollection;

                        DateTime inputDate = DateTime.Parse(Date);

                        // 1. Get Month and Year
                        int year = inputDate.Year;
                        int month = inputDate.Month;

                        // 2. Get Week of the Month
                        int weekOfMonth = GetWeekOfMonth(inputDate);

                        var ad = new AttendanceOTModel();
                        ad.TargetOT = OTHour;
                        ad.PlanOT = "0";
                        ad.AllowedOTLimit = "0";
                        ad.AppliedOTLimit = "0";
                        ad.StandardOT = "0";
                        ad.AdditionalOT = "0";
                        ad.OTWeek = weekOfMonth.ToString();
                        ad.OTMonth = month.ToString();
                        ad.OTYear = year.ToString();
                        ad.EmpSystemID = empsystemId;
                        ad.IsOTComfirm = "True";
                        ad.WorkDate = Date;
                        ad.OTComfirmBy = UserIdNew;
                        DataToSave.Add(ad);

                        /*var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                        if (Ip != null)
                        {
                            Ip.ToString();
                        }


                        if (apd == 0)
                        {
                            var ad = new PhysicalVerifyModel();
                            ad.AddedBy = UserIdNew;
                            ad.InOutParam = "In";
                            ad.EmpSystemId = empsystemId;
                            ad.AddedFromIP = Ip.ToString();
                            ad.WorkDate = Date;
                            ad.Lineno = Lineno;
                            ad.ShiftId = ShiftId;
                            ad.SupervisorId = SupervisorId;
                            ad.EntityId = EntityId;
                            DataToSave.Add(ad);
                        }
                        else
                        {
                            var adx = new AttendanceProcessNewProcess();
                            adx.AddedBy = UserIdNew;
                            adx.WorkDate = Date;
                            adx.InOutParam = "In";
                            adx.AddedFromIP = Ip.ToString();
                            adx.PlantID = PlntId;
                            adx.EmpSystemID = empsystemId;
                            adx.Lineno = Lineno;
                            adx.ShiftId = ShiftId;
                            adx.SupervisorId = SupervisorId;
                            adx.EntityId = EntityId;
                            data.Add(adx);
                        }*/
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Success", EmpCode + " " + Name + " this employee is Separated", "ok");
                        });
                    }


                    //GetUpdatedAvailQty();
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

        public static int GetWeekOfMonth(DateTime date)
        {
            // Get the calendar rule based on system culture setup
            Calendar calendar = CultureInfo.CurrentCulture.Calendar;
            CalendarWeekRule weekRule = CultureInfo.CurrentCulture.DateTimeFormat.CalendarWeekRule;
            DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;

            // Find the week number of the year for the given date
            int targetWeekOfYear = calendar.GetWeekOfYear(date, weekRule, firstDayOfWeek);

            // Find the week number of the year for the 1st day of this month
            DateTime firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
            int firstWeekOfYear = calendar.GetWeekOfYear(firstDayOfMonth, weekRule, firstDayOfWeek);

            // Subtract the two and add 1 to get a 1-based index (Weeks 1 to 5+)
            return (targetWeekOfYear - firstWeekOfYear) + 1;
        }

        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (string.IsNullOrEmpty(Date) == false)
                    {
                        if (0 == 0)
                        {
                            string url = BaseLink + "/api/DetentionAPI/PostAttendanceOT";
                            sub.IsVisible = false;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);
                            if (MasterId.ToString() == "true")
                            {

                                dataGrid.IsVisible = false;
                                var y = DataToSave.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + y.ToString() + " Records Successfully !!", "OK");

                                });
                                DataToSave.Clear();
                                empInfo.Clear();

                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", MasterId.ToString(), "OK");
                                });
                            }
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
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }
        }

        

        public void ReadBarcodeFunc(string Param)
        {
            LoadData(Param);
        }

    }
}