using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ExpectedVisiterForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid,Date,Type,Category, ToMeet = "208468";
        string Remarks,Purpose, VisitorName;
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
            
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            PurpEntry.TextChanged += Purp_Change;
            RemarksEntry.TextChanged += Remarks_Change;
            VisitorNameEntry.TextChanged += Visitor_Name_Change;
            VisitorTypePicker.SelectionChanged += Type_select;
            VisitorCategoryPicker.SelectionChanged += Category_select;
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
            ToMeet = "208468";
            emp.ToMeet = ToMeet;
            emp.Purpose = Purpose;
            emp.Remarks = Remarks;
            emp.VisitorCategory = Category;
            emp.VisitorType = Type;
            emp.VisitorName = VisitorName;
            emp.CardNo = DBNull.Value.ToString();
            emp.NoOfPerson = 1;
            emp.MobileNo = DBNull.Value.ToString();
            emp.param = "Future";
            emp.ExpectedDate = Date;
            string Time= Date + " " +ExpectedTimeEntry.Time.ToString(@"hh\:mm");
            emp.ExpectedTime = Time;
            DataToSave.Add(emp);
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

                        if (MasterId != null)
                        {
                            DataToSave.Clear();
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