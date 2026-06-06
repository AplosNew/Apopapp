using EssentialUIKit.Models;
using EssentialUIKit.ViewModels;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using Rg.Plugins.Popup.Services;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Telegram.Bot.Types;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static EssentialUIKit.Models.EmpOTInfo;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class InControl : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson,Location, ResponsiblePersonID, status;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, path = "/api/ItemScan/";
        List<ProcessService> DataToSave = new List<ProcessService>();
        List<ProcessServiceTest> DataToSaveTest = new List<ProcessServiceTest>();
        public InControl()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

            // Date = DateTime.Now.ToString("yyyy-MMM-dd");
            // date.Text = Date;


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

           
            callGroupId();
           // CallAssignedTo();
           // CallIDSelect();
            Calllocation();
            CallUserInfo();
            GradePicker.SelectionChanged += grade_select;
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

        private void grade_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = GradePicker.SelectedItem;
            status = selected.ToString();
        }

        async void CallEntity(string user)
        {
            try
            {
                string Url = BaseLink + produrl + "GetEntity?PlantId=" + PlantId + "&userId=" + user + "&IsSysAdmin=" + sysadmin;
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
        }

        async void Callshift(string Group)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetShift?GroupId=" + Group;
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

      
        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;
            shiftname = selected.Name;
        }

        async void Calllocation()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetLocation";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Locations>>();
                locationPicker.DataSource = data;
                locationPicker.DisplayMemberPath = "Location";
                locationPicker.SelectionChanged += location_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void location_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Locations)locationPicker.SelectedItem;
            Location = selected.Location;
        }

        async void callGroupId()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetUserGroup?EmpsysId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();

                group.DataSource = data;
                group.DisplayMemberPath = "Name";
                group.Margin = new Thickness(8, 3, 0, -3);
                group.SelectionChanged += ID_select;
                group.HeightRequest = 40;
                group.TextSize = 16;
                group.ShowBorder = true;
                group.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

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
            var selected = (Default2)group.SelectedItem;
            GroupId = selected.Value;
            GroupName = selected.Name;
            Callshift(GroupId);

        }
        #region Responsible Person

        /* async void CallAssignedTo()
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
                 IDPicker.SelectionChanged += ID2_select;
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

         private void ID2_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
         {
             var selected = (Default2)IDPicker.SelectedItem;
             var Id = selected.Value;
             var name = selected.Name;
             EmployeePicker.Text = name;
             ResponsiblePerson = Id;
         }*/


        #endregion Responsible Person

        private async void Button_Click(object sender, EventArgs e)
        {
            Date = ProductionDateEntry.Date.ToString("yyyy-MMM-dd");
            if (GroupId != null && Date != null)
            {

                GradePicker.SelectionChanged += grade_select;
                var current = Connectivity.NetworkAccess;
                await Navigation.PushAsync(new InControlReport(Date,ShiftId, GroupId,Location,EntityId, status));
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