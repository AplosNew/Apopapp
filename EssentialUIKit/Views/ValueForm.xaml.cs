using EssentialUIKit.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Flurl.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Buttons;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using Plugin.Connectivity;
using System.Net.Http.Headers;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ValueForm : ContentPage
    {
        string EmpID, CompanyGpId, CompanyId, chrg, PrtVal="",Amount, BaseLink,Bill,Service,Ecode, SelectionMode;
        public SQLiteConnection conn;
        List<EmployeeData> DataToSave = new List<EmployeeData>();
        public ValueForm(List<EmployeeData> models,string Ser,string Mode)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<AuthModel>();
            DataToSave = models; SelectionMode = Mode;
            Service = Ser;
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = ID.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();
            chrg = "true";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            callFuncn();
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
                    string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    EmpID = empsystemId;
                    NameEntry.Text = Name;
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
        public void callFuncn()
        {
            if (SelectionMode == "Entry")
            {
                EntryBorder.IsVisible = true;
                SearchButton.IsVisible = false;
                callEmpId();
            }
            else if (SelectionMode == "Scan")
            {
                EntryBorder.IsVisible = false;
                SearchButton.IsVisible = true;
            }
            CallUOM();
            ParticularsEntry.TextChanged += part_change;
            BillOtherRefEntry.TextChanged += bill_change;
            AmountEntry.TextChanged += amount_change;
        }

        void part_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            PrtVal = newText;
        }

        void amount_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Amount = newText;

        }

        void bill_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Bill = newText;
        }

        private void CheckBox_StateChanged(object sender, StateChangedEventArgs e)
        {
            if (e.IsChecked.HasValue && e.IsChecked.Value)
            {
                chrg = "true";
            }
            else if (e.IsChecked.HasValue && !e.IsChecked.Value)
            {
                chrg = "false";
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "It is required to add Particulars now !", "OK");
                });
            }
        }

        async void CallUOM()
        {
            try
            {
                string Url = BaseLink + "/api/ServiceTypeAndCategory/GetList?Service=" + Service;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeServices>>();
                string valx = "";
                foreach (EmployeeServices emp in data)
                {
                    valx = emp.UOM;
                }
                UOMPicker.Text = valx.ToString();
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        async void callEmpId()
        {
            try {
               string url = BaseLink + "/api/EmpUtility/EmpCompCode?CGId=" + CompanyGpId+ "&CId="+CompanyId;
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
            var x = selected.Code;
            Ecode = x;
            var y = selected.Value;
            EmpID = y;
            NameEntry.Text = "";
            callName();
        }

        private async void callName()
        {
            try
            {
                string url = BaseLink + "/api/ServiceTypeAndCategory/GetEmpName?EmpCode=" + Ecode;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data.ToArray();
                var y = x[0].Text;
                NameEntry.Text = y;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private async void HomeScreenClick(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmpUtilityHomePage());
        }

        private async void BtnClick(object sender, EventArgs e)
        {
            if (EmpID != null && Amount != null && Bill != null)
            {
                DataToSave[0].EmployeeId = EmpID;
                DataToSave[0].Particulars = PrtVal;
                DataToSave[0].Chargeable = chrg;
                DataToSave[0].Amount = Amount;
                DataToSave[0].From = "0";
                DataToSave[0].To = "0";
                DataToSave[0].IsProcessed = "0";
                DataToSave[0].Quantity = "0";
                DataToSave[0].BillOtherReferenceNo = Bill;

                if (chrg.Equals("false") && PrtVal.Equals(""))
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to add Particulars !", "OK");
                    });
                }
                else
                {
                    try
                    {
                        sub.IsVisible = false;
                        var current = Connectivity.NetworkAccess;

                        if (current == NetworkAccess.Internet)
                        {
                            string url = BaseLink + "/api/EmployeeData/Create";

                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);

                            var result = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(result);
                            if (MasterId.ToString().Contains("ED"))
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved Successfully...", "Ok");
                                });
                                sub.IsVisible = true;
                                await Navigation.PushAsync(new ValueForm(DataToSave, Service,SelectionMode));
                            }
                            else
                            {
                               await DisplayAlert("Alert", "Something Wrong has Happened", "Ok");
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
                        await DisplayAlert("Alert", ex.Message, "Ok");                        
                    }
                }
            }

            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields!", "OK");
                });
            }
        }
    }
}