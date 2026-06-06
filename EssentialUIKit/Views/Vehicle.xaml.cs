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
using Syncfusion.XForms.Border;
using Syncfusion.XForms.ComboBox;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class Vehicle : ContentPage
    {
        public SQLiteConnection conn;
        int Count = 0;
        string BaseLink, Passengers, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, ResponsiblePersonId, PurposeId , LocationId, ToLocationId , Remarks , MasterId;
        string LocationId1 , ToLocationId1 , LocationId2 , ToLocationId2 , LocationId3, ToLocationId3, LocationId4, ToLocationId4, LocationId5, ToLocationId5, LocationId6, ToLocationId6,
            LocationId7, ToLocationId7, LocationId8, ToLocationId8, LocationId9, ToLocationId9, LocationId10, ToLocationId10, LocationId11, ToLocationId11, LocationId12, ToLocationId12,
            LocationId13, ToLocationId13, LocationId14, ToLocationId14, LocationId15, ToLocationId15, LocationId16, ToLocationId16, LocationId17, ToLocationId17, LocationId18, ToLocationId18,
            LocationId19, ToLocationId19, LocationId20, ToLocationId20, LocationId21, ToLocationId21, LocationId22, ToLocationId22, LocationId23, ToLocationId23, LocationId24, ToLocationId24,
            LocationId25, ToLocationId25;
        string Remarks1, Remarks2, Remarks3, Remarks4 , Remarks5, Remarks6 , Remarks7, Remarks8 , Remarks9, Remarks10 , Remarks11, Remarks12 , Remarks13, Remarks14,
            Remarks15, Remarks16, Remarks17, Remarks18, Remarks19, Remarks20, Remarks21, Remarks22, Remarks23, Remarks24, Remarks25;

        List<VehicleChild> DataToSave = new List<VehicleChild>();
        public Vehicle(string VehicleRequisitionId , string passenger)
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            MasterId = VehicleRequisitionId;
            Passengers = passenger;

            PlantLbl.Text = "Plant:- " + Pname;
            CallLocation("");

            #region Remarks
            remarks.TextChanged += Remarks_Change;
            remarks1.TextChanged += Remarks1_Change;
            remarks2.TextChanged += Remarks2_Change;
            remarks3.TextChanged += Remarks3_Change;
            remarks4.TextChanged += Remarks4_Change;
            remarks5.TextChanged += Remarks5_Change;
            remarks6.TextChanged += Remarks6_Change;
            remarks7.TextChanged += Remarks7_Change;
            remarks8.TextChanged += Remarks8_Change;
            remarks9.TextChanged += Remarks9_Change;
            remarks10.TextChanged += Remarks10_Change;
            remarks11.TextChanged += Remarks11_Change;
            remarks12.TextChanged += Remarks12_Change;
            remarks13.TextChanged += Remarks13_Change;
            remarks14.TextChanged += Remarks14_Change;
            remarks15.TextChanged += Remarks15_Change;
            remarks16.TextChanged += Remarks16_Change;
            remarks17.TextChanged += Remarks17_Change;
            remarks18.TextChanged += Remarks18_Change;
            remarks19.TextChanged += Remarks19_Change;
            remarks20.TextChanged += Remarks20_Change;
            remarks21.TextChanged += Remarks21_Change;
            remarks22.TextChanged += Remarks22_Change;
            remarks23.TextChanged += Remarks23_Change;
            remarks24.TextChanged += Remarks24_Change;
            remarks25.TextChanged += Remarks25_Change;
            #endregion Remarks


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

        #region Remarks
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        void Remarks1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks1 = newText;
        }
        void Remarks2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks2 = newText;
        }
        void Remarks3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks3 = newText;
        }
        void Remarks4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks4 = newText;
        }
        void Remarks5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks5 = newText;
        }
        void Remarks6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks6 = newText;
        }
        void Remarks7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks7 = newText;
        }
        void Remarks8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks8 = newText;
        }
        void Remarks9_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks9 = newText;
        }
        void Remarks10_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks10 = newText;
        }
        void Remarks11_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks11 = newText;
        }
        void Remarks12_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks12 = newText;
        }
        void Remarks13_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks13 = newText;
        }
        void Remarks14_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks14 = newText;
        }
        void Remarks15_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks15 = newText;
        }
        void Remarks16_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks16 = newText;
        }
        void Remarks17_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks17 = newText;
        }
        void Remarks18_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks18 = newText;
        }
        void Remarks19_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks19 = newText;
        }
        void Remarks20_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks20 = newText;
        }
        void Remarks21_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks21 = newText;
        }
        void Remarks22_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks22 = newText;
        }
        void Remarks23_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks23 = newText;
        }
        void Remarks24_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks24 = newText;
        }
        void Remarks25_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks25 = newText;
        }


        #endregion Remarks

        #region Location
        async void CallLocation(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
               

                LocationPicker.DataSource = data;
                LocationPicker.DisplayMemberPath = "Name";
                LocationPicker.Margin = new Thickness(8, 3, 0, -3);
                LocationPicker.SelectionChanged += Location_item_select;
                LocationPicker.HeightRequest = 40;
                LocationPicker.TextSize = 16;
                LocationPicker.ShowBorder = true;
                LocationPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
            
        }

        private void Location_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)LocationPicker.SelectedItem;
            LocationId = selected.Value;

            CallToLocation(LocationId);
        }
        async void CallToLocation(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                

                ToLocationPicker.DataSource = data;
                ToLocationPicker.DisplayMemberPath = "Name";
                ToLocationPicker.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker.SelectionChanged += ToLocation_item_select;
                ToLocationPicker.HeightRequest = 40;
                ToLocationPicker.TextSize = 16;
                ToLocationPicker.ShowBorder = true;
                ToLocationPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker.SelectedItem;
            ToLocationId = selected.Value;
            LocationPicker1.IsEnabled = false;
            LocationPicker1.Text = selected.Name;
            LocationId1 = selected.Value;
            
            CallTolocation1(LocationId1);
        }

        async void CallTolocation1(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker1.DataSource = data;
                ToLocationPicker1.DisplayMemberPath = "Name";
                ToLocationPicker1.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker1.SelectionChanged += ToLocation1_item_select;
                ToLocationPicker1.HeightRequest = 40;
                ToLocationPicker1.TextSize = 16;
                ToLocationPicker1.ShowBorder = true;
                ToLocationPicker1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation1_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker1.SelectedItem;
            ToLocationId1 = selected.Value;
            LocationPicker2.IsEnabled = false;
            LocationPicker2.Text = selected.Name;
            LocationId2 = selected.Value;
            CallTolocation2(LocationId2);
        }

        async void CallTolocation2(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker2.DataSource = data;
                ToLocationPicker2.DisplayMemberPath = "Name";
                ToLocationPicker2.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker2.SelectionChanged += ToLocation2_item_select;
                ToLocationPicker2.HeightRequest = 40;
                ToLocationPicker2.TextSize = 16;
                ToLocationPicker2.ShowBorder = true;
                ToLocationPicker2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation2_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker2.SelectedItem;
            ToLocationId2 = selected.Value;
            LocationPicker3.IsEnabled = false;
            LocationPicker3.Text = selected.Name;
            LocationId3 = selected.Value;
            CallTolocation3(LocationId3);
        }

        async void CallTolocation3(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker3.DataSource = data;
                ToLocationPicker3.DisplayMemberPath = "Name";
                ToLocationPicker3.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker3.SelectionChanged += ToLocation3_item_select;
                ToLocationPicker3.HeightRequest = 40;
                ToLocationPicker3.TextSize = 16;
                ToLocationPicker3.ShowBorder = true;
                ToLocationPicker3.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation3_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker3.SelectedItem;
            ToLocationId3 = selected.Value;
            LocationPicker4.IsEnabled = false;
            LocationPicker4.Text = selected.Name;
            LocationId4 = selected.Value;
            CallTolocation4(LocationId4);
        }

        async void CallTolocation4(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker4.DataSource = data;
                ToLocationPicker4.DisplayMemberPath = "Name";
                ToLocationPicker4.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker4.SelectionChanged += ToLocation4_item_select;
                ToLocationPicker4.HeightRequest = 40;
                ToLocationPicker4.TextSize = 16;
                ToLocationPicker4.ShowBorder = true;
                ToLocationPicker4.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation4_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker4.SelectedItem;
            ToLocationId4 = selected.Value;
            LocationPicker5.IsEnabled = false;
            LocationPicker5.Text = selected.Name;
            LocationId5 = selected.Value;
            CallTolocation5(LocationId5);
        }

        async void CallTolocation5(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker5.DataSource = data;
                ToLocationPicker5.DisplayMemberPath = "Name";
                ToLocationPicker5.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker5.SelectionChanged += ToLocation5_item_select;
                ToLocationPicker5.HeightRequest = 40;
                ToLocationPicker5.TextSize = 16;
                ToLocationPicker5.ShowBorder = true;
                ToLocationPicker5.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation5_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker5.SelectedItem;
            ToLocationId5 = selected.Value;
            LocationPicker6.IsEnabled = false;
            LocationPicker6.Text = selected.Name;
            LocationId6 = selected.Value;
            CallTolocation6(LocationId6);
        }

        async void CallTolocation6(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker6.DataSource = data;
                ToLocationPicker6.DisplayMemberPath = "Name";
                ToLocationPicker6.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker6.SelectionChanged += ToLocation6_item_select;
                ToLocationPicker6.HeightRequest = 40;
                ToLocationPicker6.TextSize = 16;
                ToLocationPicker6.ShowBorder = true;
                ToLocationPicker6.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation6_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker6.SelectedItem;
            ToLocationId6 = selected.Value;
            LocationPicker7.IsEnabled = false;
            LocationPicker7.Text = selected.Name;
            LocationId7 = selected.Value;
            CallTolocation7(LocationId7);
        }



        async void CallTolocation7(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker7.DataSource = data;
                ToLocationPicker7.DisplayMemberPath = "Name";
                ToLocationPicker7.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker7.SelectionChanged += ToLocation7_item_select;
                ToLocationPicker7.HeightRequest = 40;
                ToLocationPicker7.TextSize = 16;
                ToLocationPicker7.ShowBorder = true;
                ToLocationPicker7.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation7_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker7.SelectedItem;
            ToLocationId7 = selected.Value;
            LocationPicker8.IsEnabled = false;
            LocationPicker8.Text = selected.Name;
            LocationId8 = selected.Value;
            CallTolocation8(LocationId8);
        }

        async void CallTolocation8(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker8.DataSource = data;
                ToLocationPicker8.DisplayMemberPath = "Name";
                ToLocationPicker8.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker8.SelectionChanged += ToLocation8_item_select;
                ToLocationPicker8.HeightRequest = 40;
                ToLocationPicker8.TextSize = 16;
                ToLocationPicker8.ShowBorder = true;
                ToLocationPicker8.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation8_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker8.SelectedItem;
            ToLocationId8 = selected.Value;
            LocationPicker9.IsEnabled = false;
            LocationPicker9.Text = selected.Name;
            LocationId9 = selected.Value;
            CallTolocation9(LocationId9);
        }

        async void CallTolocation9(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker9.DataSource = data;
                ToLocationPicker9.DisplayMemberPath = "Name";
                ToLocationPicker9.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker9.SelectionChanged += ToLocation9_item_select;
                ToLocationPicker9.HeightRequest = 40;
                ToLocationPicker9.TextSize = 16;
                ToLocationPicker9.ShowBorder = true;
                ToLocationPicker9.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation9_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker9.SelectedItem;
            ToLocationId9 = selected.Value;
            LocationPicker10.IsEnabled = false;
            LocationPicker10.Text = selected.Name;
            LocationId10 = selected.Value;
            CallTolocation10(LocationId10);
        }

        async void CallTolocation10(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker10.DataSource = data;
                ToLocationPicker10.DisplayMemberPath = "Name";
                ToLocationPicker10.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker10.SelectionChanged += ToLocation10_item_select;
                ToLocationPicker10.HeightRequest = 40;
                ToLocationPicker10.TextSize = 16;
                ToLocationPicker10.ShowBorder = true;
                ToLocationPicker10.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation10_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker10.SelectedItem;
            ToLocationId10 = selected.Value;
            LocationPicker11.IsEnabled = false;
            LocationPicker11.Text = selected.Name;
            LocationId11 = selected.Value;
            CallTolocation11(LocationId11);
        }



        async void CallTolocation11(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker11.DataSource = data;
                ToLocationPicker11.DisplayMemberPath = "Name";
                ToLocationPicker11.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker11.SelectionChanged += ToLocation11_item_select;
                ToLocationPicker11.HeightRequest = 40;
                ToLocationPicker11.TextSize = 16;
                ToLocationPicker11.ShowBorder = true;
                ToLocationPicker11.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation11_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker11.SelectedItem;
            ToLocationId11 = selected.Value;
            LocationPicker12.IsEnabled = false;
            LocationPicker12.Text = selected.Name;
            LocationId12 = selected.Value;
            CallTolocation2(LocationId12);
        }

        async void CallTolocation12(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker12.DataSource = data;
                ToLocationPicker12.DisplayMemberPath = "Name";
                ToLocationPicker12.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker12.SelectionChanged += ToLocation12_item_select;
                ToLocationPicker12.HeightRequest = 40;
                ToLocationPicker12.TextSize = 16;
                ToLocationPicker12.ShowBorder = true;
                ToLocationPicker12.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation12_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker12.SelectedItem;
            ToLocationId12 = selected.Value;
            LocationPicker13.IsEnabled = false;
            LocationPicker13.Text = selected.Name;
            LocationId13 = selected.Value;
            CallTolocation13(LocationId13);
        }

        async void CallTolocation13(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker13.DataSource = data;
                ToLocationPicker13.DisplayMemberPath = "Name";
                ToLocationPicker13.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker13.SelectionChanged += ToLocation13_item_select;
                ToLocationPicker13.HeightRequest = 40;
                ToLocationPicker13.TextSize = 16;
                ToLocationPicker13.ShowBorder = true;
                ToLocationPicker13.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation13_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker13.SelectedItem;
            ToLocationId13 = selected.Value;
            LocationPicker14.IsEnabled = false;
            LocationPicker14.Text = selected.Name;
            LocationId14 = selected.Value;
            CallTolocation14(LocationId14);
        }

        async void CallTolocation14(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker14.DataSource = data;
                ToLocationPicker14.DisplayMemberPath = "Name";
                ToLocationPicker14.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker14.SelectionChanged += ToLocation14_item_select;
                ToLocationPicker14.HeightRequest = 40;
                ToLocationPicker14.TextSize = 16;
                ToLocationPicker14.ShowBorder = true;
                ToLocationPicker14.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation14_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker14.SelectedItem;
            ToLocationId14 = selected.Value;
            LocationPicker15.IsEnabled = false;
            LocationPicker15.Text = selected.Name;
            LocationId15 = selected.Value;
            CallTolocation15(LocationId15);
        }

        async void CallTolocation15(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker15.DataSource = data;
                ToLocationPicker15.DisplayMemberPath = "Name";
                ToLocationPicker15.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker15.SelectionChanged += ToLocation15_item_select;
                ToLocationPicker15.HeightRequest = 40;
                ToLocationPicker15.TextSize = 16;
                ToLocationPicker15.ShowBorder = true;
                ToLocationPicker15.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation15_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker15.SelectedItem;
            ToLocationId15 = selected.Value;
            LocationPicker16.IsEnabled = false;
            LocationPicker16.Text = selected.Name;
            LocationId16 = selected.Value;
            CallTolocation16(LocationId16);
        }

        async void CallTolocation16(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker16.DataSource = data;
                ToLocationPicker16.DisplayMemberPath = "Name";
                ToLocationPicker16.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker16.SelectionChanged += ToLocation16_item_select;
                ToLocationPicker16.HeightRequest = 40;
                ToLocationPicker16.TextSize = 16;
                ToLocationPicker16.ShowBorder = true;
                ToLocationPicker16.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation16_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker16.SelectedItem;
            ToLocationId16 = selected.Value;
            LocationPicker17.IsEnabled = false;
            LocationPicker17.Text = selected.Name;
            LocationId17 = selected.Value;
            CallTolocation17(LocationId17);
        }



        async void CallTolocation17(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker17.DataSource = data;
                ToLocationPicker17.DisplayMemberPath = "Name";
                ToLocationPicker17.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker17.SelectionChanged += ToLocation17_item_select;
                ToLocationPicker17.HeightRequest = 40;
                ToLocationPicker17.TextSize = 16;
                ToLocationPicker17.ShowBorder = true;
                ToLocationPicker17.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation17_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker17.SelectedItem;
            ToLocationId17 = selected.Value;
            LocationPicker18.IsEnabled = false;
            LocationPicker18.Text = selected.Name;
            LocationId18 = selected.Value;
            CallTolocation18(LocationId18);
        }

        async void CallTolocation18(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker18.DataSource = data;
                ToLocationPicker18.DisplayMemberPath = "Name";
                ToLocationPicker18.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker18.SelectionChanged += ToLocation18_item_select;
                ToLocationPicker18.HeightRequest = 40;
                ToLocationPicker18.TextSize = 16;
                ToLocationPicker18.ShowBorder = true;
                ToLocationPicker18.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation18_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker18.SelectedItem;
            ToLocationId18 = selected.Value;
            LocationPicker19.IsEnabled = false;
            LocationPicker19.Text = selected.Name;
            LocationId19 = selected.Value;
            CallTolocation19(LocationId19);
        }

        async void CallTolocation19(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker19.DataSource = data;
                ToLocationPicker19.DisplayMemberPath = "Name";
                ToLocationPicker19.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker19.SelectionChanged += ToLocation19_item_select;
                ToLocationPicker19.HeightRequest = 40;
                ToLocationPicker19.TextSize = 16;
                ToLocationPicker19.ShowBorder = true;
                ToLocationPicker19.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation19_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker19.SelectedItem;
            ToLocationId19 = selected.Value;
            LocationPicker20.IsEnabled = false;
            LocationPicker20.Text = selected.Name;
            LocationId20 = selected.Value;
            CallTolocation20(LocationId20);
        }

        async void CallTolocation20(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker20.DataSource = data;
                ToLocationPicker20.DisplayMemberPath = "Name";
                ToLocationPicker20.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker20.SelectionChanged += ToLocation20_item_select;
                ToLocationPicker20.HeightRequest = 40;
                ToLocationPicker20.TextSize = 16;
                ToLocationPicker20.ShowBorder = true;
                ToLocationPicker20.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation20_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker20.SelectedItem;
            ToLocationId20 = selected.Value;
            LocationPicker21.IsEnabled = false;
            LocationPicker21.Text = selected.Name;
            LocationId21 = selected.Value;
            CallTolocation21(LocationId21);
        }


        async void CallTolocation21(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker21.DataSource = data;
                ToLocationPicker21.DisplayMemberPath = "Name";
                ToLocationPicker21.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker21.SelectionChanged += ToLocation21_item_select;
                ToLocationPicker21.HeightRequest = 40;
                ToLocationPicker21.TextSize = 16;
                ToLocationPicker21.ShowBorder = true;
                ToLocationPicker21.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation21_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker21.SelectedItem;
            ToLocationId21 = selected.Value;
            LocationPicker22.IsEnabled = false;
            LocationPicker22.Text = selected.Name;
            LocationId22 = selected.Value;
            CallTolocation22(LocationId22);
        }

        async void CallTolocation22(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker22.DataSource = data;
                ToLocationPicker22.DisplayMemberPath = "Name";
                ToLocationPicker22.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker22.SelectionChanged += ToLocation22_item_select;
                ToLocationPicker22.HeightRequest = 40;
                ToLocationPicker22.TextSize = 16;
                ToLocationPicker22.ShowBorder = true;
                ToLocationPicker22.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation22_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker22.SelectedItem;
            ToLocationId22 = selected.Value;
            LocationPicker23.IsEnabled = false;
            LocationPicker23.Text = selected.Name;
            LocationId23 = selected.Value;
            CallTolocation23(LocationId23);
        }

        async void CallTolocation23(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker23.DataSource = data;
                ToLocationPicker23.DisplayMemberPath = "Name";
                ToLocationPicker23.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker23.SelectionChanged += ToLocation23_item_select;
                ToLocationPicker23.HeightRequest = 40;
                ToLocationPicker23.TextSize = 16;
                ToLocationPicker23.ShowBorder = true;
                ToLocationPicker23.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation23_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker3.SelectedItem;
            ToLocationId23 = selected.Value;
            LocationPicker24.IsEnabled = false;
            LocationPicker24.Text = selected.Name;
            LocationId24 = selected.Value;
            CallTolocation24(LocationId24);
        }

        async void CallTolocation24(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker24.DataSource = data;
                ToLocationPicker24.DisplayMemberPath = "Name";
                ToLocationPicker24.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker24.SelectionChanged += ToLocation24_item_select;
                ToLocationPicker24.HeightRequest = 40;
                ToLocationPicker24.TextSize = 16;
                ToLocationPicker24.ShowBorder = true;
                ToLocationPicker24.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation24_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker24.SelectedItem;
            ToLocationId24 = selected.Value;
            LocationPicker25.IsEnabled = false;
            LocationPicker25.Text = selected.Name;
            LocationId25 = selected.Value;
            CallTolocation25(LocationId25);
        }

        async void CallTolocation25(string ID)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleLocation?ID=" + ID;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();


                ToLocationPicker25.DataSource = data;
                ToLocationPicker25.DisplayMemberPath = "Name";
                ToLocationPicker25.Margin = new Thickness(8, 3, 0, -3);
                ToLocationPicker25.SelectionChanged += ToLocation25_item_select;
                ToLocationPicker25.HeightRequest = 40;
                ToLocationPicker25.TextSize = 16;
                ToLocationPicker25.ShowBorder = true;
                ToLocationPicker25.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void ToLocation25_item_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)ToLocationPicker25.SelectedItem;
            ToLocationId25 = selected.Value;
        }
        #endregion Location


        async void LoadData()
        {

            #region Data To Save
            if (LocationId != null && ToLocationId != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId;
                    scan.ToLocationId = ToLocationId;
                    scan.Remarks = Remarks;
                    if(Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }
           
            if (LocationId1 != null && ToLocationId1 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId1;
                    scan.ToLocationId = ToLocationId1;
                    scan.Remarks = Remarks1;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId2 != null && ToLocationId2 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId2;
                    scan.ToLocationId = ToLocationId2;
                    scan.Remarks = Remarks2;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId3 != null && ToLocationId3 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId3;
                    scan.ToLocationId = ToLocationId3;
                    scan.Remarks = Remarks3;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId4 != null && ToLocationId4 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId4;
                    scan.ToLocationId = ToLocationId4;
                    scan.Remarks = Remarks4;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId5 != null && ToLocationId5 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId5;
                    scan.ToLocationId = ToLocationId5;
                    scan.Remarks = Remarks5;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId6 != null && ToLocationId6 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId6;
                    scan.ToLocationId = ToLocationId6;
                    scan.Remarks = Remarks6;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId7 != null && ToLocationId7 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId7;
                    scan.ToLocationId = ToLocationId7;
                    scan.Remarks = Remarks7;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId8 != null && ToLocationId8 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId8;
                    scan.ToLocationId = ToLocationId8;
                    scan.Remarks = Remarks8;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId9 != null && ToLocationId9 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId9;
                    scan.ToLocationId = ToLocationId9;
                    scan.Remarks = Remarks9;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }


            if (LocationId10 != null && ToLocationId10 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId10;
                    scan.ToLocationId = ToLocationId10;
                    scan.Remarks = Remarks10;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }
           

            if (LocationId11 != null && ToLocationId11 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId11;
                    scan.ToLocationId = ToLocationId11;
                    scan.Remarks = Remarks11;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId12 != null && ToLocationId12 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId12;
                    scan.ToLocationId = ToLocationId12;
                    scan.Remarks = Remarks12;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId13 != null && ToLocationId13 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId13;
                    scan.ToLocationId = ToLocationId13;
                    scan.Remarks = Remarks13;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId14 != null && ToLocationId14 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId14;
                    scan.ToLocationId = ToLocationId14;
                    scan.Remarks = Remarks14;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId15 != null && ToLocationId15 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId5;
                    scan.ToLocationId = ToLocationId5;
                    scan.Remarks = Remarks5;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId16 != null && ToLocationId16 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId16;
                    scan.ToLocationId = ToLocationId16;
                    scan.Remarks = Remarks16;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId17 != null && ToLocationId17 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId17;
                    scan.ToLocationId = ToLocationId17;
                    scan.Remarks = Remarks17;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId18 != null && ToLocationId18 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId18;
                    scan.ToLocationId = ToLocationId18;
                    scan.Remarks = Remarks18;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId19 != null && ToLocationId19 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId19;
                    scan.ToLocationId = ToLocationId19;
                    scan.Remarks = Remarks19;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }


            if (LocationId20 != null && ToLocationId20 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId20;
                    scan.ToLocationId = ToLocationId20;
                    scan.Remarks = Remarks20;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }
           
            if (LocationId21 != null && ToLocationId21 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId21;
                    scan.ToLocationId = ToLocationId21;
                    scan.Remarks = Remarks21;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId22 != null && ToLocationId22 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId22;
                    scan.ToLocationId = ToLocationId22;
                    scan.Remarks = Remarks22;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId23 != null && ToLocationId23 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId23;
                    scan.ToLocationId = ToLocationId23;
                    scan.Remarks = Remarks23;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId24 != null && ToLocationId24 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId24;
                    scan.ToLocationId = ToLocationId24;
                    scan.Remarks = Remarks24;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            if (LocationId25 != null && ToLocationId25 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new VehicleChild();
                    scan.VehicleMovementRequisitionId = MasterId;
                    scan.FromLocationId = LocationId25;
                    scan.ToLocationId = ToLocationId25;
                    scan.Remarks = Remarks25;
                    if (Passengers == "0")
                    {
                        scan.WithoutPassenger = "true";
                    }
                    else
                    {
                        scan.WithoutPassenger = "false";
                    }
                    scan.AddedBy = UserId;
                    scan.AddedFromIp = ip;
                    DataToSave.Add(scan);

                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                    });
                }
            }

            #endregion Data To Save

        }

        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (LocationId != null && ToLocationId != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostVehicleRequisitionChild";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Convert.ToInt32(Md) > 0)
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new MyAppHomePage());
                            submit.IsEnabled = false;
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            submit.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        submit.IsEnabled = true;
                    });
                }
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    submit.IsEnabled = true;
                });
            }
        }

        private  void ImageButton_Clicked(object sender, EventArgs e)
        {
            Count++;

            if(Count == 1)
            {
                view2.IsVisible = true;
                Fview2.IsVisible = true;
            }

            if (Count == 2)
            {
                view3.IsVisible = true;
                Fview3.IsVisible = true;
            }

            if (Count == 3)
            {
                view4.IsVisible = true;
                Fview4.IsVisible = true;
            }

            if (Count == 4)
            {
                view5.IsVisible = true;
                Fview5.IsVisible = true;
            }

            if (Count == 5)
            {
                view6.IsVisible = true;
                Fview6.IsVisible = true;
            }

            if (Count == 6)
            {
                view7.IsVisible = true;
                Fview7.IsVisible = true;
            }

            if (Count == 7)
            {
                view8.IsVisible = true;
                Fview8.IsVisible = true;
            }

            if (Count == 8)
            {
                view9.IsVisible = true;
                Fview9.IsVisible = true;
            }

            if (Count == 9)
            {
                view10.IsVisible = true;
                Fview10.IsVisible = true;
            }

            if (Count == 10)
            {
                view11.IsVisible = true;
                Fview11.IsVisible = true;
            }

            if (Count == 11)
            {
                view12.IsVisible = true;
                Fview12.IsVisible = true;
            }

            if (Count == 12)
            {
                view13.IsVisible = true;
                Fview13.IsVisible = true;
            }


            if (Count == 13)
            {
                view14.IsVisible = true;
                Fview14.IsVisible = true;
            }

            if (Count == 14)
            {
                view15.IsVisible = true;
                Fview15.IsVisible = true;
            }

            if (Count == 15)
            {
                view16.IsVisible = true;
                Fview16.IsVisible = true;
            }

            if (Count == 16)
            {
                view17.IsVisible = true;
                Fview17.IsVisible = true;
            }

            if (Count == 17)
            {
                view18.IsVisible = true;
                Fview18.IsVisible = true;
            }

            if (Count == 18)
            {
                view19.IsVisible = true;
                Fview19.IsVisible = true;
            }

            if (Count == 19)
            {
                view20.IsVisible = true;
                Fview20.IsVisible = true;
            }

            if (Count == 20)
            {
                view21.IsVisible = true;
                Fview21.IsVisible = true;
            }

            if (Count == 21)
            {
                view22.IsVisible = true;
                Fview22.IsVisible = true;
            }

            if (Count == 22)
            {
                view23.IsVisible = true;
                Fview23.IsVisible = true;
            }

            if (Count == 23)
            {
                view24.IsVisible = true;
                Fview24.IsVisible = true;
            }

            if (Count == 24)
            {
                view25.IsVisible = true;
                Fview25.IsVisible = true;
            }

        }


    }
}