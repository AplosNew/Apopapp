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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SoLevelForm : ContentPage
    {
        List<OrderData> DataToSave = new List<OrderData>();
        List<OrderRemarks> DataToSavex = new List<OrderRemarks>();
        string Remarks, SoId, ControlType,critval,BaseLink;
        public SQLiteConnection conn;
        public SoLevelForm(List<OrderData> models, string controltype,List<OrderRemarks> model)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
           
            ControlType = controltype;
            DataToSave = models;

            DataToSavex = model;
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            callfuncn();
        }

        void callfuncn()
        {
            callSoNo();
            RemarksEntry.TextChanged += remark_change;
            CriticalLevelPicker.SelectionChanged += crit_select;            
        }

        private void crit_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = CriticalLevelPicker.SelectedItem;
            critval = selected.ToString();           
            
        }

        void remark_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;

        }

        async void callSoNo()
        {
            try
            {
                string url = BaseLink + "/api/OrderControlType/GetSOId?level=" + ControlType;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                SoNoPicker.DataSource = data;
                SoNoPicker.DisplayMemberPath = "SalesOrderId";
                SoNoPicker.Margin = new Thickness(8, 3, 0, -3);
                SoNoPicker.SelectionChanged += SoNo_select;
                SoNoPicker.HeightRequest = 40;
                SoNoPicker.TextSize = 16;
                SoNoPicker.ShowBorder = true;
                SoNoPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

       private void SoNo_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
       {
           var selected = (MyClass)SoNoPicker.SelectedItem;
           var Id = selected.SalesOrderId;
           var Bid = selected.Buyer;
           SoId= Id;
           var oid = selected.OwnOrder;
           var bo = selected.BuyerOrder;
           BuyerEntry.Text = Bid;
           OwnOrderEntry.Text = oid;
           BuyerorderEntry.Text = bo;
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

        private async void BtnClick(object sender, EventArgs e)
        {
            if (Remarks != null &&  critval != null &&SoId!=null)
            {
                DataToSave[0].CriticalityLevel = critval;
                DataToSave[0].SalesOrderId = SoId.ToString();
                DataToSavex[0].Remarks = Remarks;
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {
                    try {
                        string Url = BaseLink + "/api/OrderControlType/Create";

                        var client = new HttpClient();
                        client.BaseAddress = new Uri(Url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(Url, content);

                        var result = await response.Content.ReadAsStringAsync();
                        var MasterId = JsonConvert.DeserializeObject(result);
                        if (MasterId != null)
                        {
                            string Urlx = BaseLink + "/api/Remark/MasterId/" + MasterId;
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(Urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(Urlx, contentx);

                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Id = JsonConvert.DeserializeObject(resultx);
                            if (Id != null)
                            {
                                await Navigation.PushAsync(new HomePage("1"));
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
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields", "OK");
                });
            }
        }
    }
}