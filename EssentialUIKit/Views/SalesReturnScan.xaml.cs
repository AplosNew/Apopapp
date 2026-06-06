using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Data;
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
    public partial class SalesReturnScan : ContentPage, IBarcodeInterface
    {
        List<ItemScanChildSalesReturn> DataToSave = new List<ItemScanChildSalesReturn>();
        public SQLiteConnection conn;
        string User, PackingId, LotNo, PO, data2, Netweight2, NetweigntEntry, RefernenceNo, salesid, Salesreturnid, CartonQty, BookedQty, PlanQty, ProdCode, BaseLink, path = "/api/ItemScan/";
        decimal TotalQty = 0, Refnom = 0;

        StringCollection StrRefNo = new StringCollection();
        private ObservableCollection<ScanInfoSalesReturn> scanInfo;
        public ObservableCollection<ScanInfoSalesReturn> ScanInfoCollection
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
        public SalesReturnScan(string SalesReturnid)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            scanInfo = new ObservableCollection<ScanInfoSalesReturn>();
            salesid = SalesReturnid;
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            User = valuex.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            dataGrid.SelectionChanged += DataGrid_selectedChange;
        }
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                ScanInfoSalesReturn row = (ScanInfoSalesReturn)dataGrid.SelectedItem;
                if (row != null)
                {
                    string netwg = row.NetWeight;
                    var scan = new ItemScanChildSalesReturn();
                    scan.ProductCode = row.ProductCode;
                    scan.POId = row.PO;
                    scan.LotNo = row.LOTNO;
                    scan.RefNo = row.RefNo;
                    scan.NetWeight = row.NetWeight;
                    scan.GWeight = row.GroundWeight;
                    scan.PackedBy = row.PacketBy;
                    scan.UpdatedBy = User;
                    scan.PackingId = PackingId;
                    scan.ReturnNetWeight = row.NetWeight;
                    DataToSave.Remove(scan);
                    DataToSave.Add(scan);

                    if (Convert.ToDecimal(Netweight2) > Convert.ToDecimal(netwg))
                    {
                        dataGrid.Refresh();
                    }
                }
                else
                {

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
                string Url = BaseLink + "/api/DetentionAPI/GetCartonBookedQty?SalesId=" + salesid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    BookedQty = x[0].BookedQty;
                    CartonQty = x[0].CartonQty;
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Success", "Total Number of Cartons Booked:- " + CartonQty + " Total Weight:- " + BookedQty, "OK");
                    });
                    //GetUpdatedAvailQty();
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
                    data2 = result.Text;
                    string PCode = data.Split('#')[0].ToString().Replace(" ", "");
                    string Pox = data.Split('#')[1].ToString().Replace(" ", "");
                    string LNo = data.Split('#')[2].ToString().Replace(" ", "");
                    string Refnumber = data.Split('#')[3].ToString().Replace(" ", "");
                    Netweight2 = data.Split('#')[5].ToString();
                   // LoadRefno(Refnumber, data);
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

        // For Wrong Cartoon 

      /*  async void LoadRefno(string Ref, string data)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetWrongCarten?Refno=" + Ref + "&SalesId=" + salesid;
                var data1 = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data1.Count > 0)
                {
                    var x = data1.ToArray();
                    RefernenceNo = x[0].Name.ToString();
                    if (Ref == RefernenceNo)
                    {
                        LoadData(data);
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Select Correct Carton !!", "OK");
                        });
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please Select Correct Carton !!", "OK");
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
        }*/

        async void LoadData(string data)
        {
            sub.IsVisible = true;
            dataGrid.IsVisible = true;
            string PCode = data.Split('#')[0].ToString().Replace(" ", "");
            string Pox = data.Split('#')[1].ToString().Replace(" ", "");
            string LNo = data.Split('#')[2].ToString().Replace(" ", "");
            string Refnumber = data.Split('#')[3].ToString().Replace(" ", "");
            string Netweight = data.Split('#')[5].ToString().Replace(" ", "");
            string GroundWeight = data.Split('#')[6].ToString().Replace(" ", "");
            string PacketBy = null;
            if (StrRefNo.Contains(Refnumber))
            {
                var scan = new ItemScanChildSalesReturn();
                scan.ReturnNetWeight = NetweigntEntry;
            }
            else
            {
                // Worng Carton
               /* string Url = BaseLink + "/api/DetentionAPI/GetWrongCarten?Refno=" + Refnumber + "&SalesId=" + salesid;
                var data1 = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data1.Count > 0)
                {
                    var x = data1.ToArray();
                    RefernenceNo = x[0].Name.ToString();
                    if (Refnumber == RefernenceNo)
                    {*/
                        Refnom = 0;
                        StrRefNo.Add(Refnumber);

                        scanInfo.Add(new ScanInfoSalesReturn(PCode, Pox, LNo, Refnumber, Netweight, GroundWeight, PacketBy, "OK"));
                        TotalQty += Convert.ToDecimal(Netweight);

                        var scan = new ItemScanChildSalesReturn();
                        scan.ProductCode = PCode;
                        scan.POId = Pox;
                        scan.LotNo = LNo;
                        scan.RefNo = Refnumber;
                        scan.NetWeight = data.Split('#')[5].ToString();
                        scan.GWeight = data.Split('#')[6].ToString();
                        scan.PackedBy = null;
                        scan.UpdatedBy = User;
                        scan.PackingId = PackingId;
                        scan.ReturnNetWeight = Netweight;
                        DataToSave.Add(scan);

                        dataGrid.ItemsSource = ScanInfoCollection;
                   /* }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "This Carton Is  !!", "OK");
                        });
                    }
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Please Select Correct Carton !!", "OK");
                    });
                }*/
            }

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
                        string urlx = BaseLink + path + "CreateSalesReturn";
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