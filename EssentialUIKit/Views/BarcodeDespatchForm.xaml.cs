using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BarcodeDespatchForm : ContentPage
    {
        public SQLiteConnection conn;
        string path = "/api/ItemScan/", CustId, PackingMasterId, PackingLineItemId;
        string BaseLink, ProdCode, Userid, PO, PackingId, LotNo,PlanQty,AvailQty;


        public BarcodeDespatchForm()
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
          
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            PlantLbl.Text = Pname;
            CallCustomer();

        }

       
        async void CallCustomer()
        {
            try
            {
                string url = BaseLink + path + "GetCustomer";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CustomerPicker.DataSource = data;
                CustomerPicker.DisplayMemberPath = "Text";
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
            var selected = (MyClass)CustomerPicker.SelectedItem;
            var Id = selected.Value;
            CustId = Id;
            
            PackingIdPicker.Text = "";
            SOPicker.Text = "";
            ProductCodePicker.Text = "";
            POPicker.Text = "";
            LotNoPicker.Text = "";
            PlanQtyEntry.Text = "";
            CallPackingId();
        }

        async void CallPackingId()
        {
            try
            {
                string Url = BaseLink + path  + "GetPackingId?Cust=" + CustId +"&User=" + Userid; 
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                PackingIdPicker.DataSource = data;
                PackingIdPicker.DisplayMemberPath = "Value";
                PackingIdPicker.SelectionChanged += PackingId_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void PackingId_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)PackingIdPicker.SelectedItem;
            PackingMasterId = selected.Value;

            SOPicker.Text = "";
            ProductCodePicker.Text = "";
            POPicker.Text = "";
            LotNoPicker.Text = "";
            PlanQtyEntry.Text = "";
            CallSOId();
        }

        async void CallSOId()
        {
            try
            {
                string Url = BaseLink + path + "GetSO?PId=" + PackingMasterId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                SOPicker.DataSource = data;
                SOPicker.DisplayMemberPath = "SOId";
                SOPicker.SelectionChanged += SOId_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void SOId_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)SOPicker.SelectedItem;
            PackingLineItemId = selected.PackingLineItemId;
          
            ProductCodePicker.Text = "";
            POPicker.Text = "";
            LotNoPicker.Text = "";
            PlanQtyEntry.Text = "";

            CallProdCode();
        }

        async void CallProdCode()
        {
            try
            {
                string Url = BaseLink + path + "GetProdCode?PL=" + PackingLineItemId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ProductCodePicker.DataSource = data;
                ProductCodePicker.DisplayMemberPath = "Value";
                ProductCodePicker.SelectionChanged += Prod_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Prod_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProductCodePicker.SelectedItem;
            ProdCode = selected.Value;
            POPicker.Text = "";
            LotNoPicker.Text = "";
            PlanQtyEntry.Text = "";

            CallPO();
        }

        async void CallPO()
        {
            try
            {
                string Url = BaseLink + path + "GetPO?PL=" + PackingLineItemId+"&Prod="+ProdCode;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                POPicker.DataSource = data;
                POPicker.DisplayMemberPath = "Value";
                POPicker.SelectionChanged += PO_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void PO_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)POPicker.SelectedItem;
            PO = selected.Value;
            
            LotNoPicker.Text = "";
            PlanQtyEntry.Text = "";
            CallLot();
        }

        async void CallLot()
        {
            try
            {
                string Url = BaseLink + path + "GetLot?PL=" + PackingLineItemId + "&Prod=" + ProdCode+"&PO="+PO;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                LotNoPicker.DataSource = data;
                LotNoPicker.DisplayMemberPath = "LotNo";
                LotNoPicker.SelectionChanged += Lot_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Lot_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)LotNoPicker.SelectedItem;
            PackingId = selected.SystemId;
            LotNo = selected.LotNo;
            PlanQty = selected.PlanQty;
            PlanQtyEntry.Text = PlanQty;
            CallBookQty();
        }
        async void CallBookQty()
        {
            try
            {
                string Url = BaseLink + path + "GetBookQty?Lot=" + LotNo + "&Prod=" + ProdCode + "&PO=" + PO+ "&Pqty="+PlanQty+ "&PoLotRefernceId="+PackingId;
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


        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            if (PackingId !=null && LotNo != null && PO != null && ProdCode != null && PlanQty!=null && AvailQty !=null)
            {
                await Navigation.PushAsync(new DespatchDataForm(PackingId,LotNo,PO,ProdCode,AvailQty,PlanQty));
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields !!", "OK");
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
    }
}