using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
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
    public partial class ScanData : ContentPage, IBarcodeInterface
    {
        private ObservableCollection<Barcode> scanInfo;
        public ObservableCollection<Barcode> ScanInfoCollection
        {
            get { return scanInfo; }
            set { this.scanInfo = value; }
        }
        public SQLiteConnection conn;
        string MasterId, MoveLocId, User, BaseLink, LocationId, Sublocation;
        List<BarcodeScan> DataToSave = new List<BarcodeScan>();

        StringCollection StrRefNo = new StringCollection();
        public ScanData()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();



            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            scanInfo = new ObservableCollection<Barcode>();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            RemarksEntry.TextChanged += Remarks_Change;
            CallLocation();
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

        async void CallLocation()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetCartoonLocation";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                FromPicker.DataSource = data;
                FromPicker.DisplayMemberPath = "Name";
                FromPicker.SelectionChanged += To_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void To_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)FromPicker.SelectedItem;
            LocationId = selected.Value;
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Sublocation = newText;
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

        private async void MobileScanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                var scanner = new MobileBarcodeScanner();

                scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                scanner.BottomText = "Wait for the barcode to automatically scan!";

                //This will start scanning
                ZXing.Result result = await scanner.Scan();

                //Show the result returned.
                if (result != null)
                {
                    string data = result.Text;
                    LoadData(data);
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

        async void LoadData(string data)
        {
            
            if (LocationId != null)
            {
                dataGrid.IsVisible = true;
                string field1 = data.Split('#')[0].ToString();
                string field2 = data.Split('#')[1].ToString();
                string field3 = data.Split('#')[2].ToString();
                string field4 = data.Split('#')[3].ToString();
                string field5 = data.Split('#')[4].ToString();
                string field6 = data.Split('#')[5].ToString();
                string field7 = data.Split('#')[6].ToString();
                string field8 = data.Split('#')[7].ToString();
                string field9 = data.Split('#')[8].ToString();
                string field10 = data.Split('#')[9].ToString();
                try
                {
                    sub.IsVisible = true;
                    dataGrid.IsVisible = true;
                    scanInfo.Add(new Barcode(field1, field2, field3, field4, field5, field6, field7, field8, field9, field10));
                    dataGrid.ItemsSource = ScanInfoCollection;

                    var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = IDy.SingleOrDefault();
                    var scan = new BarcodeScan();
                    scan.LocMasterId = LocationId;
                    scan.SubLocation = Sublocation;
                    scan.ProductCode = data.Split('#')[0].ToString();
                    scan.POId = data.Split('#')[1].ToString();
                    scan.LotNo = data.Split('#')[2].ToString();
                    scan.RefNo = data.Split('#')[3].ToString();
                    scan.Cones = data.Split('#')[4].ToString();
                    scan.NetWeight = data.Split('#')[5].ToString();
                    scan.GWeight = data.Split('#')[6].ToString();
                    scan.PackedBy = data.Split('#')[7].ToString();
                    scan.Shade = data.Split('#')[8].ToString();
                    scan.AddedBy = UserId;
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields", "OK");
                });
            }

        }

        

        #region commt

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0)
                    {
                        sub.IsVisible = false;
                        string urlx = BaseLink + "/api/DetentionAPI/PostBarcodeScanData";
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
                            scanInfo.Clear();
                            dataGrid.IsVisible = false;
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Successfully !!", "OK");
                            });
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", Md.ToString(), "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Add Data !! ", "OK");
                            sub.IsVisible = true;
                        });
                    }

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        sub.IsVisible = true;
                    });
                }

            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    sub.IsVisible = true;
                });
            }
        }

        #endregion commt
        public void ReadBarcodeFunc(string Param)
        {
            LoadData(Param);
        }

    }
}