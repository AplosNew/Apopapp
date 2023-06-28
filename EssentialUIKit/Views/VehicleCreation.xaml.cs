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
    public partial class VehicleCreation : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date , Name, ToDate, ResponsiblePersonId, PurposeId , Remarks , Passengers , PersonalOfficial;
        string MasterId;
        List<Vehicles> DataToSave = new List<Vehicles>();
        List<Vehicles> UpdateDataToSave = new List<Vehicles>();
        List<Vehicles> cancelDataToSave = new List<Vehicles>();
        public VehicleCreation(string Id , string FromDate , string ToDate , string FromTime , string ToTime, string PersonalOfficial, string Name, string NumberOfPassengers, string PurposeId, string Purpose, string EmployeeName, string ResponsiblePersonCode, string Remark)
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            if (Id != null)
            {
                submit.Text = "UPDATE";
                cancel.IsVisible = true;
                FromTimeEntry.IsVisible = false;
                ToTimeEntry.IsVisible = false;

                this.Date = FromDate;
                this.ToDate = ToDate;
                this.PersonalOfficial = PersonalOfficial;
                this.PurposeId = PurposeId;
                this.Name = Name;
                this.ResponsiblePersonId = ResponsiblePersonCode;
                this.Passengers = NumberOfPassengers;
                this.Remarks = Remark;
                fromtimeset.IsVisible = true;
                FromTimeEntry.IsVisible = false;
                totimeset.IsVisible = true;
                ToTimeEntry.IsVisible = false;


                fromtimeset.Text = FromTime;
                totimeset.Text = ToTime;
                MasterId = Id;
                FromDateEntry.Date = DateTime.Parse(FromDate);
                ToDateEntry.Date = DateTime.Parse(ToDate);
                personalPicker.Text = PersonalOfficial;
                name.Text = Name;
                PassengersPicker.Text = NumberOfPassengers;
                PurposePicker.Text = Purpose;
                IDPicker.Text = ResponsiblePersonCode;
                EmployeePicker.Text = EmployeeName;
                remarks.Text = Remark;

            }
            else
            {
                submit.Text = "SUBMIT";
                cancel.IsVisible = false;

                Date = DateTime.Now.ToString("yyyy-MM-dd");
                this.ToDate = DateTime.Now.ToString("yyyy-MM-dd");
                FromTimeEntry.Time = DateTime.Now.TimeOfDay;
                ToTimeEntry.Time = DateTime.Now.TimeOfDay;
                FromDateEntry.MinimumDate = DateTime.Now;
                ToDateEntry.MinimumDate = DateTime.Now;
            }

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();


            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

           
            PlantLbl.Text = "Plant:- " + Pname;
            CallIDSelect();
            CallAssignedTo();
            CallPurpose();
            remarks.TextChanged += Remarks_Change;
            name.TextChanged += name_Change;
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

        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployee";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default3>>();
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
            var selected = (Default3)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            IDPicker.Text = Id;
            ResponsiblePersonId = selected.SystemId;
        }

        async void CallIDSelect()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeSystem";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default3>>();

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
            var selected = (Default3)IDPicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            EmployeePicker.Text = name;
            ResponsiblePersonId = selected.SystemId;
        }

        async void CallPurpose()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetPurpose";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                PurposePicker.DataSource = data;
                PurposePicker.DisplayMemberPath = "Name";
                PurposePicker.SelectionChanged += Purpose_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Purpose_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)PurposePicker.SelectedItem;
            PurposeId = selected.Value;

        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }
        private void ToDateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            ToDate = e.OldDate.ToString("yyyy-MM-dd");
            ToDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }

        void name_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Name = newText;
        }

        private void Personal_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = personalPicker.SelectedItem;
            PersonalOfficial = selected.ToString();
        }

        private void Passengers_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = PassengersPicker.SelectedItem;
            Passengers = selected.ToString();
        }

        private void fromtimesettap(object sender, EventArgs e)
        {

            fromtimeset.IsVisible = false;
            FromTimeEntry.IsVisible = true;
        }

        private void totimesettap(object sender, EventArgs e)
        {

            totimeset.IsVisible = false;
            ToTimeEntry.IsVisible = true;
        }


        async void LoadData()
        {

            if (Date != null && ToDate != null)
            {
              
                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = IDy.SingleOrDefault();
                    var scan = new Vehicles();
                    scan.FromDate = Date;
                    scan.ToDate = ToDate;
                    string FromTime = Date + " " + FromTimeEntry.Time.ToString(@"hh\:mm");
                    string ToTime = ToDate + " " + ToTimeEntry.Time.ToString(@"hh\:mm");
                    scan.FromTime = FromTime;
                    scan.ToTime = ToTime;
                    scan.PersonalOfficial = PersonalOfficial;
                    scan.PurposeId = PurposeId;
                    scan.Name = Name;
                    scan.EmpSystemId = ResponsiblePersonId;
                    scan.NumberOfPassengers = Passengers;
                    scan.Remarks = Remarks;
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You have to choose required fields", "OK");
                });
            }

        }

        async void UpdateLoadData()
        {

            if (Date != null && ToDate != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = IDy.SingleOrDefault();
                    var scan = new Vehicles();
                    scan.FromDate = Date;
                    scan.ToDate = ToDate;
                    if(fromtimeset.IsVisible == true)
                    {
                        string FromTime = Date + " " + fromtimeset.Text;
                        string ToTime = ToDate + " " + totimeset.Text;
                        scan.FromTime = FromTime;
                        scan.ToTime = ToTime;
                    }
                    else
                    {
                        string FromTime = Date + " " + FromTimeEntry.Time.ToString(@"hh\:mm");
                        string ToTime = ToDate + " " + ToTimeEntry.Time.ToString(@"hh\:mm");
                        scan.FromTime = FromTime;
                        scan.ToTime = ToTime;
                    }
                   
                    scan.PersonalOfficial = PersonalOfficial;
                    scan.PurposeId = PurposeId;
                    scan.Name = Name;
                    scan.EmpSystemId = ResponsiblePersonId;
                    scan.NumberOfPassengers = Passengers;
                    scan.Remarks = Remarks;
                    scan.UpdatedBy = UserId;
                    UpdateDataToSave.Add(scan);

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

        async void CancelLoadData()
        {

            if (Date != null && ToDate != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var IDy = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
                    string UserId = IDy.SingleOrDefault();
                    var scan = new Vehicles();
                    scan.FromDate = Date;
                    scan.ToDate = ToDate;
                    if (fromtimeset.IsVisible == true)
                    {
                        string FromTime = Date + " " + fromtimeset.Text;
                        string ToTime = ToDate + " " + totimeset.Text;
                        scan.FromTime = FromTime;
                        scan.ToTime = ToTime;
                    }
                    else
                    {
                        string FromTime = Date + " " + FromTimeEntry.Time.ToString(@"hh\:mm");
                        string ToTime = ToDate + " " + ToTimeEntry.Time.ToString(@"hh\:mm");
                        scan.FromTime = FromTime;
                        scan.ToTime = ToTime;
                    }
                    scan.PersonalOfficial = PersonalOfficial;
                    scan.PurposeId = PurposeId;
                    scan.Name = Name;
                    scan.EmpSystemId = ResponsiblePersonId;
                    scan.NumberOfPassengers = Passengers;
                    scan.Remarks = Remarks;
                    scan.UpdatedBy = UserId;
                    cancelDataToSave.Add(scan);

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

        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (submit.Text == "SUBMIT")
                {
                    try
                    {
                        if (Date != null && ToDate != null && FromTimeEntry != null && ToTimeEntry != null && PersonalOfficial != null && PurposeId != null
                             && ResponsiblePersonId != null && Passengers != null)
                        {
                            LoadData();
                            string urlx = BaseLink + "/api/DetentionAPI/PostVehicleRequisition";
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
                                await Navigation.PushAsync(new Vehicle(Md.ToString()));
                                /*Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Saved Successfully !!", "OK");
                                });*/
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
                    try
                    {
                        if (Date != null && ToDate != null && FromTimeEntry != null && ToTimeEntry != null && PersonalOfficial != null && PurposeId != null
                             && ResponsiblePersonId != null && Passengers != null)
                        {
                            UpdateLoadData();
                            string urly = BaseLink + "/api/DetentionAPI/PostUpdateVehicleRequisition?VehicleId=" + MasterId;
                            var clienty = new HttpClient();
                            clienty.BaseAddress = new Uri(urly);
                            clienty.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent contentxy = new StringContent(JsonConvert.SerializeObject(UpdateDataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clienty.PostAsync(urly, contentxy);
                            var resultxy = await responsex.Content.ReadAsStringAsync();
                            var Md2 = JsonConvert.DeserializeObject(resultxy);
                            if (Convert.ToInt32(Md2) > 0)
                            {
                                UpdateDataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Update Successfully !!", "OK");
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

        private async void Cancel_clicked(object sender, EventArgs e)
        {
            cancel.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Date != null && ToDate != null && FromTimeEntry != null && ToTimeEntry != null && PersonalOfficial != null && PurposeId != null
                         && ResponsiblePersonId != null && Passengers != null)
                    {
                        CancelLoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostCancelVehicleRequisition?VehicleId=" + MasterId;
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(cancelDataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Convert.ToInt32(Md) > 0)
                        {
                            cancelDataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Cancel Successfully !!", "OK");
                            });
                            await Navigation.PushAsync(new MyAppHomePage());
                            cancel.IsEnabled = false;
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
                            cancel.IsEnabled = true;
                        });

                    }
                }
                catch (Exception ex)
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", ex.Message, "OK");
                        cancel.IsEnabled = true;
                    });
                }
            }
        }
    }
}