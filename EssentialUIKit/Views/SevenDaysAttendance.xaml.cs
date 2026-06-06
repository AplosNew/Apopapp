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
    public partial class SevenDaysAttendance : ContentPage
    {

        public SQLiteConnection conn;
        List<Plantcontrol> DataToSave = new List<Plantcontrol>();
        string Date, BaseLink, OT, Api = "/api/ManualAttndFromApp/", UserId, GpId, CId, PlntId, Bcode;
        public SevenDaysAttendance()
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

            this.dataGrid1.QueryCellStyle += DataGrid_QueryCellStyle;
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

        private async void InScan_Clicked(object sender, EventArgs e)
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
                    callLastEntryOut(datax);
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

        async void callLastEntryOut(string datax)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();

                    string url11 = BaseLink + "/api/DetentionAPI/GetLastOut?EmpSysId=" + empsystemId;
                    var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Plantcontrol>>();
                    if(data11.Count > 0)
                    {
                        var x = data11.ToArray();
                        if (x[0].InandOut == "OUT")
                        {
                            submitData(datax);
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "This Employee Is Not 'OUT' !!", "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "This Employee Card Is Not Scan !!", "OK");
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

        private async void OutScan_Clicked(object sender, EventArgs e)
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
                    callLastEntryIn(datax);
                    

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

        async void callLastEntryIn(string datax)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();

                    string url11 = BaseLink + "/api/DetentionAPI/GetLastOut?EmpSysId=" + empsystemId;
                    var data11 = await url11.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Plantcontrol>>();
                    if (data11.Count > 0)
                    {
                        var x = data11.ToArray();
                        if (x[0].InandOut == "IN")
                        {
                            submitData2(datax);
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "This Employee Is Not 'IN' !!", "OK");
                            });
                        }
                    }
                    else
                    {
                        submitData2(datax);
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

        void LoadData(string datax)
        {
            try
            {
                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();
                CallEmpinformation(EmpCode);
                CallSavendaysAttendance(empsystemId);
            }
            catch (Exception)
            {

            }

        }

        async void CallEmpinformation(string EmpCode)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetEmpInformation?Empcode=" + EmpCode;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<EmpInformation>>(result);
                    dataGrid.ItemsSource = ResultList;
                    dataGrid.IsVisible = true;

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

        async void CallSavendaysAttendance(string EmpCode)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetSevenDaysAttendance?Empcode=" + EmpCode;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<SevenDaysAttdn>>(result);
                    dataGrid1.ItemsSource = ResultList;
                    dataGrid1.IsVisible = true;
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


      


        async void submitData(string datax)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    if (Ip != null)
                    {
                        Ip.ToString();
                    }
                    var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var emp = new Plantcontrol();
                    emp.EmployeeCode = empsystemId;
                    emp.Date = DateTime.Now.ToString("dd-MM-yyyy");
                    emp.Time = DateTime.Now.ToString("HH:mm:ss");
                    emp.InandOut = "IN";
                    emp.AddedFromIP = Ip.ToString();
                    emp.AddedBy = UserId;

                    DataToSave.Add(emp);

                    string url = BaseLink + "/api/DetentionAPI/PostPlantinoutcontrl";

                    var client = new HttpClient();
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                    StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    var result = await response.Content.ReadAsStringAsync();
                    var MasterId = JsonConvert.DeserializeObject(result);

                    if (Convert.ToInt32(MasterId) > 0)
                    {
                        DataToSave.Clear();
                        LoadData(datax);
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Data is Not Saved!!", "OK");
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

        async void submitData2(string datax)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    if (Ip != null)
                    {
                        Ip.ToString();
                    }
                    var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var emp = new Plantcontrol();
                    emp.EmployeeCode = empsystemId;
                    emp.Date = DateTime.Now.ToString("dd-MM-yyyy");
                    emp.Time = DateTime.Now.ToString("HH:mm:ss");
                    emp.InandOut = "OUT";
                    emp.AddedFromIP = Ip.ToString();
                    emp.AddedBy = UserId;

                    DataToSave.Add(emp);

                    string url = BaseLink + "/api/DetentionAPI/PostPlantinoutcontrl";

                    var client = new HttpClient();
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                    StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(url, content);
                    var result = await response.Content.ReadAsStringAsync();
                    var MasterId = JsonConvert.DeserializeObject(result);

                    if (Convert.ToInt32(MasterId) > 0)
                    {
                        DataToSave.Clear();
                        LoadData(datax);
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Data is Not Saved!!", "OK");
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

        private void DataGrid_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
        {
            if (e.CellValue.ToString() == "P")
            {
                e.Style.BackgroundColor = Color.LightGreen;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "A")
            {
                e.Style.BackgroundColor = Color.OrangeRed;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "HDP")
            {
                e.Style.BackgroundColor = Color.LightGray;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "L")
            {
                e.Style.BackgroundColor = Color.LightSkyBlue;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "IN")
            {
                e.Style.BackgroundColor = Color.LightGreen;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "IM")
            {
                e.Style.BackgroundColor = Color.OrangeRed;
                e.Style.ForegroundColor = Color.Black;
            }

            e.Handled = true;
        }

    }
}
