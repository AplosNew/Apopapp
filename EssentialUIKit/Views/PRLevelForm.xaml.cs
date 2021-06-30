using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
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
    public partial class PRLevelForm : ContentPage
    {
        List<OrderData> DataToSave = new List<OrderData>();
        List<OrderRemarks> DataToSavex = new List<OrderRemarks>();
        string ControlType,critval,Remarks,Status,BaseLink,PrId;
        public SQLiteConnection conn;
        public PRLevelForm(List<OrderData> models, string controltype, List<OrderRemarks> model)
        {
            InitializeComponent();
            ControlType = controltype;
            DataToSave = models;
            DataToSavex = model;
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            callfuncn();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
           
        }

        void callfuncn()
        {
            callPRNo(); 
            RemarksEntry.TextChanged += remark_change;
            CriticalLevelPicker.SelectionChanged += crit_select;
            StatusPicker.SelectionChanged+=status_select;         
        }

        private void crit_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = CriticalLevelPicker.SelectedItem;
            critval = selected.ToString();
        }

        private void status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected =StatusPicker.SelectedItem;
            Status = selected.ToString();
        }

        void remark_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remarks = newText;

        }

        async void callPRNo()
        {
            try {
                string url = BaseLink + "/api/OrderControlType/GetPRId?level=" + ControlType;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                PRNoPicker.DataSource = data;
                PRNoPicker.DisplayMemberPath = "ProductionOrderId";
                PRNoPicker.Margin = new Thickness(8, 3, 0, -3);
                PRNoPicker.SelectionChanged += PrNo_select;
                PRNoPicker.HeightRequest = 40;
                PRNoPicker.TextSize = 16;
                PRNoPicker.ShowBorder = true;
                PRNoPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }

        }

        private void PrNo_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)PRNoPicker.SelectedItem;
            var Id = selected.ProductionOrderId;
            PrId = Id;
            var Bid = selected.Buyer;
            var oid = selected.OwnOrder;
            var bo = selected.BuyerOrder;
            BuyerorderEntry.Text = bo;
            BuyerEntry.Text = Bid;
            OwnOrderEntry.Text = oid;
        }

        private async void BtnClick(object sender, EventArgs e)
        {
            if (Remarks != null && critval != null && Status!=null &&PrId!=null)
            {
                DataToSave[0].CriticalityLevel = critval;
                DataToSave[0].ProductionOrderId = PrId.ToString();
                DataToSave[0].Status = Status;
                DataToSavex[0].Remarks = Remarks;
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {
                    try
                    {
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