using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]

    public partial class VehicleApprove : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink, GroupId, EmpType, CompId, PlantId, Appried;
        List<VehicleApproveList> DataToSave = new List<VehicleApproveList>();
        List<Vehicles> UpdateDataToSave = new List<Vehicles>();
        List<Vehicles> UpdateDataToSave2 = new List<Vehicles>();
        public VehicleApprove()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = value.SingleOrDefault();

            // leaveapprovalInfo = new ObservableCollection<DataGridLeaveApproval>();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallApproveList(EmpId);
            dataGrid.SelectionChanged += DataGrid_selectedChange;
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

        async void CallApproveList(string EmpSysId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleApprove?EmpSystemId=" + EmpSysId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<VehicleOutin>>(result);
                dataGrid.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }



        private async void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                VehicleOutin row = (VehicleOutin)dataGrid.SelectedItem;
                if (row != null)
                {
                    string Message = "Are You Sure want To!!";

                    string action = await DisplayActionSheet(Message, "Approve", "Reject");
                    if (action == "Approve")
                    {
                        UpdateLoadData( row.MasterId);
                        string urlx = BaseLink + "/api/DetentionAPI/PostUpdateVehicleApprove?VehicleId=" + row.MasterId;
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(UpdateDataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsexx = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsexx.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Convert.ToInt32(Md) > 0)
                        {
                            UpdateDataToSave.Clear();

                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Approved Successfully !!", "OK");
                            });
                            CallApproveList(EmpId);
                        }
                    }

                    if (action == "Reject")
                    {
                        UpdateLoadData2(row.MasterId);
                        string urlz = BaseLink + "/api/DetentionAPI/PostUpdateVehicleReject?VehicleId=" + row.MasterId;
                        var clientz = new HttpClient();
                        clientz.BaseAddress = new Uri(urlz);
                        clientz.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentz = new StringContent(JsonConvert.SerializeObject(UpdateDataToSave2), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsexz = await clientz.PostAsync(urlz, contentz);
                        var resultz = await responsexz.Content.ReadAsStringAsync();
                        var Md3 = JsonConvert.DeserializeObject(resultz);
                        if (Convert.ToInt32(Md3) > 0)
                        {
                            UpdateDataToSave2.Clear();

                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Reject Successfully !!", "OK");
                            });
                            CallApproveList(EmpId);
                        }
                    }

                    else
                    {
                        return;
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
        #region commt
        /*  void LoadData(string Fromtime, string totime)
          {
              try
              {
                  var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                  string ip = IpAddress.ToString();
                  var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                  string UserId = valuex.SingleOrDefault();
                  var ad = new VehicleApproveList();
                  ad.FromDate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00.000");
                  ad.ToDate = DateTime.Now.ToString("yyyy-MM-dd 00:00:00.000");
                  ad.FromTime = DateTime.Now.ToString("yyyy-MM-dd 00:00:00.000");
                  ad.ToTime = DateTime.Now.ToString("yyyy-MM-dd 00:00:00.000");
                  ad.AddedBy = UserId;
                  ad.AddedFromIP = ip;
                  DataToSave.Add(ad);

              }
              catch (Exception ex)
              {
                  Device.BeginInvokeOnMainThread(() =>
                  {
                      DisplayAlert("Alert", ex.Message, "OK");
                  });
              }

          }*/

        #endregion commt
        void UpdateLoadData(string Id)
        {

            try
            {
                var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                string ip = IpAddress.ToString();
                var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserId = valuex.SingleOrDefault();
                var scan = new Vehicles();
                scan.Id = Id;
                scan.UpdatedBy = UserId;
                UpdateDataToSave.Add(scan);

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }


        }

        void UpdateLoadData2(string Id)
        {

            try
            {
                var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                string ip = IpAddress.ToString();
                var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserId = valuex.SingleOrDefault();
                var scan = new Vehicles();
                scan.UpdatedBy = UserId;
                UpdateDataToSave2.Add(scan);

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