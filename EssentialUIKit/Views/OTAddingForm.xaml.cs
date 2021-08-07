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
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class OTAddingForm : ContentPage
    {
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();
        string SectionId, SubId, DepId, Category, IsLocked,InTime,OutTime,OT;
        decimal a = 0, OverStay,b=0;  
        string Remarks = " ", BaseLink,GpId, EmpCode,Name, CId, PlntId, Date, EmpId;
        public SQLiteConnection conn;
        public OTAddingForm(string D,string R, string Dp, string S, string Ss,string Over)
        {
            InitializeComponent();
            Date = D;  Remarks = R;
            if (S != null && Ss != null && Dp != null)
            {
                SectionId = S;
                DepId = Dp; SubId = Ss;
            }
            OT = Over;
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            OTEntry.Text = OT;
            Function();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
        }
        void Function()
        {
            callEmpId();                  
        }
        async void callEmpId()
        {
                try
                {

                string url = "";
                if (DepId != null && SubId != null && SectionId != null)
                {
                    url = BaseLink + "/api/EmpUtility/GetUpdOTEmpCode?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId + "&Date=" + Date + "&DepId=" + DepId + "&SId=" + SectionId + "&SsId=" + SubId;
                }
                else
                {
                    url = BaseLink + "/api/EmpUtility/GetOTEmpCode?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId + "&Date=" + Date ;
             
                }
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
                var y = selected.Code;
                EmpId = x;EmpCode = y;
                GetData(EmpId);
        }

        async void GetData(string Emp)
        {
            string month = Date.Split('-')[1];
            string year = Date.Split('-')[0];
            string url = BaseLink + "/api/EmpUtility/CheckSalaryLock?EmpId=" + Emp + "&Month=" + month + "&Year=" + year;
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            if (data.Count() > 0)
            {
                foreach (MyClass emp in data)
                {
                    IsLocked = emp.IsLocked;
                }
                if (IsLocked == "true")
                {
                    a = 1;
                    await DisplayAlert("Hello", "Salary of " + EmpCode + "is Locked for this Month.Pls rectify that first !!", "Ok");
                }
                else
                {
                    a = 0;
                    string urlz = BaseLink + "/api/EmpUtility/GetShiftAttnd?EmpId=" + Emp + "&Date=" + Date;
                    var dataz = await urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    if (dataz.Count() > 0)
                    {
                        foreach (MyClass emp in dataz)
                        {
                            Category = emp.Category;
                            Name = emp.EmployeeName;
                            OutTime = emp.OutTime;
                            InTime = emp.InTime;
                            OverStay = emp.OTHour;
                        }
                        if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend")
                        {
                            NameEntry.Text = Name;  
                            b = 0;                       
                        }
                        else
                        {
                            b = 1;
                            await DisplayAlert("Hello", "Attendance of " + Name + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
                            NameEntry.Text = Name;
                        }
                    }
                    
                    if (InTime !=null)
                    {
                        InEntry.Text = InTime;
                    }
                    if(OutTime !=null)
                    {
                        OutEntry.Text = OutTime;
                    }
                    if(OverStay.ToString() !=null)
                    {
                        OverStayEntry.Text = OverStay.ToString();
                    }
                }
            }
            else
            {
                a = 0;
                string urlz = BaseLink + "/api/EmpUtility/GetShiftAttnd?EmpId=" + Emp + "&Date=" + Date;
                var dataz = await urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (dataz.Count() > 0)
                {
                    foreach (MyClass emp in dataz)
                    {
                        Category = emp.Category;
                        Name = emp.EmployeeName;
                        OutTime = emp.OutTime;
                        InTime = emp.InTime;
                        OverStay = emp.OTHour;
                    }
                    if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend")
                    {
                        NameEntry.Text = Name;b = 0;
                    }
                    else
                    {
                        NameEntry.Text = Name;b = 1;
                        await DisplayAlert("Hello", "Attendance of " + Name + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");

                    }
                }              

                if (InTime != null)
                {
                    InEntry.Text = InTime;
                }
                if (OutTime != null)
                {
                    OutEntry.Text = OutTime;
                }
                if (OverStay.ToString() != null)
                {
                    OverStayEntry.Text = OverStay.ToString();
                }

            }
        }

        async void LoadData()
        {
            if (a != 1 && b!=1)
            {
                    var m = Math.Min(OverStay, Convert.ToDecimal(OT));
                    var Info = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
                    string UserName = Info.SingleOrDefault();

                    var phy = new PhysicalVerifyModel();
                    phy.AddedDate = DateTime.Now.ToString();
                    phy.UpdatedDate = DateTime.Now.ToString();
                    phy.AddedBy = UserName;
                    phy.UpdatedBy = UserName;
                    phy.EmpSystemId = EmpId;
                    phy.OThour = m.ToString();
                    phy.WorkDate = Date;
                    phy.Remarks = Remarks;                 

                    DataToSave.Add(phy);               
            }
            else
            {
                await DisplayAlert("Alert", "Please recitfy already mentioned issues !! ", "Ok");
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

        private async void SfButton_Clicked_1(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (OT != null && EmpId!=null && OutTime !=null)
                    {
                        LoadData();
                        if (a != 1 && b != 1)
                        {
                            string url = BaseLink + "/api/EmpUtility/CreateOT";
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);

                            if (MasterId != null)
                            {
                                DataToSave.Clear();
                                await DisplayAlert("Alert", "Saved Sucessfully !!", "Ok");
                                await Navigation.PushAsync(new OTAddingForm(Date, Remarks, DepId, SectionId, SubId,OT));

                            }
                        }
                        else
                        {
                            await DisplayAlert("Alert", "Please recitfy already mentioned issues !! ", "Ok");

                        }
                    }
                    else
                    {
                        await DisplayAlert("Alert", "You have to Choose required Fields !!", "Ok");
                    }
                }

                catch (Exception ex)
                {
                    await DisplayAlert("Alert", ex.Message, "Ok");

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