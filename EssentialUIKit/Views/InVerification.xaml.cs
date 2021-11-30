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
    public partial class InVerification : ContentPage
    {
        private ObservableCollection<EmpOTInfo> empInfo;
        public ObservableCollection<EmpOTInfo> EmpInfoCollection
        {
            get { return empInfo; }
            set { this.empInfo = value; }
        }
        string Date, BaseLink,OT, Api = "/api/ManualAttndFromApp/", UserId, GpId, CId, PlntId,Bcode;
        string BudgetId, NewDep, NewDesg;
        decimal apd = 1;
        public SQLiteConnection conn;
        List<PhysicalVerifyModel> DataToSave = new List<PhysicalVerifyModel>();
        List<AttendanceProcessNewProcess> data = new List<AttendanceProcessNewProcess>();

        public InVerification()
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
            var valuex = (from y in conn.Table<DailyAttndUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<DailyAttendanceModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<DailyAttendanceModel>() select y.PlantId).ToList();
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
                BudgetCode();
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        void OT_Change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            OT = newText;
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

       
        async void BudgetCode()
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetBudgetCode?GpId=" + GpId + "&CompId=" + CId + "&PlntId=" + PlntId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                CodePicker.DataSource = data;
                CodePicker.DisplayMemberPath = "Code";
                CodePicker.Margin = new Thickness(8, 3, 0, -3);
                CodePicker.SelectionChanged += Code_select;
                CodePicker.HeightRequest = 40;
                CodePicker.TextSize = 16;
                CodePicker.ShowBorder = true;
                CodePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Code_select(object sender, EventArgs e)
        {
            var selected = (TestClass)CodePicker.SelectedItem;
            var x = selected.Code;
            Bcode = x;
            Getdata(Bcode);
            
        }


        async void Getdata(string Code)
        {
            try
            {
                string url = BaseLink + "/api/EmpUtility/GetBudgetData?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId + "&Code=" + Code;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInformationViewModel>>();
                if (data != null)
                {
                    foreach (EmployeeInformationViewModel emp in data)
                    {
                        NewDesg = emp.Designation;
                        NewDep = emp.Department;
                        BudgetId = emp.BudgetId;
                    }
                    if (NewDesg != null)
                    {
                        DesgPicker.Text = NewDesg;
                        desglbl.IsVisible = true;
                        desgbd.IsVisible = true;
                    }

                    if (NewDep != null)
                    {
                        departmentlbl.IsVisible = true;
                        depborder.IsVisible = true;
                        DepPicker.Text = NewDep;
                    }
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
                sub.IsVisible = true;
                dataGrid.IsVisible = true;
                bcode.IsVisible = true;
                bd1.IsVisible = true;
                string empsystemId = datax.Split('#')[0].ToString();
                string EmpCode = datax.Split('#')[1].ToString();
                string Name = datax.Split('#')[2].ToString();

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
            }catch(Exception)
            {

            }

        }

        private void BudgetCodeEntry()
        {
            if (BudgetId != null)
            {
                if (apd == 0)
                {
                    for (int j = 0; j < DataToSave.Count(); j++)
                    {
                        DataToSave[j].BudgetCode = BudgetId;
                    }
                }
                else
                {
                    for (int j = 0; j < data.Count(); j++)
                    {
                        data[j].BudgetCode = BudgetId;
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
                        BudgetCodeEntry();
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
                                bcode.IsVisible = false;
                                bd1.IsVisible = false;
                                var y = DataToSave.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + y.ToString() + " Records Successfully !!", "OK");

                                });
                                DataToSave.Clear();
                                empInfo.Clear();
                                await Navigation.PushAsync(new DailyAttendanceHomePage());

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
                                bcode.IsVisible = false; 
                                bd1.IsVisible = false;
                                var x = data.Count();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved " + x.ToString() + " Records Successfully !!", "OK");

                                });
                                data.Clear();
                                empInfo.Clear();
                                await Navigation.PushAsync(new DailyAttendanceHomePage());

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
       
    }
} 