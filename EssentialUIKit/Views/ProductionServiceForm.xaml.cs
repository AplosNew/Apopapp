using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static EssentialUIKit.Models.EmpOTInfo;
using System.Net;
using Rg.Plugins.Popup.Services;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ProductionServiceForm : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time,ip,ResponsiblePerson, ResponsiblePersonID;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date;
        List<ProcessService> DataToSave = new List<ProcessService>();
        List<ProcessServiceTest> DataToSaveTest = new List<ProcessServiceTest>();
        public ProductionServiceForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MMM-dd");
            ProductionDateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            ProductionDateEntry.MaximumDate = DateTime.Now;
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            produrl = "/api/ProductionSummary/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallDate();
            CallUserInfo();
            CallAssignedTo();
            CallIDSelect();
        }

        async void CallDate()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetDateFilter?Time=" + DateTime.Now.ToString("HH");
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                foreach (var item in data)
                {
                    if (item.Value != null)
                    {
                        int dat = Convert.ToInt32(item.Value);
                        ProductionDateEntry.Date = DateTime.Now.AddDays(dat);
                        Date = DateTime.Now.AddDays(dat).ToString("yyyy-MMM-dd");
                    }
                   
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

        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployee";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                EmployeePicker.DataSource = data;
                EmployeePicker.DisplayMemberPath = "Name";
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += Assigned_select;
                EmployeePicker.HeightRequest = 40;
                EmployeePicker.TextSize = 16;
                EmployeePicker.ShowBorder = true;
                EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Assigned_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            IDPicker.Text = Id;
            ResponsiblePerson = Id;
        }

        async void CallIDSelect()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployee";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                
                IDPicker.DataSource = data;
                IDPicker.DisplayMemberPath = "Value";
                IDPicker.Margin = new Thickness(8, 3, 0, -3);
                IDPicker.SelectionChanged += ID_select;
                IDPicker.HeightRequest = 40;
                IDPicker.TextSize = 16;
                IDPicker.ShowBorder = true;
                IDPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ID_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)IDPicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            EmployeePicker.Text = name;
            ResponsiblePerson = Id;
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

        async void Callshift(string ProcessIds)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetShifByProcess?ProcessId=" + ProcessIds;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ShiftPicker.DataSource = data;
                ShiftPicker.DisplayMemberPath = "Name";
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
            EntityName = selected.UserName;
            ProcessPicker.Text = "";
            Callprocess();
        }

        private void Process_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProcessPicker.SelectedItem;
            ProcessId = selected.Value;
            ProcessName = selected.Text;
            productionLevel = selected.ProductionBookingLevel;

            Callshift(ProcessId);

        }

        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
            shiftname = selected.Name;

        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MMM-dd");
            Date = e.NewDate.ToString("yyyy-MMM-dd");
        }


        void LoadData()
        {
            var scan = new ProcessService();
            scan.EntityID = EntityId;
            scan.ProcessID = ProcessId;
            scan.Entity = EntityName;
            scan.Process = ProcessName;
            scan.ResponsiblePersonID = IDPicker.Text.ToString();
            scan.ProductionDate = Date;
            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            scan.ShiftID = ShiftId;
            scan.shift = shiftname;
            DataToSave.Add(scan);
        }

        void LoadDataTest()
        {
            var scan = new ProcessServiceTest();
            scan.EntityID = EntityId;
            scan.ProcessID = ProcessId;
            scan.ProductionDate = Date;
            scan.ResponsiblePerson = ResponsiblePerson;
            scan.AddedBy = Userid;
            scan.AddedFromIP = ip;
            scan.ShiftID = ShiftId;
            DataToSaveTest.Add(scan);
        }


        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;
            /*await Navigation.PushAsync(new SalesReturn(null, Userid, ProcessId, EntityId));*/

            if (current == NetworkAccess.Internet)
            {
                submit.IsEnabled = false;
                if (ProcessPicker.SelectedValue != null && EntityPicker.SelectedValue != null && ShiftPicker.SelectedValue != null)
                {
                    LoadData();
                    //LoadDataTest();
                    //string urlx = BaseLink + "/api/DetentionAPI/PostProductionServiceTest";
                    string urlx = BaseLink + "/api/DetentionAPI/PostProductionService";
                    var clientx = new HttpClient();
                    clientx.BaseAddress = new Uri(urlx);
                    clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                    StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                    HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                    var resultx = await responsex.Content.ReadAsStringAsync();
                    var Md = JsonConvert.DeserializeObject(resultx);
                    if (Md.ToString().Contains("PS"))
                    {
                        DataToSave.Clear();
                        await Navigation.PushAsync(new SalesReturn(Md.ToString(), Userid, ProcessId, EntityId));
                        submit.IsEnabled = true;
                    }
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
                submit.IsEnabled = true;
            }
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                var result = await this.DisplayAlert("Alert!", "Do you really want to exit?", "Yes", "No");
                if (result)
                {
                    await Navigation.PushAsync(new HomePage());
                }// or anything else
            });
            return true;
        }

    }
}