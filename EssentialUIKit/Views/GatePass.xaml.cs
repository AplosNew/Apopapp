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
using System.Collections;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GatePass : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId, ApprovalpersonId;
        List<GatePassCheckApprove> DataToSave = new List<GatePassCheckApprove>();
        public GatePass()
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
            var IDy = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            UserId = IDy.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();
            PlantLbl.Text = "Plant:- " + Pname;
            CallCheckedBy();
            CallApproveBy();
            CallApprovalperson();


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


        async void CallCheckedBy()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetGatepasschecking?UserId=" + UserId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<GatePassCheckApprove>>(result);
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

        async void CallApproveBy()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetGatepassapproving?UserId=" + UserId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<GatePassCheckApprove>>(result);
                Approvinglist.ItemsSource = ResultList;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        async void CallApprovalperson()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetGatepassAprovelperson";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                ApprovePicker.DataSource = data;
                ApprovePicker.DisplayMemberPath = "Name";
                ApprovePicker.SelectionChanged += Purpose_item_select;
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
            var selected = (Default2)ApprovePicker.SelectedItem;
            ApprovalpersonId = selected.Value;
        }
        /* private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
         {
             var PCode = e.AddedItems[0];
             try
             {

                 GatePassCheckApprove row = (GatePassCheckApprove)Chekinglist.SelectedItem;
                 if (row != null)
                 {
                     Device.BeginInvokeOnMainThread(async () =>
                     {
                         if (ApprovalpersonId != null)
                         {
                             string action = await DisplayActionSheet("Gate Pass !!", "Checked", "Cancle");
                             if (action == "Checked")
                             {

                                 var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                                 string UserId = valuex.SingleOrDefault();
                                 var IDy = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                                 string UserIds = IDy.SingleOrDefault();
                                 var scan = new GatePassCheckApprove();
                                 scan.ApproveById = ApprovalpersonId;
                                 scan.CheckById = UserIds;
                                 scan.CheckedStatus = "Checked";
                                 scan.ApprovedStatus = "To Be Approve";
                                 scan.UpdatedBy = UserId;
                                 DataToSave.Add(scan);

                                 string urlx = BaseLink + "/api/DetentionAPI/PostGatePassChecking?GatePassId=" + row.Id;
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
                                     await Navigation.PushAsync(new GatePass());
                                 }

                             }

                             else
                             {
                                 return;
                             }
                         }
                         else
                         {
                             Device.BeginInvokeOnMainThread(() =>
                             {
                                 DisplayAlert("Alert", "Please Select Approval Person!!", "OK");
                             });
                         }
                     });
                     //await Navigation.PushAsync(new VehicleCreation(row.Id, row.FromDate, row.ToDate, row.FromTime, row.ToTime, row.PersonalOfficial, row.Name, row.NumberOfPassengers, row.PurposeId, row.Purpose, row.EmployeeName, row.ResponsiblePersonCode, row.Remarks, row.SelectedApprovePerson, row.PurposeResponsibleId));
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

         private void Approve_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
         {
             var PCode = e.AddedItems[0];
             try
             {

                 GatePassCheckApprove row = (GatePassCheckApprove)Chekinglist.SelectedItem;
                 if (row != null)
                 {
                     Device.BeginInvokeOnMainThread(async () =>
                     {
                         string action = await DisplayActionSheet("Gate Pass !!", "Approve", "Cancle");
                         if (action == "Approve")
                         {
                             var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                             string UserId = valuex.SingleOrDefault();
                             var IDy = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                             string UserIds = IDy.SingleOrDefault();
                             var scan = new GatePassCheckApprove();
                             scan.ApprovedStatus = "Approved";
                             scan.ApproveById = UserIds;
                             scan.UpdatedBy = UserId;
                             DataToSave.Add(scan);

                             string urlx = BaseLink + "/api/DetentionAPI/PostGatePassChecking?GatePassId=" + row.Id;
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
                                 await Navigation.PushAsync(new GatePass());
                             }
                         }

                         else
                         {
                             return;
                         }
                     });
                     //await Navigation.PushAsync(new VehicleCreation(row.Id, row.FromDate, row.ToDate, row.FromTime, row.ToTime, row.PersonalOfficial, row.Name, row.NumberOfPassengers, row.PurposeId, row.Purpose, row.EmployeeName, row.ResponsiblePersonCode, row.Remarks, row.SelectedApprovePerson, row.PurposeResponsibleId));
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
         }*/

        private async void ApproveBtn_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (ApproveBtn.Text == "Check")
                    {
                        if (ApprovalpersonId != null)
                        {

                            IList row = Chekinglist.SelectedItems;
                            if (row.Count > 0)
                            {
                                // var records = Chekinglist.View.Records;
                                GatePassCheckApprove rows = (GatePassCheckApprove)Chekinglist.SelectedItem;
                                // var x = (GatePassCheckApprove)record.Data;
                                var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                                string UserId = valuex.SingleOrDefault();
                                var IDy = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                                string UserIds = IDy.SingleOrDefault();
                                var scan = new GatePassCheckApprove();
                                scan.ApproveById = ApprovalpersonId;
                                scan.CheckById = UserIds;
                                scan.CheckedStatus = "Checked";
                                scan.ApprovedStatus = "To Be Approve";
                                scan.UpdatedBy = UserId;
                                DataToSave.Add(scan);

                                string urlx = BaseLink + "/api/DetentionAPI/PostGatePassChecking?GatePassId=" + rows.Id;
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
                                    CallCheckedBy();
                                    //await Navigation.PushAsync(new GatePass());
                                }
                            }
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Please Select Approval Person!!", "OK");
                            });
                        }
                    }
                    if (ApproveBtn.Text == "Approve")
                    {
                        IList row = Approvinglist.SelectedItems;
                        if (row.Count > 0)
                        {
                            //var records = Approvinglist.View.Records;
                            GatePassCheckApprove rows = (GatePassCheckApprove)Approvinglist.SelectedItem;
                            //var x = (GatePassCheckApprove)record.Data;
                            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                            string UserId = valuex.SingleOrDefault();
                            var IDy = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                            string UserIds = IDy.SingleOrDefault();
                            var scan = new GatePassCheckApprove();
                            scan.ApprovedStatus = "Approved";
                            scan.ApproveById = UserIds;
                            scan.UpdatedBy = UserId;
                            DataToSave.Add(scan);

                            string urlx = BaseLink + "/api/DetentionAPI/PostGatePassApprove?GatePassId=" + rows.Id;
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
                                CallApproveBy();
                                //await Navigation.PushAsync(new GatePass());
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
        }

        private void Approving_Clicked(object sender, EventArgs e)
        {
            approving.TextColor = Color.LightGreen;
            checking.TextColor = Color.White;
            Chekinglist.IsVisible = false;
            Approvinglist.IsVisible = true;
            approvalperson.IsVisible = false;
            ApproveBtn.Text = "Approve";
        }

        private void Checking_Clicked(object sender, EventArgs e)
        {
            checking.TextColor = Color.LightGreen;
            approving.TextColor = Color.White;
            Approvinglist.IsVisible = false;
            Chekinglist.IsVisible = true;
            approvalperson.IsVisible = true;
            ApproveBtn.Text = "Check";
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new CheckApprove());
            });
            return true;
        }
    }
}