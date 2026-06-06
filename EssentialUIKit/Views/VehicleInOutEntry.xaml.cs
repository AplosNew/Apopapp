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
using System.Net;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class VehicleInOutEntry : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, produrl, fromdatetext, todatetext, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, Name, ToDate, ResponsiblePersonId, PurposeId, Remarks, Passengers, PersonalOfficial;
        string MasterId, VehicleInoutId, OutRead,Date2;
        List<VehicleInout> DataToSave = new List<VehicleInout>();
        public VehicleInOutEntry(string VehicleAllocationId, string FromDate, string ToDate, string FromTime, string ToTime, string VehicleNumber, string DriverName, string VIOId,string AppliedId)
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

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            OutTimeEntry.Time = DateTime.Now.TimeOfDay;
            Date2 = DateTime.Now.ToString("dd-MMM-yyyy");
            PlantLbl.Text = "Plant:- " + Pname;
            VehicleInoutId = VIOId;

            CallOutData(AppliedId);

            if (VehicleInoutId != null)
            {
                outdate.Text = "In Date";
                outtime.Text = "In Time";
                outreadingtext.Text = "In Reading";
                VehicleInoutId = VIOId;
            }
            
            if (VehicleAllocationId != null)
            {
                fromdatetext = FromDate;
                todatetext = ToDate;
                fromtimeset.IsVisible = true;
                FromTimeEntry.IsVisible = false;
                totimeset.IsVisible = true;
                ToTimeEntry.IsVisible = false;
                fromtimeset.Text = FromTime;
                totimeset.Text = ToTime;
                MasterId = VehicleAllocationId;
                FromDateEntry.Date = DateTime.Parse(FromDate);
                ToDateEntry.Date = DateTime.Parse(ToDate);
                VehiclePicker.Text = VehicleNumber;
                DriverPicker.Text = DriverName;
            }

            remarks.TextChanged += Remarks_Change;
            outreading.TextChanged += outreading_Change;
        }

        private void CheckConnection()
        {
            if (!CrossConnectivity.Current.IsConnected)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! PleaIdse try again after connecting to the internet.", "OK");
                });

            }
            else
                return;
        }

        async void CallOutData(string MasterId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetVehicleCreationDetail?MasterId=" + MasterId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<Vehiclecreationdetails>>(result);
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

       

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        void outreading_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            OutRead = newText;
        }

        void LoadData()
        {

            if (outreading != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var scan = new VehicleInout();
                    scan.VehicleAllocationId = MasterId;
                    if (outdate.Text == "In Date" && outtime.Text == "In Time")
                    {
                        scan.InDate = Date;
                        scan.InTime = Date + " " + OutTimeEntry.Time.ToString(@"hh\:mm");
                        scan.InReading = OutRead;
                        scan.InRemarks = Remarks;
                        scan.UpdatedBy = Userid;
                    }
                    else
                    {
                        scan.OutDate = Date;
                        scan.OutTime = Date + " " + OutTimeEntry.Time.ToString(@"hh\:mm");
                        scan.OutReading = OutRead;
                        scan.OutRemarks = Remarks;
                    }

                    scan.AddedBy = Userid;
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields", "OK");
                });
            }

        }

        private async void save_clicked(object sender, EventArgs e)
        {
            save.IsEnabled = false;

            var current = Connectivity.NetworkAccess;

            if (fromdatetext == Date2 || todatetext == Date2)
            {

                if (current == NetworkAccess.Internet)
                {
                    try
                    {
                        if (outreading != null)
                        {
                            LoadData();
                            string urlx = BaseLink + "/api/DetentionAPI/PostVehicleInOutEntry?VInOutId=" + VehicleInoutId;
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
                                    DisplayAlert("Alert", "Submit Successfully !!", "OK");
                                });
                                await Navigation.PushAsync(new VehicleInOut());
                                save.IsEnabled = false;
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "You have to choose required fields", "OK");
                                save.IsEnabled = true;
                            });

                        }
                    }
                    catch (Exception ex)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", ex.Message, "OK");
                            save.IsEnabled = true;
                        });
                    }
                }
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Date is Not Match", "OK");
                    save.IsEnabled = true;
                });

            }
        }
    }
}