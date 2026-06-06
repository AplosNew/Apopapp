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

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleCreationandStatus : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId;
        public VehicleCreationandStatus()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            UserId = IDy.SingleOrDefault();

            CallCreation();
            CallStatus();

            Creationlist.SelectionChanged += DataGrid_selectedChange;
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

        async void CallCreation()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleCreations?EmpsysId=" + UserId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<VehicleCreations>>(result);
                Creationlist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallStatus()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehiclestatus?EmpsysId=" + UserId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<VehicleStatus>>(result);
                Statuslist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            { 
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        private async void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                VehicleCreations row = (VehicleCreations)Creationlist.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new VehicleCreation(row.Id , row.FromDate , row.ToDate , row.FromTime , row.ToTime,row.PersonalOfficial,row.Name,row.NumberOfPassengers,row.PurposeId, row.Purpose,row.EmployeeName,row.ResponsiblePersonCode,row.Remarks,row.SelectedApprovePerson,row.PurposeResponsibleId));
                }
                else
                {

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

        private async void ImageButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehicleCreation(null,null,null,null,null,null,null,null,null,null,null,null,null,null,null));
        }

        private void Status_Clicked(object sender, EventArgs e)
        {
            status.TextColor = Color.LightGreen;
            creations.TextColor = Color.White;
            Creationlist.IsVisible = false;
            Statuslist.IsVisible = true;
        }

        private  void Creation_Clicked(object sender, EventArgs e)
        {
            creations.TextColor = Color.LightGreen;
            status.TextColor = Color.White;
            Statuslist.IsVisible = false;
            Creationlist.IsVisible = true;
        }
    }
}