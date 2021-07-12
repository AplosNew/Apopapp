using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Pickers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ShiftAttndForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, GpId, PlntId, Date, ShiftId, EmpId, CompId;
        decimal m=0,apd=1;
        string Status, InTime, OutTime, UserId, EmpName;
        string InDate, OutDate;              
        string ShiftName, Timings;
        List<AttdnManualData> DataToSave = new List<AttdnManualData>();
       
        public ShiftAttndForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            DateEntry.MinimumDate = DateTime.Now;           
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
            StatusPicker.SelectionChanged += status_select;
        }
        
        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
            CompareDates();
        }


        void CompareDates()
        {
            int result = DateTime.Compare(Convert.ToDateTime(Date), Convert.ToDateTime(DateTime.Now.ToShortDateString()));
            if (result > 0)
            {
                intimelbl.IsVisible = true;
                border1.IsVisible = true;
                border2.IsVisible = true;
                border3.IsVisible = true;
                border4.IsVisible = true;
                Outlbl.IsVisible = true;

                OutDate = Date;
                InDate = Date;

                OutDateEntry.Date = Convert.ToDateTime(Convert.ToDateTime(Date).ToString("yyyy-MM-dd"));
                InDateEntry.Date = Convert.ToDateTime(Convert.ToDateTime(Date).ToString("yyyy-MM-dd"));

                statusborder.IsVisible = true;
                statuslbl.IsVisible = true;
                apd = 0;
            }
            else
            {
                apd = 1;
                intimelbl.IsVisible = false;
                border1.IsVisible = false;
                border2.IsVisible = false;
                border3.IsVisible = false;
                border4.IsVisible = false;
                Outlbl.IsVisible = false;
                statusborder.IsVisible = false;
                statuslbl.IsVisible = false;
            }
        }

        private void InDateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            InDate = e.OldDate.ToString("yyyy-MM-dd");
            InDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void OutDateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            OutDate = e.OldDate.ToString("yyyy-MM-dd");
            OutDate = e.NewDate.ToString("yyyy-MM-dd");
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
                Namelbl.IsVisible = true;
                namebd.IsVisible = true;
                NameEntry.Text = EmpName;
            }
            
        }

       
        private void status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = StatusPicker.SelectedItem;
            Status = selected.ToString();
            StatusFilter();
        }

        void StatusFilter()
        {
            if(Status=="A")
            {
                intimelbl.IsVisible = false;
                border1.IsVisible = false;
                border2.IsVisible = false; 
                border3.IsVisible = false;
                border4.IsVisible = false; 
                Outlbl.IsVisible = false;
            }
            else
            {               
            
                    intimelbl.IsVisible = true;
                    border1.IsVisible = true;
                    border2.IsVisible = true;
                    border3.IsVisible = true;
                    border4.IsVisible = true;
                    Outlbl.IsVisible = true;
                
            }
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
            ShiftName = selected.Text;
            Timings = selected.Timings;
            ShiftTimings(Timings);
        }
    
        void ShiftTimings(string Timet)
        {
            Shftdes.IsVisible = true;
            Shftdes.Text = Timet;
        }
               

        void LoadData()
        {
            if (apd==0)
            {
                if (Status == "A")
                {
                    var ad = new AttdnManualData();
                    ad.AddedBy = UserId;
                    ad.GroupID = GpId;
                    ad.EmpSystemID = EmpId;
                    ad.OutTime = DBNull.Value.ToString();
                    ad.InTime = DBNull.Value.ToString();
                    ad.ShiftSystemId = ShiftId;
                    ad.DayStatus = Status;
                    ad.WorkDate = Date;
                    DataToSave.Add(ad);
                }
                else
                {
                    InTime = InDate + " " + InTimeEntry.Time.ToString(@"hh\:mm");
                    OutTime = OutDate + " " + OutTimeEntry.Time.ToString(@"hh\:mm");
                    DateTime d1 = Convert.ToDateTime(OutTime);
                    DateTime d2 = Convert.ToDateTime(InTime);
                   // decimal diff = (d1.Hour - d2.Hour) * 60 + (d1.Minute - d2.Minute) + (d1.Day - d2.Day) * 24 * 60;

                    //if (diff < 0 || diff == 0)
                    //{
                    //    m = 1;
                    //    Device.BeginInvokeOnMainThread(() =>
                    //    {
                    //        DisplayAlert("Alert", "Please Enter valid OutTime !!", "OK");
                    //    });

                    //}
                    //else
                    //{
                    //    m = 0;
                    //}
                    var ad = new AttdnManualData();
                    ad.AddedBy = UserId;
                    ad.GroupID = GpId;
                    ad.EmpSystemID = EmpId;
                    ad.OutTime = d1.ToString();
                    ad.InTime = d2.ToString();
                    ad.ShiftSystemId = ShiftId;
                    ad.DayStatus = Status;
                    ad.WorkDate = Date;
                    DataToSave.Add(ad);

                }
            }
            else
            {
                apd = 1;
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
                                string url = BaseLink + "/api/EmpUtility/SaveData";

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
                                        DisplayAlert("Alert", MasterId.ToString(), "OK");
                                    });
                                }                        

                        }
                        else if (apd==1)
                        {
                            string Url = BaseLink + "/api/EmpUtility/UpdateInFinal?EmpId=" + EmpId+ "&WKdate="+Date+ "&Shift="+ShiftId;
                            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetStringAsync();
                            var MasterIdx = JsonConvert.DeserializeObject(data);

                            if (MasterIdx.ToString()=="FromApp")
                            {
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
                                    DisplayAlert("Alert", data.ToString(), "OK");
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