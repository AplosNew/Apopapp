using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using Xamarin.Essentials;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
[assembly: Dependency(typeof(SQliteDroid))]
namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class EmpWiseProduction : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, CompanyId, ShiftId,WkCentername, UserInfo;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, WkCenterId;
       
        public EmpWiseProduction()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<DailyProductionWkCenter>();
            conn.CreateTable<ProdLevelModel>();

            var ID = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            var CID = (from y in conn.Table<ButtonHiderCounter>() select y.CompanyId).ToList();
            CompanyId = CID.SingleOrDefault();

            ProductionDateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            ProductionDateEntry.MaximumDate = DateTime.Now;
            Date = DateTime.Now.ToString("yyyy-MM-dd");

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl .Text = "Plant:- " + Pname;
            produrl = "/api/ProductionSummary/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallUserInfo();
            Callshift();
            
        }

        async void CallUserInfo()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetUserId?UserId=" + Userid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {                
                    var x = data.ToArray();
                    var y = x[0].Value;
                    UserInfo = y;
                    CallEntity(UserInfo);
                }
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        async void CallWorkCenter()
        {
            try
            {
                string Urlx = BaseLink + produrl + "GetWk?processID=" + ProcessId + "&&plantId=" + PlantId + "&&EntityId=" + EntityId;
                var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                WorkCenterPicker.DataSource = data;
                WorkCenterPicker.DisplayMemberPath = "Text";
                WorkCenterPicker.SelectionChanged += WkCenter_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void WkCenter_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)WorkCenterPicker.SelectedItem;
            WkCenterId = selected.Value;
            WkCentername = selected.Text;
                       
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
   
        async void Callprocess()
        {
            try
            {
                string Url = BaseLink + produrl + "GetProcess?IsSysAdmin=" + sysadmin + "&userId=" + UserInfo + "&EntityId=" + EntityId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ProcessPicker.DataSource = data;
                ProcessPicker.DisplayMemberPath = "Text";
                ProcessPicker.SelectionChanged += Process_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void Callshift()
        {
            try
            {
                string Url = BaseLink + "/api/ItemScan/GetShift?PlantId=" + PlantId;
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

        async void CallEntity(string user)
        {
            try
            {
                string Url = BaseLink + produrl + "GetEntity?PlantId=" + PlantId + "&&userId=" + user + "&&IsSysAdmin=" + sysadmin;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                EntityPicker.DataSource = data;
                EntityPicker.DisplayMemberPath = "UserName";
                EntityPicker.SelectionChanged += Entity_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Entity_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EntityPicker.SelectedItem;
            EntityId = selected.Id;
            EntityName = selected.UserName;
            ProcessPicker.Text = "";
            Callprocess();
        }

        private void Process_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProcessPicker.SelectedItem;
            ProcessId = selected.Value;
            ProcessName = selected.Text;
            WorkCenterPicker.Text = "";
            CallWorkCenter();

        }

        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
            shiftname = selected.Text;

        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void InsertInDb()
        {
            try { 
            EntityModel ent = new EntityModel();
            var ID = (from y in conn.Table<EntityModel>() select y.Id).ToList();
            var x = ID.Count();
            if (x == 1)
            {
                var val = ID.FirstOrDefault();
                ent.entityid = EntityId;
                ent.EntName = EntityName;
                ent.Id = val;
                ent.ProcessId = ProcessId;
                ent.ProcessName = ProcessName;
                ent.ShiftId = ShiftId;
                ent.ProductionDate = Date;
                ent.Shiftname = shiftname;
                conn.Update(ent);
            }

            else
            {
                ent.entityid = EntityId;
                ent.ShiftId = ShiftId;
                ent.ProcessId = ProcessId;
                ent.ProcessName = ProcessName;
                ent.Shiftname = shiftname;
                ent.ProductionDate = Date;
                ent.EntName = EntityName;
                conn.Insert(ent);
            }

                if (WkCenterId != null && WkCentername != null)
                {
                    DailyProductionWkCenter dwk = new DailyProductionWkCenter();

                    var Id = (from y in conn.Table<DailyProductionWkCenter>() select y.Id).ToList();
                    var xy = Id.Count();
                    if (xy == 1)
                    {
                        var val = Id.FirstOrDefault();
                        dwk.WkCenterId = WkCenterId;
                        dwk.WkCenterName = WkCentername;
                        dwk.Id = val;
                        conn.Update(dwk);
                    }

                    else
                    {
                        dwk.WkCenterId = WkCenterId;
                        dwk.WkCenterName = WkCentername;
                        conn.Insert(dwk);
                    }
                }


            }
            catch(Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private async void Button_Click(object sender, EventArgs e)
        {
            try {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {

                    if (ProcessId != null && EntityId != null && WkCenterId != null && ShiftId != null)
                    {
                        InsertInDb();
                        await Navigation.PushAsync(new EmpWiseProdDetail());
                    }

                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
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
            catch(Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }

        }
    }
}