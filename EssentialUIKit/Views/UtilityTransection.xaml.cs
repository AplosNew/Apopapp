using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.SfDataGrid.XForms;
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
using ZXing.Mobile;


namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UtilityTransection : ContentPage
    {
        public SQLiteConnection conn;
        string Date, BaseLink, UserId, GpId, CId, PlntId, Bcode, Reading;
        decimal MultiplyFact, LastRead, Qty, ReadingCheck;
        string EmployeeSysId, UtilityMasterId, Remarks, lastdate, Quality, LastReading , UomId,InputSoucerId ;
        List<UtilityMasterGet> DataToSave = new List<UtilityMasterGet>();
        public UtilityTransection()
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
            UserId = valuex.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            PlntId = IDy.SingleOrDefault();
            PlantLbl.Text = PlntId;
            DateEntry.Date = DateTime.Now.AddDays(-1);
            CallUtilityList();
            ReadingEntry.TextChanged += ReadingEntry_Change;
            RemarksEntry.TextChanged += RemeksEntry_Change;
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
        async void CallUtilityList()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetUtilityMasterList";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                UtilityMasters.DataSource = data;
                UtilityMasters.DisplayMemberPath = "Name";
                UtilityMasters.Margin = new Thickness(8, 3, 0, -3);
                UtilityMasters.SelectionChanged += Assigned_select;
                UtilityMasters.HeightRequest = 40;
                UtilityMasters.TextSize = 16;
                UtilityMasters.ShowBorder = true;
                UtilityMasters.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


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
            var selected = (Default2)UtilityMasters.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            CallUtilityDetail(Id);
        }
        private async void Scan_Clicked(object sender, EventArgs e)
        {
            UtilityMasters.Text = null;
            UtilityMasterId = null;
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
                    UtilityMasters.IsEnabled = false;
                    // check utility master is active or not 
                    string url = BaseLink + "/api/DetentionAPI/GetUtilityMasterList";
                    try
                    {
                        var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                        if (data != null)
                        {
                            var x = data.ToArray();
                            for (int i = 0; i < x.Count(); i++)
                            {
                                if (x[i].Value == datax)
                                {
                                    CallUtilityDetail(datax);
                                    UtilityMasterId = datax;
                                }

                            }
                            if(UtilityMasterId == null || UtilityMasterId == "")
                            {
                                await DisplayAlert("Alert", "Device Inactive Please Contact IT Department", "ok");
                            }

                        }
                        // callPopAlert();
                    }
                    catch (Exception ex)
                    {
                        await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
                    }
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
        async void CallUtilityDetail(string UtilityMaster)
        {
            try
            {
                var currentVersion = VersionTracking.CurrentVersion;

                string url = BaseLink + "/api/DetentionAPI/GetUtilityTransectionDetail?UtilityMasterId=" + UtilityMaster;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<UtilityMasterGet>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].LastReading;
                    var z = x[0].LastReadingDate;
                    var w = x[0].MultiplyingFactor;
                    var a = x[0].UtilityMaster;
                    UomId = x[0].UoMId;
                    InputSoucerId = x[0].InputSourceId;
                    UtilityMasterId = UtilityMaster;
                    MultiplyFact = Convert.ToDecimal(w);
                    LastRead = Convert.ToDecimal(y);
                    UtilityMasters.Text = a;
                    LastReadingEntry.Text = y;
                    LastReading = y;
                    LastReadingDateTimeEntry.Text = z;
                    lastdate = z;
                    MultiplyFactorEntry.Text = w;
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
        void ReadingEntry_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Reading = newText;
            decimal values = Convert.ToDecimal(Reading) - LastRead;
            ReadingCheck = Convert.ToDecimal(Reading) - LastRead;
            Qty = Convert.ToDecimal(Reading) - LastRead;
            QuantityEntry.Text = Convert.ToString(Convert.ToDecimal(Reading) - LastRead);
            Quality = Convert.ToString(Convert.ToDecimal(Reading) - LastRead);
            CalculateValueEntry.Text = Convert.ToString(values * MultiplyFact);
        }
        void RemeksEntry_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        void LoadData()
        {
            if (Reading != null && UtilityMasterId != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
                    string EmpId = valuex.SingleOrDefault();
                    var scan = new UtilityMasterGet();
                    scan.Date = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd") + " 00:00:00.000";
                    scan.UtilityMasterId = UtilityMasterId;
                    scan.Reading = Reading;
                    scan.Quantity = Quality;
                    scan.LastReading = LastReading;
                    scan.LastReadingDate = lastdate;
                    scan.LastReadingTime = lastdate;
                    scan.MultiplyingFactor = MultiplyFact.ToString();
                    scan.Remarks = Remarks;
                    scan.UoMId = UomId;
                    scan.InputSourceId = InputSoucerId;

                    scan.AddedBy = EmpId;
                    scan.AddedFromIP = ip;
                    DataToSave.Add(scan);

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
        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Reading != null && UtilityMasterId != null)
                    {
                        if (Qty >= 0)
                        {
                            LoadData();
                            string urlx = BaseLink + "/api/DetentionAPI/PostUtilityTransection";
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Md = JsonConvert.DeserializeObject(resultx);
                            if (Convert.ToInt32(Md) > 0)
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved Successfully !!", "OK");
                                });
                                await Navigation.PushAsync(new UtilityTransection());
                                submit.IsEnabled = true;
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Quantity Cannot be Nagative", "OK");
                                submit.IsEnabled = true;
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            submit.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        submit.IsEnabled = true;
                    });
                }
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    submit.IsEnabled = true;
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