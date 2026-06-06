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
using Syncfusion.XForms.Buttons;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QualityConfirmation : ContentPage
    {
        public SQLiteConnection conn;
        int Count = 1;
        public string ip, PlantId, BaseLink, Userid, sysadmin, EmpId;
        public string FDate, TDate, ResponsiblePersonId, Parameter, ConfirmRemarks,ParameterId;
        List<QualityActionUpdateChild> DataToSave = new List<QualityActionUpdateChild>();
        List<QualityConfirmssControllMaster> DataToSaveMaster = new List<QualityConfirmssControllMaster>();
        public QualityConfirmation()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();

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

            var valuet = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();
            calluserinfo(UserIds);

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            DateTime NOWS = DateTime.Now;
            CallAssignedTo();
            ParameterPicker.SelectionChanged += ParameterPicker_select;
            ParameterPicker.SelectionChanged += ParameterPicker_select;
            remarks.TextChanged += Remarks_Change;
            ParameterPicker.Text = "Close";
            Parameter = "Close";
            Childlist.GridDoubleTapped += ChildData_selectedChange;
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
        async void calluserinfo(string UsersysId)
        {
            try
            {
                var currentVersion = VersionTracking.CurrentVersion;

                string url = BaseLink + "/api/DetentionAPI/GetEmployeedetails?EmployeeSysId=" + UsersysId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeInfo>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].EmployeeCode;
                    var z = x[0].EmployeeName;
                    var w = x[0].SystemID;
                    ResponsiblePersonId = w;
                    ResponsiblePicker.Text = z;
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
        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeQualityUpdate";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ResponsiblePicker.DataSource = data;
                ResponsiblePicker.DisplayMemberPath = "Name";
                ResponsiblePicker.Margin = new Thickness(8, 3, 0, -3);
                ResponsiblePicker.SelectionChanged += Assigned_select;
                ResponsiblePicker.HeightRequest = 40;
                ResponsiblePicker.TextSize = 16;
                ResponsiblePicker.ShowBorder = true;
                ResponsiblePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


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
            var selected = (Default2)ResponsiblePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            ResponsiblePersonId = Id;
        }
        private void Clear_clicked(object sender, EventArgs e)
        {
            ResponsiblePersonId = null;
            ResponsiblePicker.Text = null;
        }
        private void Go_clicked(object sender, EventArgs e)
        {
            Count = 2;
            Inputfield.IsVisible = false;
            Chekinglist.IsVisible = true;
            CallQualityUpdate(ResponsiblePersonId);
        }
        async void CallQualityUpdate(string ResponsiblePersonId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityConfirmControll?ResponsiblePersonId=" + ResponsiblePersonId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityControll>>(result);
                Chekinglist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

       
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
            Count = 3;
            // var PCode = e.AddedItems[0];
            try
            {

                QualityControll row = (QualityControll)Chekinglist.SelectedItem;
                if (row != null)
                {
                    QualityUpdateList.IsVisible = true;
                    Chekinglist.IsVisible = false;
                    CallQualityControllUpdate(row.HeaderId);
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
        async void CallQualityControllUpdate(string HeaderId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityConfirmActionUpdateParameter?HeaderId=" + HeaderId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityControllUpdate>>(result);
                QualityUpdateList.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void QualityUpdate_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
            Count = 4;
            // var PCode = e.AddedItems[0];
            try
            {

                QualityControllUpdate row = (QualityControllUpdate)QualityUpdateList.SelectedItem;
                if (row != null)
                {

                    QualityUpdateList.IsVisible = false;
                    Chekinglist.IsVisible = false;
                    Updatescreen.IsVisible = true;
                    ParameterId = row.ParameterId;
                    CallQualityChild(row.ParameterId);
                    // await Navigation.PushAsync(new QualityActionUpdate(row.ParameterId));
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
        async void CallQualityChild(string ParameterId)
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityConfirmActionUpdate?ParameterId=" + ParameterId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityActionUpdateChild>>(result);
                Childlist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void ChildData_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {

            // var PCode = e.AddedItems[0];
            try
            {

                QualityActionUpdateChild row = (QualityActionUpdateChild)Childlist.SelectedItem;
                if (row != null)
                {
                    Childlist.SelectionChanged += DataGrid_selectedChange;
                    // await Navigation.PushAsync(new QualityActionUpdate(row.ParameterId));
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
        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {

                QualityActionUpdateChild row = (QualityActionUpdateChild)Childlist.SelectedItem;
                if (row != null)
                {
                    if (row.ConfirmRemarks != "")
                    {
                        Childlist.Refresh();
                        var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
                        string UserIds = IDS.SingleOrDefault();
                        var scan = new QualityActionUpdateChild();
                        scan.Id = row.Id;
                        scan.ConfirmRemarks = row.ConfirmRemarks;
                        scan.UpdatedBy = UserIds;
                        DataToSave.Remove(scan);
                        DataToSave.Add(scan);
                        CallChildSave(row.ParameterId);
                    }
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

        async void CallChildSave(string ParameterId)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0)
                    {
                        string urlx = BaseLink + "/api/DetentionAPI/PostQualityConfirmationUpdate?PId=" + ParameterId + "&Status=&ConfirmationRemarks=&ConfirmBy";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString().Contains("QA"))
                        {
                            DataToSave.Clear();
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", Md.ToString(), "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Add Data !! ", "OK");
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

       
        private void ParameterPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = ParameterPicker.SelectedItem;
            Parameter = selected.ToString();
        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ConfirmRemarks = newText;
        }

        private async void submit_Clicked(object sender, EventArgs e)
        {
            var IDS = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string UserIds = IDS.SingleOrDefault();
            var scan = new QualityConfirmssControllMaster();
            scan.PID = ParameterId;
            scan.Status = Parameter;
            scan.ConfirmationRemarks = ConfirmRemarks;
            scan.ConfirmBy = UserIds;
            DataToSaveMaster.Add(scan);


            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSaveMaster.Count() > 0)
                    {
                        string urlx = BaseLink + "/api/DetentionAPI/PostQualityConfirmationMasterUpdate";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSaveMaster), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString().Count() > 0)
                        {
                            DataToSaveMaster.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Successfully !! ", "OK");
                            });
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", Md.ToString(), "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Add Data !! ", "OK");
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

        protected override bool OnBackButtonPressed()
        {
            if (Count == 1)
            {
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Navigation.PushAsync(new Transection());
                });
            }
            if (Count == 2)
            {
                Inputfield.IsVisible = true;
                Chekinglist.IsVisible = false;
                Count = 1;

            }
            if (Count == 3)
            {
                QualityUpdateList.IsVisible = false;
                Chekinglist.IsVisible = true;

                Count = 2;
            }

            if (Count == 4)
            {

                Chekinglist.IsVisible = false;
                Updatescreen.IsVisible = false;
                QualityUpdateList.IsVisible = true;

                Count = 3;
            }
            return true;

        }
    }
}