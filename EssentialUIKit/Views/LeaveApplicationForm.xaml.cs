using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using EssentialUIKit.Models;
using Flurl.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SQLite;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using Xamarin.Essentials;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LeaveApplicationForm : ContentPage
    {
        string FDate,TDate,Reason,GpId,EmpId,PlantId,BaseLink, EmpType= "Local";
        decimal LeaveDays,counter=0;
        string CompId,CalId,LvId, RespersonId="", ResName,LvType="Full Day", EmpName, EmailId;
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

            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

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
            Function();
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
                string urly = BaseLink + "/api/EmployeeData/GetEmpType?EmpId=" + EmpId;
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

                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + EmpId;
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

                    string url = BaseLink + "/api/LeaveSystem/GetEmpInfo?EmpId=" + EmpId;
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
                        CallCalender();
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
                string Url = BaseLink + "/api/LeaveSystem/GetLeaveType?PlantId=" + PlantId + "&EmpId=" + EmpId + "&GroupId=" + GpId;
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
            LvId = Val;                     
            
        }

        async void CallCalender()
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
            try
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
            catch(Exception)
            {

            }
        }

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
            TimeSpan diff= Convert.ToDateTime(TDate) - Convert.ToDateTime(FDate);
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
                if (LvType.Equals("First Half Day") || LvType.Equals("Second Half Day"))
                {
                    LeaveDays = Convert.ToInt32(diff.Days) + 0.5m;
                }
                else
                {
                    LeaveDays = Convert.ToInt32(diff.Days) + 1;
                }
            }
        }

        private void radiobtn_CheckedChanged(object sender, Syncfusion.XForms.Buttons.CheckedChangedEventArgs e)
        {
            LvType = e.CurrentItem.Text;
        }

        private void LoadData()
        {
            var lv = new LeaveData();
            lv.AddedBy = EmpName;
            lv.AppliedBy = EmpId;
            lv.PlantID = PlantId;
            lv.CompanyId = CompId;
            lv.EmpSystemID = EmpId;
            lv.IsAdminApproved = "false";
            lv.IsApproved = "false";
            lv.IsPostApplied = "false";
            lv.IsCancel = "false";
            lv.DateAdded = DateTime.Now.ToString();
            lv.FirstApprovingAuthority = RespersonId;
            lv.FirstApprovingStatus = "false";
            lv.LeaveDays = LeaveDays;
            lv.ApprovalPerson =RespersonId;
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

        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    subchange();
                    if (counter != 1 && counter != 2 && LeaveDays > 0 && LvType != null && CalId != null && Reason != null && LvId != null && ResName != null)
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
                              var alert=  Md.ToString().Split('#')[1].ToString();
                                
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