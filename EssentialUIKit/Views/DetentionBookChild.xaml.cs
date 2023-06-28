using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using Plugin.Media;
using Plugin.Media.Abstractions;
using Rg.Plugins.Popup.Services;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing.Mobile;
using static EssentialUIKit.Models.EmpOTInfo;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DetentionBookChild : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, sysadmin, Date, PlantId, FromLocn, EntityId, ip, Valuedata, ponum, WkCenterId;
        string ShiftId, produrl, Remarks, Grade, UserInfo, ProcessId, productionid, WorkcenterId;
        string remarkss, reasion1, reasion1id, reasion2id, reasion3id, reasion4id, reasion1time, reasion2, reasion2time, reasion3, reasion3time, reasion4, reasion4time;
        List<ProcessServiceChild> DataToSave = new List<ProcessServiceChild>();
        public DetentionBookChild(string processId, string entityId, string shiftId)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var ID = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();
            ShiftId = shiftId;
            ProcessId = processId;
            EntityId = entityId;

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            //TimeEntry.Time = DateTime.Now.TimeOfDay;
            produrl = "/api/ProductionSummary/";
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = Pname;

            remark.TextChanged += Remarks_Change;
            reason1time.TextChanged += reason1time_Change;
            reason2time.TextChanged += reason2time_Change;
            reason3time.TextChanged += reason3time_Change;
            reason4time.TextChanged += reason4time_Change;
            callReasons();
            CallWorkCenter();
        }
        

       

        async void CallWorkCenter()
        {
            try
            {
                string Urlx = BaseLink + produrl + "GetWk?processID=" + ProcessId + "&&plantId=" + PlantId + "&EntityId=" + EntityId;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                WorkCenterPicker.DataSource = data;
                WorkCenterPicker.DisplayMemberPath = "Text";
                WorkCenterPicker.SelectionChanged += WkCenter_item_select;
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void WkCenter_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)WorkCenterPicker.SelectedItem;
            WkCenterId = selected.Value;

        }


        void value_textchnage(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Valuedata = newText;
        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        void reason1_Change(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)reason1.SelectedItem;
            reasion1id = selected.Value;
            reasion1 = selected.Name;
        }
        void reason1time_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            reasion1time = newText;
        }
        void reason2_Change(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)reason2.SelectedItem;
            reasion2id = selected.Value;
            reasion2 = selected.Name;
        }
        void reason2time_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            reasion2time = newText;
        }
        void reason3_Change(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)reason3.SelectedItem;
            reasion3id = selected.Value;
            reasion3 = selected.Name;
        }
        void reason3time_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            reasion3time = newText;
        }
        void reason4_Change(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)reason4.SelectedItem;
            reasion4id = selected.Value;
            reasion4 = selected.Name;
        }
        void reason4time_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            reasion4time = newText;
        }
        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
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
        async void callReasons()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetReason?ProcessId=" + ProcessId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                reason1.DataSource = data;
                reason2.DataSource = data;
                reason3.DataSource = data;
                reason4.DataSource = data;
                reason1.DisplayMemberPath = "Name";
                reason2.DisplayMemberPath = "Name";
                reason3.DisplayMemberPath = "Name";
                reason4.DisplayMemberPath = "Name";
                reason1.SelectionChanged += reason1_Change;
                reason2.SelectionChanged += reason2_Change;
                reason3.SelectionChanged += reason3_Change;
                reason4.SelectionChanged += reason4_Change;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        [Obsolete]
        private async void popupopen(object sender, EventArgs e)
        {
            await PopupNavigation.PushAsync(new ProductionCalculate(ProcessId, productionid));
        }


        void LoadData()
        {
            var scan = new ProcessServiceChild();
            scan.ProductionServiceId = productionid;
            scan.WorkcenterMasterId = WorkcenterId;
            scan.PO = ponum;
            scan.Value = Valuedata;
            scan.Remarks = Remarks;
            scan.Detention1 = reasion1id;
            scan.Detention1Time = reasion1time;
            scan.Detention2 = reasion2id;
            scan.Detention2Time = reasion2time;
            scan.Detention3 = reasion3id;
            scan.Detention3Time = reasion3time;
            scan.Detention4 = reasion4id;
            scan.Detention4Time = reasion4time;
            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            DataToSave.Add(scan);
        }

        private async void Button_Click(object sender, EventArgs e)
        {/*
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                submit.IsEnabled = false;
                if ()
                {*//*
                    LoadData();
                    string urlx = BaseLink + "/api/DetentionAPI/PostProductionServiceChild";
                    var clientx = new HttpClient();
                    clientx.BaseAddress = new Uri(urlx);
                    clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                    StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                    HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                    var resultx = await responsex.Content.ReadAsStringAsync();
                    var Md = JsonConvert.DeserializeObject(resultx);
                    if (Md.ToString().Contains("1"))
                    {
                        DataToSave.Clear();
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Save", "Data Save Successfully", "OK");
                        });
                        await Navigation.PushAsync(new SalesReturn(productionid, Userid, ProcessId, EntityId));
                        submit.IsEnabled = true;
                    }*//*
                }

                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "You have to choose required fields", "OK");
                    });
                    submit.IsEnabled = true;
                }

            }

            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                submit.IsEnabled = false;
            }*/
        }
     

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                var result = await this.DisplayAlert("Alert!", "Do you really want to exit?", "Yes", "No");
                if (result)
                {
                    await Navigation.PushAsync(new DetentionBook());
                }// or anything else
            });
            return true;
        }
    }
}