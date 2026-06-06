using EssentialUIKit.Models;
using EssentialUIKit.Services;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class StitchMaster : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Userid, sysadmin, Date, PlantId, FromLocn, EntityId, path = "/api/ItemScan/";
        string ShiftId, Remarks, Grade, UserInfo, PurposeId, MovementMasterId;
        private DisplayOrientation _originalOrientation;
        public StitchMaster()
        {
            InitializeComponent();
            //SetLandscapeOrientation();
            this.Appearing += (s, e) =>
            {
                if (Device.RuntimePlatform == Device.Android ||
                    Device.RuntimePlatform == Device.iOS)
                {
                    DependencyService.Get<IOrientationService>().SetLandscape();
                }
            };

            // Reset to portrait when page disappears (optional)
            this.Disappearing += (s, e) =>
            {
                if (Device.RuntimePlatform == Device.Android ||
                    Device.RuntimePlatform == Device.iOS)
                {
                    // Only reset if you want portrait for other pages
                    // DependencyService.Get<IOrientationService>().SetPortrait();
                }
            };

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

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            //PlantLbl.Text = Pname;
            //CallUserInfo();
            Callshift();
            Callcolor();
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
        async void Callshift()
        {
            try
            {
                string Url = BaseLink + path + "GetShift?PlantId=" + PlantId;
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

        async void Callcolor()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetShift";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                colorlist.ItemsSource = data;
                colorlist.SelectionChanged += Colorlist_ItemSelected;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Colorlist_ItemSelected(object sender, SelectionChangedEventArgs e)
        {
            var selected = (Default2)colorlist.SelectedItem;
            if (selected != null) 
            {
                PassButton.BackgroundColor = Color.Red;
            }

        }



        /* private async void SubmitBtn_Clicked(object sender, EventArgs e)
         {
             try
             {
                 if (string.IsNullOrEmpty(ShiftId))
                 {
                     await DisplayAlert("Alert", "Please select Shift", "OK");
                     return;
                 }
                 string Url = BaseLink + path + "InsertStitchMaster?PlantId=" + PlantId + "&ShiftId=" + ShiftId + "&UserId=" + Userid;
                 var response = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetAsync();
                 if (response.StatusCode == System.Net.HttpStatusCode.OK)
                 {
                     await DisplayAlert("Success", "Stitch Master Created Successfully", "OK");
                     await Navigation.PopAsync();
                 }
                 else
                 {
                     await DisplayAlert("Alert", "Failed to create Stitch Master", "OK");
                 }
             }
             catch (Exception ex)
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", ex.Message, "OK");
                 });
             }
         }*/
    }
}