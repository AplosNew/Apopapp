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
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DespatchDataForm : ContentPage, IBarcodeInterface
    {
        List<ItemScanChildData> DataToSave = new List<ItemScanChildData>();
        public SQLiteConnection conn;
        string User,PackingId, LotNo, PO,AvailQty, CartonQty, BookedQty, PlanQty, ProdCode, BaseLink, path = "/api/ItemScan/";
        decimal TotalQty=0,count=0,Qtyexceeded=0;

        StringCollection StrRefNo = new StringCollection();
        private ObservableCollection<ScanInfo> scanInfo;
        public ObservableCollection<ScanInfo> ScanInfoCollection
        {
            get { return scanInfo; }
            set { this.scanInfo = value; }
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

        public DespatchDataForm(string ParamPackingId,string ParamLotNo,string ParamPO,string ParamProdCode,string aqty,string Pqty)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            LotNo = ParamLotNo; ProdCode = ParamProdCode;
            PackingId = ParamPackingId; PO = ParamPO; AvailQty = aqty;
            PlanQty = Pqty;
            scanInfo = new ObservableCollection<ScanInfo>();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            User = valuex.SingleOrDefault(); 

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

        }

        async void GetUpdatedAvailQty()
        {
            try
            {
                string Url = BaseLink + path + "GetBookQty?Lot=" + LotNo + "&Prod=" + ProdCode + "&PO=" + PO + "&Pqty=" + PlanQty + "&PoLotRefernceId=" + PackingId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    AvailQty = x[0].AvailQty;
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
        
        async void CallBookQtyMsg()
        {
            try
            {
                string Url = BaseLink + path + "GetBookQtyMsg?PackingId=" + PackingId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    BookedQty = x[0].BookedQty;
                    CartonQty = x[0].CartonQty;
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Success", "Total Number of Cartons Booked:- "+ CartonQty+" Total Weight:- "+BookedQty, "OK");
                    });
                    GetUpdatedAvailQty();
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

        private void Scanner_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (App.MainFunction != null)
                {
                    App.MainFunction.Invoke((IBarcodeInterface)this);
                }
                return;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private async void Mobile_Clicked(object sender, EventArgs e)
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
            string PCode = data.Split('#')[0].ToString().Replace(" ", "");
            string Pox = data.Split('#')[1].ToString().Replace(" ", "");
            string LNo = data.Split('#')[2].ToString().Replace(" ","");
            string Refnumber = data.Split('#')[3].ToString().Replace(" ", "");
            string Netweight= data.Split('#')[5].ToString().Replace(" ", "");
            
            if (StrRefNo.Contains(Refnumber))
            {

            }
            else
            {

                if (PO.Contains(Pox) && LotNo.Contains(LNo) && ProdCode.Contains(PCode))
                {
                    if (count == 1 || Convert.ToDecimal(AvailQty) <= 0)
                    {
                        Qtyexceeded = 1;
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Weight has exceeded PlannedQty.Now you can't scan more !!", "OK");
                        });
                    }
                    else
                    {
                        StrRefNo.Add(Refnumber);
                        Qtyexceeded = 0;

                        scanInfo.Add(new ScanInfo(PCode, Pox, LNo, Refnumber));
                        TotalQty += Convert.ToDecimal(Netweight);

                        var scan = new ItemScanChildData();
                        scan.ProductCode = PCode;
                        scan.POId = Pox;
                        scan.LotNo = LNo;
                        scan.RefNo = Refnumber;
                        scan.NetWeight = Netweight;
                        scan.GWeight = data.Split('#')[6].ToString();
                        scan.PackedBy = null;
                        scan.UpdatedBy = User;
                        scan.PackingId = PackingId;
                        DataToSave.Add(scan);
                        if (TotalQty >= Convert.ToDecimal(AvailQty))
                        {
                            count = 1;
                        }

                        dataGrid.ItemsSource = ScanInfoCollection;
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please validate PO,LOT and ProductCode !!", "OK");
                    });
                }
            }
          
        }

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0 && Qtyexceeded!=1)
                    {
                        string urlx =BaseLink+path+ "CreateDispatch";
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
                            sub.IsVisible = false;
                            TotalQty = 0;
                            CallBookQtyMsg();                           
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

        public void ReadBarcodeFunc(string Param)
        {
            LoadData(Param);
        }
    }
}