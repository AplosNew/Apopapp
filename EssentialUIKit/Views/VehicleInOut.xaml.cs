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
    public partial class VehicleInOut : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId;
        public VehicleInOut()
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

            CallStart();
            CallEnd();

            Startlist.SelectionChanged += DataGrid_selectedChange;
            Endlist.SelectionChanged += DataGrid2_selectedChange;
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

        async void CallStart()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleOutlist";
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<VehicleOutin>>(result);
                Startlist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        async void CallEnd()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehiclInlist";
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<VehicleOutin>>(result);
                Endlist.ItemsSource = ResultList;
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

                VehicleOutin row = (VehicleOutin)Startlist.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new VehicleInOutEntry(row.VehicleAllocationId,row.FromDate,row.ToDate,row.FromTime,row.ToTime,row.VehicleNumber,row.DriverName,null,row.AppliedId));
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

        private async void DataGrid2_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                VehicleOutin row = (VehicleOutin)Endlist.SelectedItem;
                if (row != null)
                {
                    await Navigation.PushAsync(new VehicleInOutEntry(row.VehicleAllocationId, row.FromDate, row.ToDate, row.FromTime, row.ToTime, row.VehicleNumber, row.DriverName,row.VIOId,row.AppliedId));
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


        private void End_Clicked(object sender, EventArgs e)
        {
            End.TextColor = Color.LightGreen;
            start.TextColor = Color.White;
            Startlist.IsVisible = false;
            Endlist.IsVisible = true;
        }

        private void Start_Clicked(object sender, EventArgs e)
        {
            start.TextColor = Color.LightGreen;
            End.TextColor = Color.White;
            Endlist.IsVisible = false;
            Startlist.IsVisible = true;
        }


        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new HomePage());

            });
            return true;
        }
    }
}