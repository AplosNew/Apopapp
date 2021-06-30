using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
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
    public partial class ManualDataAdd : ContentPage
    {
        string BaseLink, ShiftId, ShiftName, Othour, Remarks,PlantId;
        string Date, Category,EmpName,Emp,Status,Intime,OutTime, UserName, IsLocked;
        decimal OverStay,counter = 0;
        public SQLiteConnection conn;
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();

        public ManualDataAdd(string Shft,string Name,decimal Over,string PId,string D,string Eame,string EmpId,string St,string In,string Out)
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            ShiftId = Shft; ShiftName = Name;OverStay = Over;PlantId = PId;
            Date = D;EmpName = Eame; Emp = EmpId;Status = St;Intime = In;
            OutTime = Out;
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            RemarkEntry.TextChanged += Remark_Text;
            OTEntry.TextChanged += OT_Text;
            ShiftEntry.Text = ShiftName;
            OverstayEntry.Text = OverStay.ToString();
        }
       
        void OT_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Othour = newText;
        }
        
        void Remark_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;
        }
        
        async Task<decimal> CheckerFunc()
        {
            try
            {
                string month = Date.Split('-')[1];
                string year = Date.Split('-')[0];
                string url =BaseLink+ "/api/EmpUtility/CheckSalaryLock?EmpId=" + Emp + "&Month=" + month + "&Year=" + year;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    foreach (MyClass emp in data)
                    {
                        IsLocked = emp.IsLocked;
                    }
                    if (IsLocked == "true")
                    {
                        counter = 0;
                        await DisplayAlert("Hello", "Salary of " + EmpName + " is Locked for this Month.Pls rectify that first !!", "Ok");
                    }
                    else
                    {
                        string urlz = BaseLink + "/api/EmpUtility/GetAttndStatus?EmpId=" + Emp + "&Date=" + Date;
                        var dataz = await urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                        if (dataz.Count() > 0)
                        {
                            foreach (MyClass emp in dataz)
                            {
                                Category = emp.Category;
                            }
                            if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend" || Status.Equals("L") || Status.Equals("P"))
                            {
                                counter = 1;
                            }
                            else
                            {
                                counter = 0;
                                await DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
                            }
                        }
                    }
                }
                
                else
                {
                    string urlz = BaseLink + "/api/EmpUtility/GetAttndStatus?EmpId=" + Emp + "&Date=" + Date;
                    var dataz = await urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    if (dataz.Count() > 0)
                    {
                        foreach (MyClass emp in dataz)
                        {
                            Category = emp.Category;
                        }
                        if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend" || Status.Equals("L") || Status.Equals("P"))
                        {
                            counter = 1;
                        }
                        else
                        {
                            counter = 0;
                            await DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
                        }
                    }
                    else
                    {
                        if (Status.Equals("L") || Status.Equals("P"))
                        {
                            counter = 1;
                        }
                        else
                        {
                            counter = 0;
                            await DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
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
            return counter;
        }
       
        async void LoadData()
        {
            try
            {
                var Info = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                string Id = Info.SingleOrDefault();

                string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + Id;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                if (datax != null)
                {
                    foreach (LeaveData emp in datax)
                    {
                        UserName = emp.EmpName;
                    }
                }

                var phy = new PhysicalVerifyModel();
                phy.AddedDate = DateTime.Now.ToString();
                phy.UpdatedDate = DateTime.Now.ToString();
                phy.AddedBy = UserName;
                phy.UpdatedBy = UserName;
               // phy.ShiftSystemId = ShiftId;
                phy.EmpSystemId = Emp;
                phy.OThour = Convert.ToDecimal(Othour);
                phy.WorkDate = Date;
                //phy.InTime = Intime;
                phy.Remarks = Remarks;
                //phy.OutTime = OutTime;

                DataToSave.Add(phy);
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
                if (Convert.ToDecimal(Othour) > 0 && ShiftId != null && Convert.ToDecimal(Othour) <= OverStay)
                {
                    decimal x = await CheckerFunc();
                    if (x == 1)
                    {
                        LoadData();
                        try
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
                                await Navigation.PushAsync(new MyAppHomePage());
                            }
                            else
                            {
                                await DisplayAlert("Alert", "Something Wrong has Happened", "Ok");
                            }
                        }

                        catch (Exception ex)
                        {
                            await DisplayAlert("Alert", ex.Message, "Ok");
                           
                        }
                    }
                    else
                    {
                        await DisplayAlert("Alert", "Please rectify above issues first !!", "Ok");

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
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }

        }
        
    }
}