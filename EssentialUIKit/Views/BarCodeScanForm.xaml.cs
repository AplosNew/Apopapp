using EssentialUIKit.Models;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class BarCodeScanForm : ContentPage
    {

		//private BarcodeReader mSelectedReader { get; set; }
		//public string scannedData { get; set; }
		//private bool mSoftOneShotScanStarted = false;
       
        private ObservableCollection<ScanInfo> scanInfo;
        public ObservableCollection<ScanInfo> ScanInfoCollection
        {
            get { return scanInfo; }
            set { this.scanInfo = value; }
        }
        public SQLiteConnection conn;
        string MasterId, MoveLocId,User,BaseLink;
        List<ItemScanChildData> DataToSave = new List<ItemScanChildData>();
        public BarCodeScanForm(string MId,string LocId,string Name)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

           
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            MasterId = MId;
            User = Name;
            MoveLocId = LocId;
            scanInfo = new ObservableCollection<ScanInfo>();
           
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
           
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
       
        private async void Scanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (App.MainFunction != null)
                {
                    App.MainFunction.Invoke();
                }
                return;
                //var scanner = new MobileBarcodeScanner();

                //scanner.TopText = "Hold the camera up to the barcode\nAbout 6 inches away";
                //scanner.BottomText = "Wait for the barcode to automatically scan!";

                //This will start scanning
                //ZXing.Result result = await scanner.Scan();

                //Show the result returned.
               // HandleResult(result);

                //BarcodeReader.Result result = await mSelectedReader.SoftwareTriggerAsync(true);
                //if (result.Code == BarcodeReader.Result.Codes.SUCCESS)
                //{
                //    // Set mSoftOneShotScanStarted to true if not in continuous scan mode.
                //    // The mSoftOneShotScanStarted flag is used to turn off the software
                //    // trigger after a barcode is read successfully.
                //    mSoftOneShotScanStarted = true;
                //}
                //else
                //{

                //}
            }
            catch(Exception ex)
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

        void LoadData(string data)
        {
            sub.IsVisible = true;
            dataGrid.IsVisible = true;
            string PCode= data.Split('#')[0].ToString(); 
            string Po= data.Split('#')[1].ToString();
            string LNo= data.Split('#')[2].ToString();
            string Refnumber= data.Split('#')[3].ToString();

            scanInfo.Add(new ScanInfo(PCode, Po, LNo, Refnumber));
            dataGrid.ItemsSource = ScanInfoCollection;            
            
                var scan = new ItemScanChildData();
                scan.ProductCode = PCode;
                scan.POId = Po;
                scan.LotNo = LNo;
                scan.RefNo = Refnumber;
                scan.Cones = data.Split('#')[4].ToString();
                scan.NetWeight = data.Split('#')[5].ToString();
                scan.GWeight = data.Split('#')[6].ToString();
                scan.PackedBy = data.Split('#')[7].ToString();
                scan.Shade = data.Split('#')[8].ToString();
                scan.AddedBy = User;
                scan.UpdatedBy = User;
                scan.LocMasterId = MoveLocId;
                DataToSave.Add(scan);
            
        }
      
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
                        string urlx = BaseLink+ "/api/Scan/MId/" + MasterId;
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString() == "true")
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
    }
}