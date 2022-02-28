using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GateNewEntryForm : ContentPage
    {
        public SQLiteConnection conn;
        decimal breakcounter=1;
        string BaseLink, Userid, Type, Category, GroupId, EmpCode, ToMeet,Location;
        string Remarks, Purpose, VisitorName,VehicleNo,CardNo="",NoOfPerson = "0", MobileNo = "0";
        List<VisitorModel> DataToSave = new List<VisitorModel>();

        public GateNewEntryForm()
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

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = valuey.SingleOrDefault();

            PurpEntry.TextChanged += Purp_Change;
            RemarksEntry.TextChanged += Remarks_Change;
            VisitorNameEntry.TextChanged += Visitor_Name_Change;
            VisitorTypePicker.SelectionChanged += Type_select;
            VisitorCategoryPicker.SelectionChanged += Category_select;
            CardNoEntry.TextChanged += CardNo_Change;
            PersonNoEntry.TextChanged += PersonNo_Change;
            MobileNoEntry.TextChanged += MobileNo_Change;
            VisitorLocEntry.TextChanged += Loc_Change;
            VehicleNoEntry.TextChanged += VehicleNo_Change;
            callEmpName();
        }

        #region Text Fields
        void Purp_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Purpose = newText;
        }
        void Loc_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Location = newText;
        }
        void VehicleNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            VehicleNo = newText;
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

        void MobileNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            MobileNo = newText;
        }

        void ValidateMobileNo(string MobileNo)
        {
                breakcounter = 0;
                string Count = MobileNo.Length.ToString();
                if (Count != "10")
                {
                    string HiEmoji = new Emoji(0x1F917).ToString();
                    breakcounter = 1;
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Hello "+HiEmoji, "Please Enter 10 digit Valid Mobile Number ... ", "OK");
                    });
                }            
        }
        void PersonNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            NoOfPerson = newText;
        }
        void CardNo_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            CardNo = newText;
        }

        #endregion

        #region Dropdowns 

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
            emp.AddedBy = Userid;
            emp.ToMeet = ToMeet;
            emp.Purpose = Purpose;
            emp.Remarks = Remarks;
            emp.VisitorCategory = Category;
            emp.VisitorType = Type;
            emp.VisitorName = VisitorName;
            emp.VisitorLocation = Location;
            emp.VehicleNo = VehicleNo;
            emp.CardNo = CardNo;
            emp.NoOfPerson = NoOfPerson;
            emp.MobileNo = MobileNo;
            emp.param = "In";
            DataToSave.Add(emp);
        }

        async void callEmpName()
        {
            try
            {
                string url = BaseLink + "/api/QMSInspection/LoadAllResPersonDetailsForSelection?CompanyGroupId=" + GroupId + "";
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
                    string Desgn = "", Dep = "";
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
                    if (Location!=null && Purpose != null && Type != null && Category != null && CardNo!=""
                        && VisitorName != null && ToMeet != null && NoOfPerson!="0" && MobileNo !="0")
                    {
                        ValidateMobileNo(MobileNo);
                        if (breakcounter == 0)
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
                                await Navigation.PushAsync(new GateInOutSelectionPage());
                            }
                            else
                            {
                                DataToSave.Clear();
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