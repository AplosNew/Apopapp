using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using SQLite;
using Flurl.Http;
using System.Net.Http;
using Newtonsoft.Json;
using Xamarin.Essentials;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BarCodeMainForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, sysadmin,Date, PlantId, FromLocn, EntityId,path= "/api/ItemScan/";
        string ShiftId, Remarks, Grade,UserInfo, PurposeId, MovementMasterId;
        List<ItemScanData> DataToSave = new List<ItemScanData>();

        public BarCodeMainForm()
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
            DateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            DateEntry.MaximumDate = DateTime.Now;
            TimeEntry.Time = DateTime.Now.TimeOfDay;

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            
            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            
            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = Pname;
            CallUserInfo();            
            Callshift();
            RemarksEntry.TextChanged += Remarks_Change;
            GradePicker.SelectionChanged += grade_select;
        }

        async void CallUserInfo()
        {
            try
            {            
                string Url = BaseLink + "/api/EmpUtility/GetUserId?UserId=" + Userid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data.ToArray();
                var y = x[0].Value;
                UserInfo = y;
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

        private void grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = GradePicker.SelectedItem;
            Grade = selected.ToString();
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
            PurpEntry.Text = "";
            FromPicker.Text = "";
            ToPicker.Text = "";

            CallPurp(EntityId);
        }
    
        async void Callshift()
        {
            try
            {
                string Url =BaseLink+path+"GetShift?PlantId=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "Text";
                ShiftPicker.SelectionChanged += Shift_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
   
        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;           
        }

        async void CallFromLoc(string Entity,string Purp)
        {
            try
            {
                string Url =BaseLink+ path + "GetFromLoc?Entity="+Entity+"&Purp=" + Purp;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                FromPicker.DataSource = data;
                FromPicker.DisplayMemberPath = "Text";
                FromPicker.SelectionChanged += From_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
      
        private void From_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)FromPicker.SelectedItem;          
            FromLocn = selected.Text;
            CallToLoc(FromLocn);
        }

        async void CallToLoc(string From)
        {
            try
            {
                string Url = BaseLink + path + "GetToLoc?Entity="+EntityId+"&Purp=" +PurposeId+"&From=" + From;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ToPicker.DataSource = data;
                ToPicker.DisplayMemberPath = "Text";
                ToPicker.SelectionChanged += To_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void To_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ToPicker.SelectedItem;
            MovementMasterId = selected.Value;
        }

        async void CallPurp(string Entity)
        {
            try
            {
                string Url = BaseLink + path + "GetPurp?Entity=" + Entity;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                PurpEntry.DataSource = data;
                PurpEntry.DisplayMemberPath = "Text";
                PurpEntry.SelectionChanged += Purp_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Purp_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)PurpEntry.SelectedItem;
            PurposeId = selected.Value;
            FromPicker.Text = "";
            ToPicker.Text = "";

            CallFromLoc(EntityId, PurposeId);
        }

        void LoadData()
        {
            var scan = new ItemScanData();
            scan.AddedBy = Userid;
            scan.UpdatedBy = Userid;
            scan.WorkDate = Date;
            string Time= Date + " " + TimeEntry.Time.ToString(@"hh\:mm");
            scan.Time = Time;
            scan.ShiftId = ShiftId;
            scan.LocMasterId = MovementMasterId;
            scan.Grade = Grade;
            scan.PurposeId = PurposeId;
            scan.Remarks = Remarks;
            DataToSave.Add(scan);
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
                    if (EntityId!=null && Grade != null && MovementMasterId != null && Date != null
                        && ShiftId != null && PurposeId!=null)
                    {
                        LoadData();
                        string urlx = BaseLink + path + "SaveHeader";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md != null)
                        {
                            DataToSave.Clear();
                            await Navigation.PushAsync(new BarCodeScanForm(Md.ToString(),MovementMasterId,Userid));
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