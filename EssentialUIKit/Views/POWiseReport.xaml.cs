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
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class POWiseReport : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, StatusId, Status, ShiftId, productionLevel, UserInfo, EmpId, time, ip, Customer, CustomerId, PO;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date;
        public POWiseReport()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            callPoStatus();
            callCustomer();
            callPo();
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

        async void callPoStatus()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetProductionStatus";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                StatusPicker.DataSource = data;
                StatusPicker.DisplayMemberPath = "Name";
                StatusPicker.SelectionChanged += StatusPicker_item_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void StatusPicker_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            PO = "";
            IDPicker.Text = "";
            var selected = (Default2)StatusPicker.SelectedItem;
            StatusId = selected.Value;
            Status = selected.Name;
            callPoStatusWise(StatusId);
        }

        async void callCustomer()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetCustomerName";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                customerpicker.DataSource = data;
                customerpicker.DisplayMemberPath = "Name";
                customerpicker.Margin = new Thickness(8, 3, 0, -3);
                customerpicker.SelectionChanged += customerpicker_select;
                customerpicker.HeightRequest = 40;
                customerpicker.TextSize = 16;
                customerpicker.ShowBorder = true;
                customerpicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void customerpicker_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)customerpicker.SelectedItem;
            CustomerId = selected.Value;
            Customer = selected.Name;
        }

        async void callPoStatusWise(string id)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetPoStatusWiseNew?StatusId=" + id;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                IDPicker.DataSource = data;
                IDPicker.DisplayMemberPath = "Name";
                IDPicker.Margin = new Thickness(8, 3, 0, -3);
                IDPicker.SelectionChanged += IDPicker_select;
                IDPicker.HeightRequest = 40;
                IDPicker.TextSize = 16;
                IDPicker.ShowBorder = true;
                IDPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }
        private void IDPicker_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)IDPicker.SelectedItem;
            PO = selected.Name;
        }

        async void callPo()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetPoStatusWise";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                IDPicker.DataSource = data;
                IDPicker.DisplayMemberPath = "Name";
                IDPicker.Margin = new Thickness(8, 3, 0, -3);
                IDPicker.SelectionChanged += IDPicker_select1;
                IDPicker.HeightRequest = 40;
                IDPicker.TextSize = 16;
                IDPicker.ShowBorder = true;
                IDPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void IDPicker_select1(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)IDPicker.SelectedItem;
            PO = selected.Name;
        }
        private async void ShowPo(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (PO != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        string Url = BaseLink + "/api/DetentionAPI/GetPoWisereport?POId=" + PO + "&POStatusId=" + StatusId + "&CustomerId=" + CustomerId;
                        var result = await client.GetStringAsync(Url);
                        var ResultList = JsonConvert.DeserializeObject<List<POWise>>(result);
                        dataGrid.ItemsSource = ResultList;
                        dataGrid.IsVisible = true;
                        callDates(Url);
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
        async void callDates(string urlreceive)
        {
            string url = urlreceive;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<POWise>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].ProcessIndex == "1")
                        {
                            startdate.Text = x[i].POStartDate;
                            enddate.Text = x[i].POCompletionDate;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }

        }
    }
}