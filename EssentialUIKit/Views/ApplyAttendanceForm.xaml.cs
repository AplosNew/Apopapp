using EssentialUIKit.Models;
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
using Xamarin.Forms.Maps;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ApplyAttendanceForm : ContentPage
    {
        string Location,Locality,EmpId,Lat,Long,address,Comment,BaseLink,PlantId, AttndType;
        public SQLiteConnection conn;
        List<AttdnRawDataFromApp> DataToSave = new List<AttdnRawDataFromApp>();
             
        public ApplyAttendanceForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();
            DateEntry.Text = DateTime.Now.ToString("yyyy-MMM-dd");
            TypePicker.Text = "OnDuty";
            AttndType = "OnDuty";
            TypePicker.SelectionChanged += Type_select;
            Func();
        }

        private void Type_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = TypePicker.SelectedItem;
            AttndType = selected.ToString();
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
        async void Func()
        {
            try
            {
                bool gpsStatus = DependencyService.Get<ILocSettings>().isGpsAvailable();
                if (gpsStatus == false)
                {
                    var myAction = await DisplayAlert("Location", "Please Turn On Location !!", "OK", "CANCEL");
                    if (myAction)
                    {
                        DependencyService.Get<ILocSettings>().OpenSettings();
                    }
                    else
                    {
                        await DisplayAlert("Alert", "User Denied Permission !!", "OK");
                    }
                }

                else
                {
                    var location = await Geolocation.GetLocationAsync();
                    if (location != null)
                    {
                        var x = location.Latitude;
                        var y = location.Longitude;
                        Lat = x.ToString(); Long = y.ToString();
                        Position position = new Position(x,y);
                        MapSpan mapSpan = new MapSpan(position, 0.1, 0.1);
                        mapx.MoveToRegion(mapSpan);

                        var placemarks = await Geocoding.GetPlacemarksAsync(x, y);
                        var placemark = placemarks?.FirstOrDefault();
                        if (placemark != null)
                        {
                            Locality = placemark.Locality;
                            Location = placemark.SubAdminArea;                            
                        }
                        Pin pin = new Pin
                        {
                            Label = "Your Location",
                            Address = Locality + "," + Location,
                            Type = PinType.Place,
                            Position = new Position(x, y)
                            
                        };
                        mapx.Pins.Add(pin);

                        Geocoder geoCoder = new Geocoder();
                        IEnumerable<string> possibleAddresses = await geoCoder.GetAddressesForPositionAsync(position);
                        address = possibleAddresses.FirstOrDefault()+" "+Location+" "+Locality;
                        CommentEntry.TextChanged += Reason_Text;
                        LocationEntry.Text = address;
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Your Location cann't be found !!", "OK");
                        });

                    }
                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + EmpId;
                    var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (datax != null)
                    {
                        foreach (LeaveData emp in datax)
                        {
                            PlantId = emp.PlantID;
                        }
                    }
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
        void Reason_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Comment= newText;
        }

        private void LoadIn()
        {
            var atn = new AttdnRawDataFromApp();
            atn.EmployeeId = EmpId;
            atn.InTimeUI = "false";
            atn.PlantId = PlantId;
            atn.Latitude = Lat;
            atn.Longitude =Long ;
            atn.INLocationDesc = address;
            atn.Remarks = Comment;
            atn.AttndType = AttndType;
            DataToSave.Add(atn);
        }
        
        private void LoadOut()
        {
            var atn = new AttdnRawDataFromApp();
            atn.EmployeeId = EmpId;
            atn.OutTimeUI = "false";
            atn.PlantId = PlantId;
            atn.LatitudeOUT = Lat;
            atn.LongitudeOUT = Long;
            atn.OutLocationDesc = address;
            atn.RemarksOUT = Comment;
            atn.AttndType = AttndType;
            DataToSave.Add(atn);
        }
     
        private async void InClick(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Lat != null && Long != null && string.IsNullOrEmpty(address) == false && string.IsNullOrEmpty(AttndType)==false)
                {
                    LoadIn();
                    try {
                        string url = BaseLink + "/api/Attendance/SaveData";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await client.PostAsync(url, content);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md != null)
                        {
                            if (Md.Equals("You have already submitted In data"))
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "You have already submitted In data", "OK");
                                });
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved In Punch Successfully... ", "OK");
                                });
                            }
                            await Navigation.PushAsync(new AttendanceSummary());
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Something Wrong has happened", "OK");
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
                        DisplayAlert("Alert", "Please Choose required fields !!", "OK");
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
        
        private async void OutClick(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
            {

                if (Lat != null && Long != null && string.IsNullOrEmpty(address) == false && string.IsNullOrEmpty(AttndType) == false)
                {
                    LoadOut();
                    try
                    {
                        string url = BaseLink + "/api/Attendance/SaveData";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await client.PostAsync(url, content);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md != null)
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Out Punch Successfully... ", "OK");
                            });
                            await Navigation.PushAsync(new AttendanceSummary());
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Something Wrong has happened", "OK");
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
                        DisplayAlert("Alert", "Please Choose required fields !!", "OK");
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