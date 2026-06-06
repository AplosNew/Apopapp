using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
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
    public partial class OutVerification : ContentPage, IBarcodeInterface
    {
        private ObservableCollection<EmpOTInfo> empInfo;
        public ObservableCollection<EmpOTInfo> EmpInfoCollection
        {
            get { return empInfo; }
            set { this.empInfo = value; }
        }
        string Date, BaseLink,OT, Api = "/api/ManualAttndFromApp/", UserId, PlntId;
        decimal apd = 1;
        public SQLiteConnection conn;
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();
        List<AttendanceProcessNewProcess> data = new List<AttendanceProcessNewProcess>();

        public OutVerification()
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
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            Function();
         
        }

        async void Function()
        {
            try
            {
                Date = DateTime.Now.ToString("yyyy-MM-dd");
                DateEntry.Date = DateTime.Now;
                string Url = BaseLink +Api+ "GetOTConfig";
                string json = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetStringAsync();
                json = JsonConvert.DeserializeObject<string>(json);
                MyClass model = JsonConvert.DeserializeObject<MyClass>(json);
                if (model != null)
                {      
                    var y = model.BackDays;
                    var z = model.FutureDays; 
                    DateEntry.MinimumDate = DateTime.Now.AddDays(-y);
                    DateEntry.MaximumDate = DateTime.Now.AddDays(z);
                }
                OTEntry.SelectionChanged += OT_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void OT_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = OTEntry.SelectedItem;
            var Otx = Convert.ToDecimal(selected.ToString());
            OT = (Otx*60).ToString();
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
            CompareDates();
        }

        void CompareDates()
        {            
            int result = DateTime.Compare(Convert.ToDateTime(Date), Convert.ToDateTime(DateTime.Now.ToShortDateString()));
            if (result > 0)
            {
                apd = 0;
            }
            else
            {
                apd = 1;
            }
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
               
                //HandleResult(result);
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
            sub.IsVisible = true;
            dataGrid.IsVisible = true;
            otlbl.IsVisible = true;
            otborder.IsVisible = true;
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
                        ad.InOutParam = "Out";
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
                        adx.InOutParam = "Out";
                        adx.PlantID = PlntId;
                        adx.AddedFromIP = Ip.ToString();
                        adx.EmpSystemID = empsystemId;
                        data.Add(adx);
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

        private void UploadOTEntry()
        {
            if (OT != null)
            {
                if (apd == 0)
                {
                    for (int j = 0; j < DataToSave.Count(); j++)
                    {
                        DataToSave[j].OThour = OT;
                    }
                }
                else
                {
                    for (int j = 0; j < data.Count(); j++)
                    {
                        data[j].ManualOt = OT;
                    }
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
                    if (string.IsNullOrEmpty(Date) == false)
                    {
                        UploadOTEntry();
                        if (apd == 0)
                        {
                            string url = BaseLink + Api + "Create";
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
                                otlbl.IsVisible = false;
                                otborder.IsVisible = false;
                                OT = "";
                                var y = DataToSave.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + y.ToString() + " Records Successfully !!", "OK");
                                });
                                DataToSave.Clear();
                                empInfo.Clear();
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
                        else if (apd == 1)
                        {
                            string urlx = BaseLink + Api + "SaveOT";
                            sub.IsVisible = false;
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await clientx.PostAsync(urlx, contentx);
                            var resultx = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(resultx);
                            if (MasterId.ToString() == "true")
                            {                              
                                dataGrid.IsVisible = false;
                                otlbl.IsVisible = false;
                                otborder.IsVisible = false;
                                OT = "";
                                var x = data.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved "+x.ToString()+" Records Successfully !!", "OK");
                                });
                                data.Clear();
                                empInfo.Clear();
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
        public void ReadBarcodeFunc(string Param)
        {
            LoadData(Param);
        }

    }
} 