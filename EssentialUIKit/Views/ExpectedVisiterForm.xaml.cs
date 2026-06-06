using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using Flurl.Http;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using System.Net.Http.Headers;
using System.Net;
using Syncfusion.SfAutoComplete.XForms;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExpectedVisiterForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid,Date,Type,Category, GroupId, EmpCode, ToMeet;
        string Remarks,Purpose, VisitorName, EmpType,MyName;
        List<VisitorModel> DataToSave = new List<VisitorModel>();

        public ExpectedVisiterForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            ExpectedTimeEntry.Time = DateTime.Now.TimeOfDay;

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = valuey.SingleOrDefault();

            PurpEntry.TextChanged += Purp_Change;
            RemarksEntry.TextChanged += Remarks_Change;
            VisitorNameEntry.TextChanged += Visitor_Name_Change;
            VisitorTypePicker.SelectionChanged += Type_select;
            VisitorCategoryPicker.SelectionChanged += Category_select;
            CallEmpInfo();
            Function();            
        }

        public async void Function()
        {
            try
            {
                string urly = BaseLink + "/api/EmployeeData/GetEmpType?EmpId=" + Userid;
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
                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + Userid;
                    var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (datax != null)
                    {
                        foreach (LeaveData emp in datax)
                        {
                            MyName = emp.EmpName;
                        }
                        callEmpName();
                    }                   

                }
                else
                {
                    string msg = "Hi there, Guest User you cann't do Visitor Entry Leave !! ";
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", msg, "OK");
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

        async void CallEmpInfo()
        {
            var valuex = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string EmpsysId = valuex.SingleOrDefault();
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/getEmployeedetails?EmployeeSysId=" + EmpsysId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInfo>>();
                if (data != null)
                {
                    var z = data.ToArray();
                    for (int i = 0; i < z.Count(); i++)
                    {
                        if (z[i].EmployeeCode != null)
                        {
                            EmployeePicker.Text = z[i].EmployeeName;
                            EmpCode = z[i].EmployeeCode;
                            ToMeet = EmpsysId;
                        }
                    }
                }


            }
            catch (Exception)
            {

            }
        }

        #region Text Fields
        void Purp_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Purpose = newText;
        }
        void Visitor_Name_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            VisitorName = newText;
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        #endregion

        #region Other Fields
        private void EstimatedDateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void Type_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = VisitorTypePicker.SelectedItem;
            Type = selected.ToString();
        }

        private void Category_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = VisitorCategoryPicker.SelectedItem;
            Category = selected.ToString();
        }

        #endregion
       
        void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            if (Ip != null)
            {
                Ip.ToString();
            }
            var emp = new VisitorModel();
            emp.AddedFromIP = Ip.ToString();
            emp.AddedBy = MyName;
            emp.ToMeet = ToMeet;
            emp.Purpose = Purpose;
            emp.Remarks = Remarks;
            emp.VisitorCategory = Category;
            emp.VisitorType = Type;
            emp.VisitorName = VisitorName;
            emp.CardNo = DBNull.Value.ToString();
            emp.NoOfPerson = "1";
            emp.MobileNo = DBNull.Value.ToString();
            emp.param = "Future";
            emp.ExpectedDate = Date;
            string Time= Date + " " +ExpectedTimeEntry.Time.ToString(@"hh\:mm");
            emp.ExpectedTime = Time;
            DataToSave.Add(emp);
        }

        async void callEmpName()
        {
            try
            {
                string url = BaseLink + "/api/QMSInspection/LoadAllResPersonDetailsForSelection?CompanyGroupId=" + GroupId +"";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Text";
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
            var x = selected.Code;
            var y = selected.Value;
            EmpCode = x;
            ToMeet = y;
            calldata(EmpCode);
        }
        async void calldata(string Emp)
        {
            try
            {
                string urlx = BaseLink + "/api/EmpUtility/GetEmpInfo?Code=" + Emp;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax != null)
                {
                    string Desgn="", Dep="";
                    foreach (MyClass emp in datax)
                    {
                        Desgn = emp.Designation;
                        Dep = emp.Department;
                       
                    }
                    if (Desgn != null && Dep != null)
                    {
                        DesgPicker.Text = Desgn;
                        DepPicker.Text = Dep;
                        desgborder.IsVisible = true;
                        desglbl.IsVisible = true;
                        depborder.IsVisible = true;
                        deplbl.IsVisible = true;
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
                    if (Purpose != null && Type != null && Category!=null 
                        && VisitorName!=null && ToMeet!=null)
                    {
                        LoadData();
                        string url = BaseLink + "/api/VisitorService/SaveEmpVisit";

                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        var result = await response.Content.ReadAsStringAsync();
                        var MasterId = JsonConvert.DeserializeObject(result);

                        if (MasterId.ToString().Contains("VSD"))
                        {
                            DataToSave.Clear();

                            string HiEmoji = new Emoji(0x1F917).ToString();
                            Device.BeginInvokeOnMainThread(async () =>
                            {
                                await DisplayAlert("Hello " + HiEmoji, "Saved Successfully ...", "Ok");
                            });                         
                            await Navigation.PushAsync(new ExpectedVisitorSelection());
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", MasterId.ToString(), "OK");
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