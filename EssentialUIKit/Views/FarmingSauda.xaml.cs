using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Pickers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using Xamarin.Essentials;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using System.Net.Http;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class FarmingSauda : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Date, ICSId, LocationId, FarmerId;
        string FarmUrl = "/api/BookingSauda/",CustomerId,ValDate,CropPlanningId;
        List<FarmingModel> DataToSave = new List<FarmingModel>();

        public FarmingSauda()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<FarmingCropPIdModel>();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            Date = System.DateTime.Now.ToString("yyyy-MM-dd");
            ValDate= System.DateTime.Now.AddDays(2).ToString("yyyy-MM-dd");
            TimeEntry.Time = System.DateTime.Now.TimeOfDay;
            ValidationDateEntry.Date =Convert.ToDateTime(ValDate);
                        
            CallLocation();
            CallICS();
            CallCustomer();
        }


        async void CallLocation()
        {
            try {
                string Url = BaseLink + FarmUrl + "GetLocation";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<GetFarmModel>>();
                LocationPicker.DataSource = data;
                LocationPicker.DisplayMemberPath = "Location";
                LocationPicker.SelectionChanged += Location_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        private void Location_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (GetFarmModel)LocationPicker.SelectedItem;
            var Val = selected.Id;
            LocationId = Val;
        }

        async void CallICS()
        {
            try
            {
                string Url = BaseLink + FarmUrl + "GetICS";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<GetFarmModel>>();
                ICSMasterPicker.DataSource = data;
                ICSMasterPicker.DisplayMemberPath = "Name";
                ICSMasterPicker.SelectionChanged += ICS_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }


        private void ICS_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (GetFarmModel)ICSMasterPicker.SelectedItem;
            var Val = selected.Id;
            ICSId = Val;
            FarmerPicker.Text = "";
            CropPlanningPicker.Text = "";
            CallCropPlan();
            CallFarmer();
        }

        async void CallCustomer()
        {
            try
            {
                string url = BaseLink + FarmUrl + "GetCustomers";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<GetFarmModel>>();
                CustomerPicker.DataSource = data;
                CustomerPicker.DisplayMemberPath = "Text";
                CustomerPicker.Margin = new Thickness(8, 3, 0, -3);
                CustomerPicker.SelectionChanged += Customer_select;
                CustomerPicker.HeightRequest = 40;
                CustomerPicker.TextSize = 16;
                CustomerPicker.ShowBorder = true;
                CustomerPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Customer_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (GetFarmModel)CustomerPicker.SelectedItem;        
            CustomerId = selected.Value;
        }

        async void CallCropPlan()
        {
            try
            {
                string Url = BaseLink + FarmUrl + "GetCropPlanning?IcsId=" + ICSId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<FarmingModel>>();
                CropPlanningPicker.DataSource = data;
                CropPlanningPicker.DisplayMemberPath = "CropPlanningName";
                CropPlanningPicker.SelectionChanged += CropPlan_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void CropPlan_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (FarmingModel)CropPlanningPicker.SelectedItem;
            var Val = selected.CropPlanningId;
            CropPlanningId = Val;
        }

        async void CallFarmer()
        {
            try
            {
                string Url = BaseLink + FarmUrl + "GetFarmer?IcsId=" + ICSId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<FarmingModel>>();
                FarmerPicker.DataSource = data;
                FarmerPicker.DisplayMemberPath = "FarmerName";
                FarmerPicker.Margin = new Thickness(8, 3, 0, -3);
                FarmerPicker.HeightRequest = 40;
                FarmerPicker.TextSize = 16;
                FarmerPicker.ShowBorder = true;
                FarmerPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                FarmerPicker.SelectionChanged += Farmer_Select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Farmer_Select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (FarmingModel)FarmerPicker.SelectedItem;
            var Val = selected.FarmerId;
            FarmerId = Val;
        }

        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void ValDateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            ValDate = e.OldDate.ToString("yyyy-MM-dd");
            ValDate = e.NewDate.ToString("yyyy-MM-dd");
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

        private void InsertInDb()
        {
            try
            {
                var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserName = Info.SingleOrDefault();

                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                if (Ip != null)
                {
                    Ip.ToString();
                }

                var frm = new FarmingModel();
                frm.AddedBy = UserName;
                frm.AddedDate = DateTime.Now.ToString();
                frm.AddedFromIP = Ip.ToString();
                frm.IsApproved = "false";
                frm.IsConfirmed = "false";
                frm.IsPayment = "false";
                frm.IsVoucher = "false";
                frm.Date = Date;
                frm.Time = TimeEntry.Time.ToString();
                frm.LocationId = LocationId;
                frm.CustomerId = CustomerId;
                frm.CropPlanningId = CropPlanningId;
                frm.ValidationDate = ValDate;
                DataToSave.Add(frm);
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (LocationId != null && CropPlanningId != null && Date != null
                          && ICSId != null && FarmerId != null && CustomerId != null && ValDate != null)
                    {
                        InsertInDb();
                        string urlx = BaseLink + FarmUrl + "Create";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md != null)
                        {
                            FarmingCropPIdModel frm = new FarmingCropPIdModel();
                            var IDx = (from y in conn.Table<FarmingCropPIdModel>() select y.Id).ToList();
                            var z = IDx.Count();
                            if (z == 1)
                            {
                                var val = IDx.FirstOrDefault();
                                frm.cropPlanningId = CropPlanningId;
                                frm.sodaBookingId = Md.ToString();
                                frm.Id = val;
                                conn.Update(frm);
                            }
                            else
                            {
                                frm.cropPlanningId = CropPlanningId;
                                frm.sodaBookingId = Md.ToString();
                                conn.Insert(frm);
                            }
                            await Navigation.PushAsync(new FarmingSaudaDetail());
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