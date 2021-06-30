using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EssentialUIKit.Models;
using Plugin.Connectivity;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SQLite;
using Flurl.Http;
using Xamarin.Essentials;
using System.Net.Http;
using Newtonsoft.Json;
using RestSharp;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ManualAttndUpdate : ContentPage
    {
        public SQLiteConnection conn;
        decimal checkcount = 0,count = 0,m=0;
        string EmpCode, EmpId, EmpName, Status, Category, Intime, OutTime,Date, Reason, PropIn,PropOut;
        string BaseLink,Shift, PlantId, Timings, UserId,OtEligible, GpId, ShiftOut, ShiftId, UserName;
        string InDate, OutDate, PropInDate, PropOutDate;
        List<AttdnManualData> DataToSave = new List<AttdnManualData>();

        public ManualAttndUpdate(string ECode,string Emp, string Name, string Stat,string Catg, string In,string Out,string Shft,string Id,string D)
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault(); 
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();
            PropInDate = DateTime.Now.ToString("yyyy-MM-dd");
            PropOutDate = DateTime.Now.ToString("yyyy-MM-dd");
            OutDate = DateTime.Now.ToString("yyyy-MM-dd");
            InDate = DateTime.Now.ToString("yyyy-MM-dd");

            EmpCode = ECode;EmpId = Emp;EmpName = Name;Status = Stat;Date = D;
            Category = Catg;Intime = In; OutTime = Out;Shift = Shft;ShiftId = Id;
            Function();
        }

        async void Function()
        {
            try
            {
                if (EmpCode != null && EmpName != null && Shift != null && Status != null)
                {
                    CodeEntry.Text = EmpCode;
                    NameEntry.Text = EmpName;
                    ShiftPicker.Text = Shift;
                    StatusPicker.Text = Status;
                    DateEntry.Text = Date.Split(' ')[0];
                }
                if (Intime != null)
                {
                    string intx = Intime.Split(' ')[1].ToString() + " " + Intime.Split(' ')[2].ToString();
                    DateTime d = DateTime.Parse(intx);
                    string x = d.ToString("HH:mm");
                    TimeSpan ts = TimeSpan.Parse(x);
                    InTimeEntry.Time = ts;
                    string y = Intime.Split(' ')[0];
                    string m = y.Split('/')[2] + "-" + y.Split('/')[0] + "-" + y.Split('/')[1];
                    InDateEntry.Date = Convert.ToDateTime(m);
                    InDate = m;
                }
                else
                {
                    InTimeEntry.Time = new TimeSpan(12, 0, 0); 
                    InDateEntry.Date = DateTime.Now;
                }
                if (OutTime != null)
                {
                    string outx = OutTime.Split(' ')[1].ToString() + " " + OutTime.Split(' ')[2].ToString();
                    DateTime d = DateTime.Parse(outx);
                    string x = d.ToString("HH:mm");
                    TimeSpan tso = TimeSpan.Parse(x);
                    OutTimeEntry.Time = tso; 
                    string y = OutTime.Split(' ')[0];
                    string m = y.Split('/')[2] + "-" + y.Split('/')[0] + "-" + y.Split('/')[1];
                    OutDateEntry.Date = Convert.ToDateTime(m);
                    OutDate = m;
                }
                else
                {
                    OutTimeEntry.Time = new TimeSpan(12, 0, 0);
                    OutDateEntry.Date = DateTime.Now;
                }

               
                if (Status == "OD" || Status == "RST" || Category == "Leave")
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You cann't modify it,Pls rectify your Status First !!", "OK");
                    });
                    checkcount = 1;
                }
                else
                {
                    checkcount = 0;
                }
               
                string urlz = BaseLink + "/api/EmpUtility/CheckOTEligible?EmpId=" + EmpId;
                var dataz = await urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (dataz.Count() > 0)
                {
                    foreach (MyClass emp in dataz)
                    {
                        OtEligible = emp.IsOTEntitled;
                    }
                    if (OtEligible == "true")
                    {
                        count = 1;
                        intimelbl.Text = "InTime *";
                        Outlbl.Text = "OutTime *";
                    }
                    else
                    {
                        count = 0;
                    }

                }
                string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + EmpId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                if (datax != null)
                {
                    foreach (LeaveData emp in datax)
                    {
                        PlantId = emp.PlantID;
                    }
                    ReasonEntry.TextChanged += reason_change;
                    StatusPicker.SelectionChanged += status_select;
                    Callshift();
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
                string urlx = BaseLink + "/api/EmpUtility/GetPartShift?PlantId=" + PlantId + "&Id=" + ShiftId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax.Count() > 0)
                {
                    string m = "";
                    foreach (MyClass emp in datax)
                    {
                        m = emp.OutTime;
                        Timings = emp.Timings;
                    }
                    ShiftOut = m.Split(' ')[1] + m.Split(' ')[2];
                    Shftdes.Text = Timings; Shftdes.IsVisible = true;
                }


                string Url = BaseLink + "/api/EmpUtility/GetShiftTimings?PlantId=" + PlantId;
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
            Timings = selected.Timings;
            string ShftOut = selected.OutTime;
            ShiftTimings(Timings, ShftOut);
        }
        
        void ShiftTimings(string Timet, string Shft)
        {
            string x = Shft.Split(' ')[1] + Shft.Split(' ')[2];
            ShiftOut = x.ToString();
            Shftdes.IsVisible = true;
            Shftdes.Text = Timet;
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

        private void PropOutEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            PropOutDate = e.OldDate.ToString("yyyy-MM-dd");
            PropOutDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void PropInDateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            PropInDate = e.OldDate.ToString("yyyy-MM-dd");
            PropInDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = StatusPicker.SelectedItem;
            Status = selected.ToString();
        }
        
        void reason_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Reason = newText;
        }

        async void LoadData()
        {
            try
            {
                List<AttdnManualData> DataToSavex = new List<AttdnManualData>();

                Intime = InDate + " " + InTimeEntry.Time.ToString(@"hh\:mm");
                OutTime = OutDate + " " + OutTimeEntry.Time.ToString(@"hh\:mm");
                if (count == 1)
                {
                    DateTime d1 = Convert.ToDateTime(OutTime);
                    DateTime d2 = Convert.ToDateTime(Intime);
                    decimal diff = (d1.Hour - d2.Hour) * 60 + (d1.Minute - d2.Minute)+(d1.Day - d2.Day) * 24 * 60;
                    if (diff < 0 || diff == 0)
                    {
                        m = 1;
                    }
                    else
                    {
                        m = 0;
                    }

                }
                if (m != 1)
                {
                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + UserId;
                    var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (datax != null)
                    {
                        foreach (LeaveData emp in datax)
                        {
                            UserName = emp.EmpName;
                        }
                    }

                    PropIn = PropInDate + " " + PropInEntry.Time.ToString(@"hh\:mm");
                    PropOut = PropOutDate + " " + PropOutEntry.Time.ToString(@"hh\:mm");

                    var ad = new AttdnManualData();
                    ad.AddedBy = UserName;
                    ad.GroupID = GpId;
                    ad.OutTime = OutTime;
                    ad.InTime = Intime;
                    ad.ShiftSystemId = ShiftId;
                    ad.DayStatus = Status;
                    ad.WorkDate = Date.Split(' ')[0];
                    ad.EmpSystemID = EmpId;
                    DataToSavex.Add(ad);

                    DataToSave = DataToSavex;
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
            {
                try 
                {
                    if (Status != null && EmpId != null && Date != null && ShiftId != null)
                    {
                        if (checkcount == 1)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Please rectify above issues !!", "OK");
                            });
                        }
                        else
                        {
                            LoadData();
                            if (m != 1)
                            {
                               // string url ="http://43.242.212.120/dhruvpop/api/EmpUtility/SaveSubData";

                                //var client = new HttpClient();
                                //client.BaseAddress = new Uri(url);
                                //StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                                //HttpResponseMessage response = await client.PostAsync(url, content);
                                //var result = await response.Content.ReadAsStringAsync();
                                //var MasterId = JsonConvert.DeserializeObject(result);

                                string url = "http://43.242.212.120/dhruvpop/api/EmpUtility/SaveSubData";
                                var client = new RestClient(url);
     // For authorization  security left here 
     //client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                client.Timeout = -1;
                                var request = new RestRequest(Method.POST);
                                request.AddHeader("Content-Type", "application/json");
                                request.AddParameter("application/json", JsonConvert.SerializeObject(DataToSave), ParameterType.RequestBody);
                                IRestResponse response = await client.ExecuteAsync(request);
                                var MasterId = JsonConvert.DeserializeObject(response.Content);

                                if (MasterId != null)
                                {
                                    DataToSave.Clear();
                                    if (count == 1)
                                    {
                                        DateTime d1 = Convert.ToDateTime(OutTime);
                                        DateTime d2 = Convert.ToDateTime(ShiftOut);
                                        decimal diff = (d1.Hour - d2.Hour) * 60 + (d1.Minute - d2.Minute);

                                        await Navigation.PushAsync(new ManualDataAdd(ShiftId, Shift, diff, PlantId, Date, EmpName, EmpId, Status, Intime, OutTime));

                                    }
                                    else
                                    {
                                        Device.BeginInvokeOnMainThread(() =>
                                        {
                                            DisplayAlert("Alert", "Saved Successfully !!", "OK");
                                        });
                                        await Navigation.PushAsync(new MyAppHomePage());
                                    }

                                }
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Please Enter Valid In & OutTime !!", "OK");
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