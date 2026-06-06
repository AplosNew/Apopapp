using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TransportInVerification : ContentPage, IBarcodeInterface
    {
        private ObservableCollection<EmpOTInfo> empInfo;
        public ObservableCollection<EmpOTInfo> EmpInfoCollection
        {
            get { return empInfo; }
            set { this.empInfo = value; }
        }
        string Date, BaseLink, OT, Api = "/api/ManualAttndFromApp/", UserId, GpId, CId, PlntId, Bcode;
        string BudgetId, NewDep, NewDesg;
        decimal apd = 0;
        public SQLiteConnection conn;
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();
        List<AttendanceProcessNewProcess> data = new List<AttendanceProcessNewProcess>();

        public TransportInVerification()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            empInfo = new ObservableCollection<EmpOTInfo>();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            Date = DateTime.Now.ToString("yyyy-MM-dd");
            // Function();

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

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");

        }



        private void Scanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (App.MainFunction != null)
                {
                    App.MainFunction.Invoke((IBarcodeInterface)this);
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

        private async void Scan_Clicked(object sender, EventArgs e)
        {
            try
            {
                var options = new MobileBarcodeScanningOptions();
                options.PossibleFormats = new List<ZXing.BarcodeFormat>() {
                ZXing.BarcodeFormat.QR_CODE
               };
                options.TryInverted = false;
                options.DisableAutofocus = false;
                options.AutoRotate = false;

                var scanner = new MobileBarcodeScanner();

                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                scanner.AutoFocus();

                //This will start scanning
                ZXing.Result result = await scanner.Scan(options);

                //Show the result returned.              
                if (result != null)
                {
                    string datax = result.Text;
                    LoadData(datax);

                }
                else
                {
                    await DisplayAlert("", "No Barcode !!", "Ok");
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

        async void Cameraopen()
        {
            try
            {
                var options = new MobileBarcodeScanningOptions();
                options.PossibleFormats = new List<ZXing.BarcodeFormat>() {
                ZXing.BarcodeFormat.QR_CODE
               };
                options.TryInverted = false;
                options.DisableAutofocus = false;
                options.AutoRotate = false;

                var scanner = new MobileBarcodeScanner();

                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                scanner.AutoFocus();

                //This will start scanning
                ZXing.Result result = await scanner.Scan(options);

                //Show the result returned.              
                if (result != null)
                {
                    string datax = result.Text;
                    LoadData(datax);

                }
                else
                {
                    await DisplayAlert("", "No Barcode !!", "Ok");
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

        async void LoadData(string datax)
        {
            try
            {
                // sub.IsVisible = true;
                dataGrid.IsVisible = true;
                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();

                string Url = BaseLink + "/api/DetentionAPI/GetActiveEmployee?EmpSysId=" + empsystemId;
                var dataxz = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (dataxz.Count > 0)
                {
                    var x = dataxz.ToArray();
                    if (x[0].Value == "Active")
                    {
                        string Urlx = BaseLink + "/api/DetentionAPI/GetTransportEmployee?EmpSysId=" + empsystemId;
                        var dataxzx = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                        if (dataxzx.Count > 0)
                        {
                            var y = dataxzx.ToArray();
                            if (y[0].Value == "Transport")
                            {
                                empInfo.Add(new EmpOTInfo(EmpCode, Name));
                                dataGrid.ItemsSource = EmpInfoCollection;
                                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                                if (Ip != null)
                                {
                                    Ip.ToString();
                                }

                                if (apd == 0)
                                {
                                    var ad = new PhysicalVerifyModel();
                                    ad.AddedBy = UserId;
                                    ad.InOutParam = "In";
                                    ad.EmpSystemId = empsystemId;
                                    ad.AddedFromIP = Ip.ToString();
                                    ad.WorkDate = Date;
                                    DataToSave.Add(ad);
                                    Savedatas();
                                }
                                else
                                {
                                    var adx = new AttendanceProcessNewProcess();
                                    adx.AddedBy = UserId;
                                    adx.WorkDate = Date;
                                    adx.InOutParam = "In";
                                    adx.AddedFromIP = Ip.ToString();
                                    adx.PlantID = PlntId;
                                    adx.EmpSystemID = empsystemId;
                                    data.Add(adx);
                                    Savedatas();
                                }
                            }
                            else
                            {
                                string emoj = "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌";

                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert(emoj, EmpCode + " " + Name + " is Non Transport Employee", "ok");
                                });
                            }
                        }

                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Success", EmpCode + " " + Name + " this employee is Separated", "ok");
                        });
                    }


                    //GetUpdatedAvailQty();
                }


            }
            catch (Exception)
            {

            }

        }

        async void ScannerLoadData(string datax)
        {
            try
            {
                sub.IsVisible = true;
                dataGrid.IsVisible = true;
                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();

                string Url = BaseLink + "/api/DetentionAPI/GetActiveEmployee?EmpSysId=" + empsystemId;
                var dataxz = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (dataxz.Count > 0)
                {
                    var x = dataxz.ToArray();
                    if (x[0].Value == "Active")
                    {
                        string Urlx = BaseLink + "/api/DetentionAPI/GetTransportEmployee?EmpSysId=" + empsystemId;
                        var dataxzx = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                        if (dataxzx.Count > 0)
                        {
                            var y = dataxzx.ToArray();
                            if (y[0].Value == "Transport")
                            {
                                empInfo.Add(new EmpOTInfo(EmpCode, Name));
                                dataGrid.ItemsSource = EmpInfoCollection;
                                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                                if (Ip != null)
                                {
                                    Ip.ToString();
                                }

                                if (apd == 0)
                                {
                                    var ad = new PhysicalVerifyModel();
                                    ad.AddedBy = UserId;
                                    ad.InOutParam = "In";
                                    ad.EmpSystemId = empsystemId;
                                    ad.AddedFromIP = Ip.ToString();
                                    ad.WorkDate = Date;
                                    DataToSave.Add(ad);
                                }
                                else
                                {
                                    var adx = new AttendanceProcessNewProcess();
                                    adx.AddedBy = UserId;
                                    adx.WorkDate = Date;
                                    adx.InOutParam = "In";
                                    adx.AddedFromIP = Ip.ToString();
                                    adx.PlantID = PlntId;
                                    adx.EmpSystemID = empsystemId;
                                    data.Add(adx);
                                }
                            }
                            else
                            {
                                string emoj = "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌" + "❌";

                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert(emoj, EmpCode + " " + Name + " is Non Transport Employee", "ok");
                                });
                            }
                        }

                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Success", EmpCode + " " + Name + " this employee is Separated", "ok");
                        });
                    }


                    //GetUpdatedAvailQty();
                }


            }
            catch (Exception)
            {

            }

        }


        async void Savedatas()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Date != null)
                    {

                        if (apd == 0)
                        {
                            string url = BaseLink + Api + "BusVerificationFuture";
                            sub.IsVisible = false;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);
                            if (MasterId.ToString() == "true")
                            {

                                dataGrid.IsVisible = false;
                                
                                DataToSave.Clear();
                                empInfo.Clear();
                                Cameraopen();

                            }
                            else
                            {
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
        }


        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Date != null)
                    {

                        if (apd == 0)
                        {
                            string url = BaseLink + Api + "BusVerificationFuture";
                            sub.IsVisible = false;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);
                            if (MasterId.ToString() == "true")
                            {

                                dataGrid.IsVisible = false;
                                var y = DataToSave.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + y.ToString() + " Records Successfully !!", "OK");

                                });
                                DataToSave.Clear();
                                empInfo.Clear();
                                await Navigation.PushAsync(new TransportInVerification());

                            }
                            else
                            {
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
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new TransportInOutSelectionPage());

            });
            return true;
        }

        public void ReadBarcodeFunc(string Param)
        {
            ScannerLoadData(Param);
        }
    }
}