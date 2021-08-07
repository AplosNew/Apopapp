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
    public partial class ShiftAttnd2ndForm : ContentPage
    {
        decimal a= 0,OverStay,b=0;
        string ShiftName, Date, BaseLink, Othour, Remarks;
        string PlntId, Category,Emp,EmpName,Status,IsLocked;
        public SQLiteConnection conn;
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();

        public ShiftAttnd2ndForm(string Name,string D,string EmpId,string EName,string Sta,decimal Over,string Cat)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            ShiftName = Name;Category = Cat;
            Date = D;Emp = EmpId;EmpName = EName; Status = Sta;
            OverStay = Over;
          
            OverstayEntry.Text = OverStay.ToString();
            ShiftEntry.Text = ShiftName;
            OTEntry.TextChanged += OT_Text;
            RemarkEntry.TextChanged += Remark_Text;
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

        async Task<bool> CheckerFunc()
        {
            try
            {
                string month = Date.Split('-')[1];
                string year = Date.Split('-')[0];
                string url = BaseLink+"/api/EmpUtility/CheckSalaryLock?EmpId=" + Emp + "&Month=" + month + "&Year=" + year;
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
                        await DisplayAlert("Hello", "Salary of " + EmpName + " is Locked for this Month.Pls rectify that first !!", "Ok");

                    }
                    else
                    {
                        a = 0;

                        if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend" || Status.Equals("L") || Status.Equals("P"))
                        {
                            b = 0;
                        }
                        else if (Category == "Absent" || Status == "A")
                        {
                            b = 1;
                        }
                        else
                        {
                            b = 1;
                            await DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
                        }
                    }
                }
                else
                {
                    if (Category == "Present" || Category == "Late" || Category == "Holiday" || Category == "Weekend" || Status.Equals("L") || Status.Equals("P"))
                    {
                        b = 0;
                    }
                    else if (Category == "Absent" || Status == "A")
                    {
                        b = 1;
                    }
                    else
                    {
                        b = 1;
                        await DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");

                    }
                }                 

                
                if(a==0 && b==0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
            return true;
        }
        
        async void LoadData()
        {
            if (a != 1 && b != 1)
            {
                var Info = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
                string UserName = Info.SingleOrDefault();
                var m = Math.Min(OverStay, Convert.ToDecimal(Othour));

                var phy = new PhysicalVerifyModel();
                phy.AddedDate = DateTime.Now.ToString();
                phy.UpdatedDate = DateTime.Now.ToString();
                phy.AddedBy = UserName;
                phy.UpdatedBy = UserName;
                phy.EmpSystemId = Emp;
                phy.OThour = m.ToString();
                phy.WorkDate = Date;
                phy.Remarks = Remarks;

                DataToSave.Add(phy);
            }
            else
            {
                await DisplayAlert("Alert", "Please rectify already mentioned issues !! ", "Ok");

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
                    if (Othour != null)
                    {
                       bool x=await CheckerFunc();
                       if(x==true)
                       {                
                            LoadData();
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
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved Succesfully !!", "OK");
                                });
                                await Navigation.PushAsync(new EmpUtilityHomePage());
                            }
                            else
                            {
                                await DisplayAlert("Alert", "Something Wrong has Happened", "Ok");
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Hello", "Attendance of " + EmpName + " on " + Date + " isn't marked Present !! Pls rectify that first !!", "Ok");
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