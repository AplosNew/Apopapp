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
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;


namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AddInfo : ContentPage
    {
        public SQLiteConnection conn;
        string path = "/api/ItemScan/", CustId, PackingMasterId, PackingLineItemId;
        string BaseLink, ProdCode, Userid, PO, PackingId, LotNo, PlanQty, AvailQty , SalesId , SOId, LineItemId,InventoryId,PartyId, CategorySelect;
        List<SalesAddinfo> DataToSave = new List<SalesAddinfo>();
        private ObservableCollection<SalesAdditionalinfo> scanInfo;
        public ObservableCollection<SalesAdditionalinfo> ScanInfoCollection
        {
            get { return scanInfo; }
            set { this.scanInfo = value; }
        }
        public AddInfo()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            scanInfo = new ObservableCollection<SalesAdditionalinfo>();
            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            PlantLbl.Text = Pname;
            CallCustomer();

            dataGrid.GridDoubleTapped += DataGrid_selectedChange;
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

        async void CallCustomer()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetSoParty";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                CustomerPicker.DataSource = data;
                CustomerPicker.DisplayMemberPath = "Name";
                CustomerPicker.Margin = new Thickness(8, 3, 0, -3);
                CustomerPicker.SelectionChanged += Cust_select;
                CustomerPicker.HeightRequest = 40;
                CustomerPicker.TextSize = 16;
                CustomerPicker.ShowBorder = true;
                CustomerPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Cust_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)CustomerPicker.SelectedItem;
            var Id = selected.Value;
            CustId = Id;

        }

        private void Category_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = CategoryPicker.SelectedItem;
            CategorySelect = selected.ToString();
            CallSelectId();
        }

        async void CallSelectId()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetSO?Category=" + CategorySelect + "&PartyId=" + CustId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                IdPicker.DataSource = data;
                IdPicker.DisplayMemberPath = "Name";
                IdPicker.Margin = new Thickness(8, 3, 0, -3);
                IdPicker.SelectionChanged += Id_select;
                IdPicker.HeightRequest = 40;
                IdPicker.TextSize = 16;
                IdPicker.ShowBorder = true;
                IdPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Id_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)IdPicker.SelectedItem;
            var Id = selected.Value;
            if(CategorySelect == "GRN")
            {
                InventoryId = Id;
            }
            if (CategorySelect == "SalesOrder")
            {
                SOId = Id;
            }
            if (CategorySelect == "LineItem")
            {
                LineItemId = Id;
            }
            if (CategorySelect == "SalesInvoice")
            {
                SalesId = Id;
            }
            if (CategorySelect == "Party")
            {
                PartyId = Id;
            }
            CallCreation();
        }

        

        async void CallCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                if (CategorySelect == "GRN")
                {
                    string Url = BaseLink + "/api/DetentionAPI/GetAddInfoFiled?Ids=" + InventoryId + "&Category=" + CategorySelect;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AddInfoList>>(result);
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = ResultList;
                }
                if (CategorySelect == "SalesOrder")
                {
                    string Url = BaseLink + "/api/DetentionAPI/GetAddInfoFiled?Ids=" + SOId + "&Category=" + CategorySelect;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AddInfoList>>(result);
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = ResultList;
                }
                if (CategorySelect == "LineItem")
                {
                    string Url = BaseLink + "/api/DetentionAPI/GetAddInfoFiled?Ids=" + LineItemId + "&Category=" + CategorySelect;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AddInfoList>>(result);
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = ResultList;
                }
                if (CategorySelect == "SalesInvoice")
                {
                    string Url = BaseLink + "/api/DetentionAPI/GetAddInfoFiled?Ids=" + SalesId + "&Category=" + CategorySelect;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AddInfoList>>(result);
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = ResultList;
                }
                if (CategorySelect == "Party")
                {
                    string Url = BaseLink + "/api/DetentionAPI/GetAddInfoFiled?Ids=" + PartyId + "&Category=" + CategorySelect;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AddInfoList>>(result);
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = ResultList;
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
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
           // var PCode = e.AddedItems[0];
            try
            {

                AddInfoList row = (AddInfoList)dataGrid.SelectedItem;
                if (row != null)
                {
                    dataGrid.SelectionChanged += DataGridS_selectedChange;
                  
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

        private void DataGridS_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                AddInfoList row = (AddInfoList)dataGrid.SelectedItem;
                if (row != null)
                {
                    if (row.Value != "" || row.Remarks != "")
                    {
                        dataGrid.Refresh();
                        var IDS = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                        string UserIds = IDS.SingleOrDefault();
                        var scan = new SalesAddinfo();
                        scan.Id = row.Id;
                        scan.SalesId = SalesId;
                        scan.AdditionalInfoId = row.AdditionalInfoId;
                        scan.Value = row.Value;
                        scan.Remarks = row.Remarks;
                        scan.LineItemId = LineItemId;
                        scan.InventoryReceiveId = InventoryId;
                        scan.PartyId = PartyId;
                        scan.SalesOrderId = SOId;
                        scan.AddedBy = UserIds;
                        DataToSave.Clear();
                        DataToSave.Add(scan);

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
        private async void Button_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0)
                    {
                        string urlx = BaseLink + "/api/DetentionAPI/PostSalesAddInfo";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString() != null)
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Submit Successfully !!", "OK");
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