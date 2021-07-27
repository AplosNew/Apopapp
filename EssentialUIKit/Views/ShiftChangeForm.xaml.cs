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
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ShiftChangeForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, GpId, PlntId, Date, ShiftId, EmpId, CompId, ShiftInTime, RowId;
        decimal apd=1;
        string UserId, EmpName, ShiftHoursWithoutOT, ShiftFullDayDuration, ShiftSystemID, IsLock;
        string ShiftDuration, ShiftHalfDayDuration, ShiftShortDuration, ShiftOutTime;
        List<AttdnManualData> DataToSave = new List<AttdnManualData>();
        List<AttendanceProcessNewProcess> data = new List<AttendanceProcessNewProcess>();

        public ShiftChangeForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            DateEntry.Date = DateTime.Now;           
            Date = DateTime.Now.ToString("yyyy-MM-dd");
                       
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            PlantLbl.Text = IDz.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var IDa = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CompId = IDa.SingleOrDefault();

            Function();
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

        void Function()
        {            
            callEmpId();
            Callshift();           
        }
        
        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
            CompareDates();
        }

        void CompareDates()
        {
            ShiftEntry.Text = string.Empty;
            EmployeePicker.Text = "";
            NameEntry.Text = string.Empty;
            int result = DateTime.Compare(Convert.ToDateTime(Date), Convert.ToDateTime(DateTime.Now.ToShortDateString()));
            if (result > 0)
            {
                apd = 0;
            }
            else
            {
                apd = 1;            
            }
        }            

        async void callEmpId()
        {
            try {
                string url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + GpId + "&CompId=" + CompId + "&PlantId=" + PlntId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Code";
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
            var selected = (TestClass)EmployeePicker.SelectedItem;
            var x = selected.Value;
            EmpId = x;
            EmpName = selected.Text;
            if (EmpName != null)
            {
                NameEntry.Text = EmpName;
            }
            if(apd==1)
            {
                CallPreviousAttnd();
            }
        }

        async void CallPreviousAttnd()
        {
            try
            {
                var Urlx = "http://43.242.212.120/dhruvpop/api/" + "ManualAttndFromApp/GetExistingShift?EmpId=" +EmpId+ "&Date=" + Date ;
                var datax = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax.Count() > 0)
                {
                    var x = datax.ToArray();
                    var ExistingShift = x[0].Shift;
                    RowId = x[0].RowId;
                    IsLock = x[0].IsLock;
                    ExistingShiftlbl.IsVisible = true;
                    existingbd.IsVisible = true;
                    ShiftEntry.Text = ExistingShift;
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

        async void Callshift()
        {
            try
            {
                string Url = "http://43.242.212.120/dhruvpop/api/" + "ManualAttndFromApp/GetShiftData?Plant=" + PlntId+ "&Date="+Date;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<AttendanceProcessNewProcess>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "ShiftName";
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
            var selected = (AttendanceProcessNewProcess)ShiftPicker.SelectedItem;
            ShiftId = selected.SystemID;             
            ShiftDuration = selected.ShiftDuration;
            ShiftFullDayDuration = selected.ShiftFullDayDuration;
            ShiftHalfDayDuration = selected.ShiftHalfDayDuration;
            ShiftHoursWithoutOT = selected.ShiftHoursWithoutOT;
            ShiftShortDuration = selected.ShiftShortDuration;
            ShiftInTime=selected.ShiftInTime;
            ShiftOutTime = selected.ShiftOutTime;           
           
        }
    
      

        void LoadData()
        {
            if (apd == 0)
            {
                var ad = new AttdnManualData();
                ad.AddedBy = UserId;
                ad.GroupID = GpId;
                ad.EmpSystemID = EmpId;
                ad.OutTime = DBNull.Value.ToString();
                ad.InTime = DBNull.Value.ToString();
                ad.ShiftSystemId = ShiftId;
                ad.DayStatus = DBNull.Value.ToString();
                ad.WorkDate = Date;
                DataToSave.Add(ad);
            }
            else
            {
                var ad = new AttendanceProcessNewProcess();
                ad.AddedBy = UserId;
                ad.ShiftOutTime = ShiftOutTime;
                ad.ShiftInTime = ShiftInTime;
                ad.ShiftSystemID = ShiftId;
                ad.ManualShiftId = ShiftId;
                ad.ShiftDuration = ShiftDuration;
                ad.ShiftHoursWithoutOT = ShiftHoursWithoutOT;
                ad.ShiftHalfDayDuration = ShiftHalfDayDuration;
                ad.ShiftShortDuration = ShiftShortDuration;
                ad.ShiftFullDayDuration = ShiftFullDayDuration;
                ad.RowId = RowId;               
                data.Add(ad);
            }
                  
                     
        }

        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (string.IsNullOrEmpty(EmpId) == false && string.IsNullOrEmpty(Date) == false && string.IsNullOrEmpty(ShiftId) == false)
                    {
                        LoadData();
                        if (apd == 0)
                        {
                            string url = "http://43.242.212.120/dhruvpop/" + "api/ManualAttndFromApp/SaveData";

                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId.ToString() == "true")
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved Successfully !!", "OK");
                                });
                                await Navigation.PushAsync(new EmpUtilityHomePage());

                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Not Saved !!", "OK");
                                });
                            }

                        }
                        else if (apd == 1)
                        {
                            if (IsLock == "false")
                            {
                                string Url = "http://43.242.212.120/dhruvpop/" + "api/ManualAttndFromApp/Save";
                                var client = new HttpClient();
                                client.BaseAddress = new Uri(Url);
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                StringContent content = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
                                HttpResponseMessage responsex = await client.PostAsync(Url, content);
                                var result = await responsex.Content.ReadAsStringAsync();
                                var MasterId = JsonConvert.DeserializeObject(result);

                                if (MasterId.ToString() == "true")
                                {
                                    DataToSave.Clear();
                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        DisplayAlert("Alert", "Saved Successfully !!", "OK");
                                    });
                                    await Navigation.PushAsync(new EmpUtilityHomePage());

                                }
                                else
                                {
                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        DisplayAlert("Alert", "Not Saved", "OK");
                                    });
                                }
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Attendance is Locked !!", "OK");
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