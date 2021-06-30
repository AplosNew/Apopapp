using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net.Http;
using Newtonsoft.Json;
using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System.Net;
using Xamarin.Essentials;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FarmingSauda2ndForm : ContentPage
    {
        string CropPlanChildId,TargetRate,MasterId,Qnty,Rate,Remark,BaseLink;
        public SQLiteConnection conn;
        Int32 x;Double Bbook, Bpurchase; string FarmUrl = "/api/BookingSauda/";
        List<FarmingChildModel> DataToSave = new List<FarmingChildModel>();
        public FarmingSauda2ndForm(string CPCId,string Trate, Double bb,Double bp)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<FarmingCropPIdModel>();
            var valuex = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuex.SingleOrDefault();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            Bbook = bb;
            Bpurchase = bp;
            CropPlanChildId = CPCId;
            TargetRate = Trate;
            TargetRatePicker.Text = TargetRate;
            var value = (from y in conn.Table<FarmingCropPIdModel>() select y.sodaBookingId).ToList();
            MasterId = value.SingleOrDefault();
            Functions();
        }

        public void Functions()
        {          
            QuantityEntry.TextChanged += qnt_change;
            RateEntry.TextChanged += rate_change;
            RemarksEntry.TextChanged += Remark_change;

        }
        void qnt_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Qnty = newText;
        }

        void rate_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Rate = newText;
            subchange();
        }
        void subchange()
        {
            Int32 R = Convert.ToInt32(Rate);
            Int32 Q = Convert.ToInt32(Qnty);
            x = R * Q;
            AmountEntry.Text = x.ToString() ;

        }
        void Remark_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Remark = newText;
        }

        private void InsertInDb()
        {
            try
            {
                var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserName = Info.SingleOrDefault();

                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                if (Ip != null)
                {
                    Ip.ToString();
                }

                var frm = new FarmingChildModel();
                frm.AddedBy = UserName;
                frm.AddedFromIP = Ip.ToString();
                frm.Remarks = Remark;
                frm.PurchaseBookingSodaMasterId = MasterId;
                frm.CropPlanningChildId = CropPlanChildId;
                frm.TargetRate = TargetRatePicker.Text;
                frm.Quantity = Qnty;
                frm.Rate = Rate;
                frm.ConfirmationQuantity = "0";
                frm.ConfirmationRate = "0";
                frm.ApprovedQuantity = "0";
                frm.ApprovedRate = "0";
                frm.PaymentQuantity = "0";
                frm.PaymentRate = "0";
                DataToSave.Add(frm);
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private async void BtnClick(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (Qnty != null && Rate != null && TargetRate != null && CropPlanChildId != null)
                    {
                        if (Convert.ToDouble(Qnty) > Bbook && Convert.ToDouble(Qnty) > Bpurchase)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Quantity should be less than Balance Book & Balance Purchase", "OK");
                            });
                        }
                        else if (Convert.ToDouble(Qnty) > Bbook)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Quantity should be less than Balance Book", "OK");
                            });
                        }

                        else if (Convert.ToDouble(Qnty) > Bpurchase)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Quantity should be less than Balance Purchase", "OK");
                            });
                        }
                        else
                        {
                            InsertInDb();
                            string urlx = BaseLink + FarmUrl + "CreateChild";
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Md = JsonConvert.DeserializeObject(resultx);
                            if (Md != null)
                            {
                                await Navigation.PushAsync(new FarmingSaudaDetail());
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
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