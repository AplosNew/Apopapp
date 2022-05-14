using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    public partial class EmployeeFeedbackForm : ContentPage
    {
        string BaseLink, GpId, CId, PlntId, EmpId = "";
        string Action = "", UserName, Remarks, SelectedDate, ReasonId = "";
        List<EmployeeFeedBackModel> DataToSave = new List<EmployeeFeedBackModel>();
        string URL = "/api/EmployeeData/";
        public SQLiteConnection conn;

        public EmployeeFeedbackForm()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            DateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            DateEntry.MaximumDate = DateTime.Now;
           
            SelectedDate = DateTime.Now.ToString("yyyy-MM-dd");
            conn = DependencyService.Get<Isqlite>().GetConnection();
            
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var Info = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserName = Info.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Lbl.Text = IDz.SingleOrDefault();
           
            PageLoad();
        }

        void PageLoad()
        {
            ActionPicker.SelectionChanged += Action_select;
            RemarksEntry.TextChanged += remarks_change;
            callEmpCode();
            CallReason();
        }
        async void CallReason()
        {
            try
            {
                string Urlx = BaseLink + URL + "GetReasoningMaster";
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ReasonPicker.DataSource = data;
                ReasonPicker.DisplayMemberPath = "Text";
                ReasonPicker.SelectionChanged += Reason_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Reason_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ReasonPicker.SelectedItem;
            ReasonId = selected.Value;
        }

        private void Action_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = ActionPicker.SelectedItem;
            Action = selected.ToString();
        }

        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            SelectedDate = e.OldDate.ToString("yyyy-MM-dd");
            SelectedDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        void remarks_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        async void callEmpCode()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId;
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
            EmpId = selected.Value;
            NameEntry.Text = selected.Text;
            MobileNoEntry.Text = selected.CellPhnNo;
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

        private void LoadModel()
        {
            var _feedback = new EmployeeFeedBackModel();
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            if (Ip != null)
            {
                Ip.ToString();
            }
            _feedback.AddedFromIP = Ip.ToString();
            _feedback.AddedBy = UserName;
            _feedback.EmpSystemId = EmpId;
            _feedback.Action = Action;
            _feedback.Remarks = Remarks;
            _feedback.Date = SelectedDate;
            _feedback.ReasoningId = ReasonId;
            DataToSave.Add(_feedback);
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            try
            {
                var current = Connectivity.NetworkAccess;
                if (current == NetworkAccess.Internet)
                {
                    if (ReasonId != "" && Action != "" && EmpId != "")
                    {
                        LoadModel();
                        string url = BaseLink + URL+ "SaveEmployeeFeedback";

                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);

                        var result = await response.Content.ReadAsStringAsync();

                        var MasterId = JsonConvert.DeserializeObject(result);

                        if (MasterId.ToString().Contains("EF"))
                        {
                            string HiEmoji = new Emoji(0x1F917).ToString();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Hello " + HiEmoji, "Saved Successfully ...", "OK");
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