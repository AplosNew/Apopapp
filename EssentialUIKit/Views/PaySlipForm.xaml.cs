using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PaySlipForm : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, PlantId, BaseLink, EmpType, CompId,Year,Month,GroupId, EmpName;
        
        int MonthInNum=0;
      
        public PaySlipForm()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = value.SingleOrDefault();
           
            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            Function();
            string currentYear = DateTime.Now.Year.ToString();
            string previousMonth = DateTime.Now.AddMonths(-1).ToString("MMMM");
            Year = currentYear;
            MonthPicker.Text = previousMonth;
            YearPicker.Text = currentYear;
            ValidateFuncn(previousMonth);
        }

        public async void Function()
        {
            try
            {
                MonthPicker.SelectionChanged += Month_select;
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
                    CallCalender();
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Hi there, Guest User you can not check Salary Slip !! ", "OK");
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

        async void CallCalender()
        {
            try
            {
                string Url = BaseLink + "/api/LeaveSystem/GetCalendar?PlantId=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                YearPicker.DataSource = data;
                YearPicker.DisplayMemberPath = "Text";
                YearPicker.SelectionChanged += Year_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Year_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)YearPicker.SelectedItem;
            var Val = selected.Text;
            Year = Val;
        }

        private void Month_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = MonthPicker.SelectedItem;
            Month = selected.ToString();
            ValidateFuncn(Month);
        }
        
        void ValidateFuncn(string Month)
        {
           if(Month== "January")
            {
                MonthInNum= 1;
            }
           else if(Month== "February")
            {
                MonthInNum= 2;
            }
            else if (Month == "March")
            {
                MonthInNum = 3;
            }
            else if (Month == "April")
            {
                MonthInNum = 4;
            }
            else if (Month == "May")
            {
                MonthInNum = 5;
            }
            else if (Month == "June")
            {
                MonthInNum = 6;
            }
            else if (Month == "July")
            {
                MonthInNum = 7;
            }
            else if (Month == "August")
            {
                MonthInNum = 8;
            }
            else if (Month == "September")
            {
                MonthInNum = 9;
            }
            else if (Month == "October")
            {
                MonthInNum = 10;
            }
            else if (Month == "November")
            {
                MonthInNum = 11;
            }
            else if (Month == "December")
            {
                MonthInNum = 12;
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
            try
            {
                if (MonthInNum != 0 && Year != null)
                {
                    string Url = BaseLink + "/api/EmpUtility/CheckSalaryLock?Month=" + MonthInNum + "&EmpId=" + EmpId + "&Year=" + Year;
                    var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    var x = data.ToArray();
                    if (x.Count() > 0)
                    {
                        await Navigation.PushAsync(new PaySlipGridForm(CompId, PlantId, EmpId, Year, MonthInNum, GroupId, EmpName, BaseLink));
                    }
                    else
                    {

                        string HiEmoji = new Emoji(0x1F917).ToString();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Hello " + HiEmoji, "Salary Not Locked Yet ...", "OK");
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
    }
}