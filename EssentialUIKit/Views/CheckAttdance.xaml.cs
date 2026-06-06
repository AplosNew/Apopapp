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
    public partial class CheckAttdance : ContentPage
    {
        public SQLiteConnection conn;
        string Date, BaseLink, OT, Api = "/api/ManualAttndFromApp/", UserId, GpId, CId, PlntId, Bcode;
        public CheckAttdance()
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
            CallAssignedTo();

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

        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ResponsiblePicker.DataSource = data;
                ResponsiblePicker.DisplayMemberPath = "Name";
                ResponsiblePicker.Margin = new Thickness(8, 3, 0, -3);
                ResponsiblePicker.SelectionChanged += Assigned_select;
                ResponsiblePicker.HeightRequest = 40;
                ResponsiblePicker.TextSize = 16;
                ResponsiblePicker.ShowBorder = true;
                ResponsiblePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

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
            var selected = (Default2)ResponsiblePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            // CallEmpinformation(EmpCode);
            CallEmpinfo(Id);
            CallSavendaysAttendance(Id);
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

        async void CallEmpinfo(string EmpsysId)
        {
            string url = BaseLink + "/api/DetentionAPI/GetEmployeeSystem";
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default3>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if(x[i].SystemId == EmpsysId)
                        {
                            CallEmpinformation(x[i].Value);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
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
                    string Url = BaseLink + "/api/DetentionAPI/GetSevenDaysAttendanceDefault?Empcode=" + EmpCode;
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