using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using Flurl.Http;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using System.Net.Http.Headers;
using System.Net;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WasteTransactionForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, sysadmin,Date, PlantId, EntityId,path= "/api/WasteTransaction/";
        string Remarks,WasteMasterId="",Qnty, UserInfo, EmpBudgetId="";
        List<WasteTransactionModel> DataToSave = new List<WasteTransactionModel>();

        public WasteTransactionForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var ID = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();
            
            Date = DateTime.Now.ToString("yyyy-MM-dd");

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            
            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Plantname = valuez.SingleOrDefault();

            DateEntry.MaximumDate = DateTime.Now;
            PlantLbl.Text = Plantname;
            CallUserInfo();            
            RemarksEntry.TextChanged += Remarks_Change;
            QuantityEntry.TextChanged += Qty_change;

        }

        void Qty_change(object sender, TextChangedEventArgs e)
        {
            var oldText = e.OldTextValue;
            var newText = e.NewTextValue;
            Qnty = newText;
        }

        async void CallUserInfo()
        {
            try
            {            
                string Url = BaseLink + path+ "GetBudgetInfo?UserId=" + Userid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                for(int i=0;i<data.Count();i++)
                {
                    UserInfo= data[i].Value;
                    EmpBudgetId = data[i].BudgetId;
                }
                CallEntity(UserInfo);
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        
        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

      
        async void CallEntity(string User)
        {
            try
            {
                string Url = BaseLink + "/api/ProductionSummary/GetEntity?PlantId=" + PlantId + "&&userId=" + User + "&&IsSysAdmin=" + sysadmin;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                EntityPicker.DataSource = data;
                EntityPicker.DisplayMemberPath = "UserName";
                EntityPicker.SelectionChanged += Entity_item_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }
     
        private void Entity_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EntityPicker.SelectedItem;
            EntityId = selected.Id;
            ItemEntry.Text = "";
            QuantityEntry.Text = "";
            CallItem(EntityId);
        }

        async void CallItem(string Entity)
        {
            try
            {
                string Url = BaseLink + path + "GetItemName?Entity=" + Entity+ "&BudgetId="+EmpBudgetId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ItemEntry.DataSource = data;
                ItemEntry.DisplayMemberPath = "ItemName";
                ItemEntry.SelectionChanged += Item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ItemEntry.SelectedItem;
            WasteMasterId = selected.MasterId;
            QuantityEntry.Text = "";
        }

        void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            if (Ip != null)
            {
                Ip.ToString();
            }

            var waste = new WasteTransactionModel();
            waste.AddedBy = Userid;
            waste.Date = Date;
            waste.EntityId = EntityId;
            waste.WasteMasterId = WasteMasterId;
            waste.Quantity =Qnty;
            waste.Remarks = Remarks;
            waste.AddedFromIP = Ip.ToString();
            DataToSave.Add(waste);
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (EntityId!=null && Date != null
                        && WasteMasterId != "" && Qnty!=null)
                    {
                        LoadData();
                        string urlx = BaseLink + path + "Create";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString()=="true")
                        {
                            DataToSave.Clear();
                            await DisplayAlert("Alert", "Saved Sucessfully !!", "Ok");
                            await Navigation.PushAsync(new WasteTransactionForm());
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
      
    }
}