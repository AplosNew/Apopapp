using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections;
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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GateVerification_OutEntry_Form : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink,API = "/api/VisitorService/";
        string _Id="",SearchedValue="", Userid;

        List<VisitorModel> DataToSave = new List<VisitorModel>();

        private ObservableCollection<DataGridVisitorVerificationOutScreen> visitorInfo;

        public ObservableCollection<DataGridVisitorVerificationOutScreen> VisitorInformation
        {
            get { return visitorInfo; }
            set { this.visitorInfo = value; }
        }
        public GateVerification_OutEntry_Form()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
                    
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            visitorInfo = new ObservableCollection<DataGridVisitorVerificationOutScreen>();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });   
            SearchEntry.TextChanged += Search_Change;
            VisitorDataFunction();
        }
        void Search_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            SearchedValue = newText;
            DataSourceChange(SearchedValue);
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

        public async void VisitorDataFunction()
        {
            try
            {
                string urly = BaseLink + API + "GetExpectedOutList";
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<VisitorModel>>();
                if (datay.Count() > 0)
                {
                    foreach (VisitorModel emp in datay)
                    {
                        string Category = emp.VisitorCategory;
                        string Type = emp.VisitorType;
                        string ToMeet = emp.ToMeet;
                        string Purpose = emp.Purpose;
                        string VisitorName = emp.VisitorName;
                        _Id = emp.Id;
                        string Desg= emp.Designation;
                        string Department = emp.Department;
                        string In = emp.InTime;
                        string InDate = emp.InDate;
                        visitorInfo.Add(new DataGridVisitorVerificationOutScreen(Category, VisitorName, ToMeet, Type, Purpose, _Id,Desg,Department,In,InDate));

                    }
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = VisitorInformation;
                    SubmitBtn.IsVisible = true;
                    SearchEntry.IsVisible = true;
                    searchborder.IsVisible = true;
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

        void LoadData()
        {
            try
            {             
                IList row = dataGrid.SelectedItems;
                if (row.Count ==1)
                {

                    foreach (var i in row)
                    {
                        var x = (DataGridVisitorVerificationOutScreen)i;
                        _Id = x.Id;                     
                    }

                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    if (Ip != null)
                    {
                        Ip.ToString();
                    }
                    var emp = new VisitorModel();
                    emp.AddedFromIP = Ip.ToString();
                    emp.AddedBy = Userid;
                    emp.Id = _Id;
                    emp.param = "Out";
                    DataToSave.Add(emp);
                    SaveRecords();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SaveRecords()
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (_Id != "")
                    {
                        Device.BeginInvokeOnMainThread(async () =>
                        {
                            string action = await DisplayActionSheet("Are you sure you want to Submit ?", "No", "Yes");
                            if (action == "Yes")
                            {
                                string url = BaseLink + "/api/VisitorService/SaveInOutTime";
                                var client = new HttpClient();
                                client.BaseAddress = new Uri(url);
                                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                                StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                                HttpResponseMessage response = await client.PostAsync(url, content);
                                var result = await response.Content.ReadAsStringAsync();
                                var MasterId = JsonConvert.DeserializeObject(result);

                                if (MasterId.ToString() == "true")
                                {
                                    DataToSave.Clear();
                                    string HiEmoji = new Emoji(0x1F917).ToString();
                                    Device.BeginInvokeOnMainThread(async () =>
                                    {
                                        await DisplayAlert("Hello " + HiEmoji, "Saved Successfully ...", "Ok");
                                    });
                                    await Navigation.PushAsync(new GateInOutSelectionPage());
                                }
                                else
                                {
                                    Device.BeginInvokeOnMainThread(() =>
                                    {
                                        DisplayAlert("Alert", MasterId.ToString(), "OK");
                                    });
                                }
                            }
                            else
                            {
                                return;
                            }
                        });
                       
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }

        }

        void DataSourceChange(string SearchedValue)
        {
            if (SearchedValue != "")
            {
                var y = VisitorInformation.Where(x => x.VisitorName.StartsWith(SearchedValue) || x.ToMeet.StartsWith(SearchedValue) || x.InDate.StartsWith(SearchedValue));
                this.dataGrid.ItemsSource = y;
            }
            else
            {
                this.dataGrid.ItemsSource = VisitorInformation;
            }
        }
        
        private void SubmitBtn_Clicked(object sender, EventArgs e)
        {          
            LoadData();
        }
    }
}