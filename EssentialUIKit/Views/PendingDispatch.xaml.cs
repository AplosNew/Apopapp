using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net;
using Syncfusion.XForms.Buttons;
using System.Text.RegularExpressions;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PendingDispatch : ContentPage
    {
        public SQLiteConnection conn;
        public string ip, PlantId, BaseLink, Userid, sysadmin, EmpId;
        string CustomerId;
        List<PendingDispatchGet> DataToSave = new List<PendingDispatchGet>();
        public PendingDispatch()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            // Date = DateTime.Now.ToString("yyyy-MMM-dd");
            // date.Text = Date;


            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallMoCustomer();
            POlist.GridDoubleTapped += ChildData_selectedChange;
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

        async void CallMoCustomer()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetMoCustomer";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                CustomerPicker.DataSource = data;
                CustomerPicker.DisplayMemberPath = "Name";
                CustomerPicker.Margin = new Thickness(8, 3, 0, -3);
                CustomerPicker.SelectionChanged += Assigned_select;
                CustomerPicker.HeightRequest = 40;
                CustomerPicker.TextSize = 16;
                CustomerPicker.ShowBorder = true;
                CustomerPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Assigned_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)CustomerPicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            CustomerId = Id;
            
        }

        async void CallSOData(string CustomerId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetSODetail?CustomerId=" + CustomerId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<SocreationGet>>(result);
                Chekinglist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void Go_clicked(object sender, EventArgs e)
        {
            Inputfield.IsVisible = false;
            GridField.IsVisible = true;
            CallSOData(CustomerId);
        }
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {

            // var PCode = e.AddedItems[0];
            try
            {

                SocreationGet row = (SocreationGet)Chekinglist.SelectedItem;
                if (row != null)
                {
                    if (row.SalesOrderNumber != null)
                    {
                        Chekinglist.IsVisible = false;
                        POlist.IsVisible = true;
                        callPOData(row.SalesOrderNumber);
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "There is no OrderControl for this Saleorder!!", "OK");
                        });
                    }
                }
                else
                {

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
        async void callPOData(string SOId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetPODetail?SOId=" + SOId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<SocreationGet>>(result);
                POlist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ChildData_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {

            // var PCode = e.AddedItems[0];
            try
            {

                SocreationGet row = (SocreationGet)POlist.SelectedItem;
                if (row != null)
                {
                    POlist.SelectionChanged += DataGridS_selectedChange;
                    // await Navigation.PushAsync(new QualityActionUpdate(row.ParameterId));
                }
                else
                {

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
        private void DataGridS_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                SocreationGet row = (SocreationGet)POlist.SelectedItem;
                if (row != null)
                {
                    if (row.Qty != "")
                    {
                        POlist.Refresh();
                        var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
                        string UserIds = IDS.SingleOrDefault();
                        var scan = new PendingDispatchGet();
                        scan.Remarks = row.Remarks;
                        scan.Quantity = row.Qty;
                        scan.SOId = row.SalesOrderNumber;
                        scan.POId = row.PONo;
                        scan.LOTNO = row.LotNo;
                        scan.AddedBy = UserIds;
                        DataToSave.Clear();
                        DataToSave.Add(scan);
                        
                    }
                }
                else
                {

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

        private void Save_clicked(object sender, EventArgs e)
        {
            CallChildSave();
        }

        async void CallChildSave()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0)
                    {
                        string urlx = BaseLink + "/api/DetentionAPI/PostPendingDispatchSave";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Regex.IsMatch(Md.ToString(), @"^[0-9]+$"))
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Submit Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new PendingDispatch());
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", Md.ToString(), "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Add Data !! ", "OK");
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
        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new Transection());
            });
            return true;
        }
    }
}