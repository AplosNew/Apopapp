using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Buttons;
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
using System.Linq;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QuantityForm : ContentPage
    {
        string EmpID, CompanyGpId, PrtVal="", chrg, Qnty,Service,BaseLink, Ecode, CompanyId,SelectionMode,model;
        public SQLiteConnection conn;
        List<EmployeeData> DataToSave = new List<EmployeeData>();
        List<EmployeeData> DataToSaveNew = new List<EmployeeData>();
        private ObservableCollection<EmpOTInfo> empInfo;
        public ObservableCollection<EmpOTInfo> EmpInfoCollection
        {
            get { return empInfo; }
            set { this.empInfo = value; }
        }

        public QuantityForm(List<EmployeeData> models,string Ser,string Mode)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<AuthModel>();

            empInfo = new ObservableCollection<EmpOTInfo>();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CompanyId = valx.SingleOrDefault();

            //DataToSave = models;
            DataToSaveNew = models;
            Service = Ser;
            SelectionMode = Mode;

            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = ID.SingleOrDefault();
            chrg = "true";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            callFuncn();
            QntyEntry.Text = "1";
            Qnty = "1";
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
            if(SelectionMode=="Entry")
            {
                EntryBorder.IsVisible = true;
                SearchButton.IsVisible = false;
                callEmpId();
            }
            else if(SelectionMode=="Scan")
            {
                EntryBorder.IsVisible = false;
                SearchButton.IsVisible = true;
            }
            CallUOM();
            ParticularsEntry.TextChanged += part_change;
            QntyEntry.TextChanged += qty_change;
        }
            
        void qty_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Qnty = newText;
        }
        void part_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            PrtVal = newText;
        }

        async void callEmpId()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/EmpCompCode?CGId=" + CompanyGpId + "&CId=" + CompanyId;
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
        private async void HomeScreenClick(object sender, EventArgs e)
        {           
            await Navigation.PushAsync(new EmpUtilityHomePage());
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
                    /*string empsystemId = datax.Split('#')[0].ToString();
                    string EmpCode = datax.Split('#')[1].ToString();
                    string Name = datax.Split('#')[2].ToString();
                    EmpID = empsystemId;
                    NameEntry.Text = Name;*/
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


        async void LoadData(string datax)
        {
            try
            {
                sub.IsVisible = true;
                dataGrid.IsVisible = true;

                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();
                EmpID = empsystemId;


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


                        if (0 == 0)
                        {

                            var ad = new EmployeeData();
                            ad.Date = string.Concat(DataToSaveNew.Select(xn => xn.Date));
                            ad.Time = string.Concat(DataToSaveNew.Select(xn => xn.Time));
                            ad.AddedDate = string.Concat(DataToSaveNew.Select(xn => xn.AddedDate));
                            ad.AddedBy = string.Concat(DataToSaveNew.Select(xn => xn.AddedBy));
                            ad.AddedFromIP = "192.0.0.2";
                            ad.EmployeeServiceCategoryId = string.Concat(DataToSaveNew.Select(xn => xn.EmployeeServiceCategoryId));
                            ad.EmployeeId = empsystemId;
                            ad.Particulars = PrtVal;
                            ad.Chargeable = chrg;
                            ad.IsProcessed = "0";
                            ad.From = "0";
                            ad.To = "0";
                            ad.Quantity = Qnty.ToString();
                            ad.Amount = "0";
                            DataToSave.Add(ad);
                           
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


        private async void BtnClick(object sender, EventArgs e)
        {
            if (EmpID != null && Qnty != null && chrg != null)
            {
                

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
                                var y = DataToSave.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + y.ToString() + " Records Successfully !!", "OK");

                                });
                                sub.IsVisible = false;
                                DataToSave.Clear();
                                empInfo.Clear();
                                await Navigation.PushAsync(new QuantityForm(DataToSaveNew, Service,SelectionMode));
                            }
                            else
                            {
                                sub.IsVisible = true;
                                await DisplayAlert("Alert",MasterId.ToString(), "Ok");
                            }
                        }
                        else
                        {
                            sub.IsVisible = true;
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        sub.IsVisible = true;
                        await DisplayAlert("Alert", ex.Message, "Ok");
                       
                    }
                }
            }

            else
            {
                sub.IsVisible = true;
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields!", "OK");
                });
            }
        }
    }
}