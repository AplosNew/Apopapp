using EssentialUIKit.AppLayout.Models;
using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.SfDataGrid.XForms;
using Syncfusion.XForms.ComboBox;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class EmployeeFeedbackForm : ContentPage
    {
        string BaseLink, GpId, CId, PlntId, EmpId = "";
        string Action = "", UserName, Remarks, SelectedDate, ReasonId = "";
        string URL = "/api/EmployeeData/";
        string Date,  OT, Api = "/api/ManualAttndFromApp/", UserId, Bcode, SupervisorId, Lineno, ShiftId, EntityId, UserInfo, UserIdNew;
        string PlantId, ProcessId, CompanyId, LineId;
        string produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, WkCenterId;
        string BudgetId, NewDep, NewDesg,category;
        decimal apd = 1;
        public SQLiteConnection conn;
        List<EmployeeFeedBackModel> DataToSave = new List<EmployeeFeedBackModel>();
        public ObservableCollection<EmployeeFeedbackAttdn> EmployeeList
        {
            get;
            set;
        }
        EmployeeFeedbackAttdn SelectedEmployee;
        public List<MyClass> DropdownValues { get; set; }
        public EmployeeFeedbackForm()
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            DateEntry.MaximumDate = DateTime.Now;
           
            SelectedDate = DateTime.Now.ToString("yyyy-MM-dd");
            conn = DependencyService.Get<Isqlite>().GetConnection();

            /*var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();
            var Info = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserName = Info.SingleOrDefault();
            var IDz = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            Lbl.Text = IDz.SingleOrDefault();*/
            //PageLoad();

            var Info = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserName = Info.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();
            var valuexYY = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserIdNew = valuexYY.SingleOrDefault();

            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GpId = ID.SingleOrDefault();
            var IDx = (from y in conn.Table<EmpUtilityModel>() select y.CompanyId).ToList();
            CId = IDx.SingleOrDefault();
            var IDxy = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = IDxy.SingleOrDefault();

            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlntId = IDy.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuez = (from y in conn.Table<ButtonHiderCounter>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            category = "Associate";
            CategoryPicker.Text = "Associate";
            CallAssignedTo();
            Callshift();
            CallUserInfo();
            CallReason();
            
            dataGrid.GridDoubleTapped += DataGrid_selectedChange;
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

        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            SelectedDate = e.OldDate.ToString("yyyy-MM-dd");
            SelectedDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        async void CallUserInfo()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetUserId?UserId=" + Userid;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].Value;
                    UserInfo = y;
                   // CallEntity(UserInfo);
                }
            }
            catch (Exception e)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", e.Message, "OK");
                });
            }
        }

        private void Category_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = CategoryPicker.SelectedItem;
            category = selected.ToString();
        }

        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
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
            var selected = (Default2)EmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            SupervisorId = Id;
            CallEntity(SupervisorId);
            Calllineno(SupervisorId);
        }

        async void CallEntity(string userids)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetServiceEntity?Empcode=" + userids + "&plantid=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                EntityPicker.DataSource = data;
                EntityPicker.DisplayMemberPath = "Name";
                EntityPicker.SelectionChanged += Entity_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Entity_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)EntityPicker.SelectedItem;
            EntityId = selected.Value;
        }

        async void Calllineno(string userids)
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetServiceLine?Empcode=" + userids + "&plantid=" + PlantId;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                LinePicker.DataSource = data;
                LinePicker.DisplayMemberPath = "Name";
                LinePicker.SelectionChanged += Line_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Line_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)LinePicker.SelectedItem;
            LineId = selected.Value;
            CallAttdn();
           // CallReason();
        }



        async void Callshift()
        {
            try
            {
                string Url = BaseLink + "/api/EmpUtility/GetShiftTimings?PlantId=" + PlntId;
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

        async void CallAttdn()
        {
            try
            {
                HttpClient client = new HttpClient();

                string Url =
                    BaseLink +
                    "/api/DetentionAPI/GetServiceAttdn?date=" +
                    SelectedDate +
                    "&lineid=" + LineId +
                    "&entityid=" + EntityId + "&category=" + category;

                var result = await client.GetStringAsync(Url);

                var list =
                    JsonConvert.DeserializeObject<List<EmployeeFeedbackAttdn>>(result);

                EmployeeList =
                    new ObservableCollection<EmployeeFeedbackAttdn>(list);

                dataGrid.ItemsSource = EmployeeList;

                dataGrid.IsVisible = true;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        // Dropdown API
        async void CallReason()
        {
            try
            {
                string Urlx = BaseLink + URL + "GetReasoningMaster";

                DropdownValues = await Urlx
                    .WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=")
                    .GetJsonAsync<List<MyClass>>();

               // BindingContext = null;
               // BindingContext = this;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridDoubleTappedEventArgs e)
        {
            // var PCode = e.AddedItems[0];
            /*try
            {

                EmployeeFeedbackAttdn row = (EmployeeFeedbackAttdn)dataGrid.SelectedItem;
                if (row != null)
                {
                    dataGrid.SelectionChanged += DataGridS_selectedChange;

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
            }*/


            try
            {
                if (e.RowColumnIndex.RowIndex <= 0)
                    return;

                SelectedEmployee =
                    dataGrid.GetRecordAtRowIndex(
                        e.RowColumnIndex.RowIndex)
                    as EmployeeFeedbackAttdn;

                if (SelectedEmployee == null)
                    return;

                Label empLabel = new Label
                {
                    Text =
                        SelectedEmployee.EmployeeName +
                        " (" +
                        SelectedEmployee.Employeecode +
                        ")",

                    FontSize = 18,
                    FontAttributes = FontAttributes.Bold,
                    TextColor = Color.Black
                };

                SfComboBox reasonBox =
                    new SfComboBox
                    {
                        Watermark = "Select Reason",
                        DisplayMemberPath = "Text",
                        DataSource = DropdownValues,
                        HeightRequest = 45
                    };

                Editor remarksEditor =
                    new Editor
                    {
                        Placeholder = "Enter Remarks",
                        HeightRequest = 50
                    };

                Button submitButton =
                    new Button
                    {
                        Text = "Submit",
                        BackgroundColor = Color.Blue,
                        TextColor = Color.White
                    };

                StackLayout layout =
                    new StackLayout
                    {
                        Padding = 20,
                        Spacing = 15,

                        Children =
                        {
                            empLabel,
                            reasonBox,
                            remarksEditor,
                            submitButton
                        }
                    };

                popupLayout.PopupView.ContentTemplate =
                    new DataTemplate(() =>
                    {
                        return layout;
                    });

                popupLayout.Show();

                submitButton.Clicked += async (s, ev) =>
                {
                    try
                    {
                        var selectedReason =
                            reasonBox.SelectedItem as MyClass;

                        if (selectedReason == null)
                        {
                            await DisplayAlert(
                                "Alert",
                                "Please Select Reason",
                                "OK");

                            return;
                        }

                        EmployeeFeedBackModel model =
                            new EmployeeFeedBackModel();

                        model.EmpSystemId =
                            SelectedEmployee.Systemid;

                        model.ReasoningId =
                            selectedReason.Value;

                        model.Action = "Absent";

                        model.Remarks =
                            remarksEditor.Text;

                        model.Date =
                            SelectedDate;

                        model.AddedBy =
                            UserName;

                        model.AddedFromIP = "100.119.212.198";

                        /*List<EmployeeFeedBackModel> saveList =
                            new List<EmployeeFeedBackModel>();*/

                        DataToSave.Add(model);


                        // Data save

                        if (DataToSave.Count() > 0)
                        {
                            string urlx = BaseLink + URL + "SaveEmployeeFeedback";
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Md = JsonConvert.DeserializeObject(resultx);
                            if (Md.ToString() != null)
                            {
                                DataToSave.Clear();
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Submit Successfully !!", "OK");
                                });
                                popupLayout.Dismiss();
                                CallAttdn();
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


                        /*string urlx =
                            BaseLink +
                            "/api/DetentionAPI/SaveEmployeeFeedback";

                        HttpClient clientx =
                            new HttpClient();

                        clientx.DefaultRequestHeaders.Authorization =
                            new AuthenticationHeaderValue(
                                "Basic",
                                "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx =
                            new StringContent(
                                JsonConvert.SerializeObject(saveList),
                                Encoding.UTF8,
                                "application/json");

                        HttpResponseMessage responsex =
                            await clientx.PostAsync(
                                urlx,
                                contentx);

                        if (responsex.IsSuccessStatusCode)
                        {
                            //responsex.ToString();
                            await DisplayAlert(
                                "Success",
                                responsex.ToString(),
                                "OK");

                            popupLayout.Dismiss();
                        }
                        else
                        {
                            await DisplayAlert(
                                "Alert",
                                "Submission Failed",
                                "OK");
                        }*/
                    }
                    catch (Exception ex)
                    {
                        await DisplayAlert(
                            "Alert",
                            ex.Message,
                            "OK");
                    }
                };
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }

        }


        #region Comm

        /* private void DataGridS_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
         {
             var PCode = e.AddedItems[0];
             try
             {

                 EmployeeFeedbackAttdn row = (EmployeeFeedbackAttdn)dataGrid.SelectedItem;
                 if (row != null)
                 {
                     if (row.Reason != "" || row.Remarks != "")
                     {
                         dataGrid.Refresh();
                         var _feedback = new EmployeeFeedBackModel();
                         var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                         if (Ip != null)
                         {
                             Ip.ToString();
                         }
                         _feedback.AddedFromIP = Ip.ToString();
                         _feedback.AddedBy = UserName;
                         _feedback.EmpSystemId = EmpId;
                         _feedback.Action = Action;
                         _feedback.Remarks = Remarks;
                         _feedback.Date = SelectedDate;
                         _feedback.ReasoningId = ReasonId;
                         DataToSave.Clear();
                         DataToSave.Add(_feedback);
                        *//* dataGrid.Refresh();
                         var IDS = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                         string UserIds = IDS.SingleOrDefault();
                         var scan = new SalesAddinfo();
                         scan.Id = row.Id;
                         scan.SalesId = SalesId;
                         scan.AdditionalInfoId = row.AdditionalInfoId;
                         scan.Value = row.Value;
                         scan.Remarks = row.Remarks;
                         scan.LineItemId = LineItemId;
                         scan.InventoryReceiveId = InventoryId;
                         scan.PartyId = PartyId;
                         scan.SalesOrderId = SOId;
                         scan.AddedBy = UserIds;
                         DataToSave.Clear();
                         DataToSave.Add(scan);*//*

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
         }*/

        /*private async void Button_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (DataToSave.Count() > 0)
                    {
                        string urlx = BaseLink + "/api/DetentionAPI/SaveEmployeeFeedback";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString() != null)
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Submit Successfully !!", "OK");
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
        }*/


        /* void PageLoad()
         {
             ActionPicker.SelectionChanged += Action_select;
             RemarksEntry.TextChanged += remarks_change;
             callEmpCode();
             CallReason();
         }
         async void CallReason()
         {
             try
             {
                 string Urlx = BaseLink + URL + "GetReasoningMaster";
                 var data = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                 ReasonPicker.DataSource = data;
                 ReasonPicker.DisplayMemberPath = "Text";
                 ReasonPicker.SelectionChanged += Reason_select;
             }
             catch (Exception e)
             {
                 Device.BeginInvokeOnMainThread(() =>
                 {
                     DisplayAlert("Alert", e.Message, "OK");
                 });
             }
         }

         private void Reason_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
         {
             var selected = (MyClass)ReasonPicker.SelectedItem;
             ReasonId = selected.Value;
         }

         private void Action_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
         {
             var selected = ActionPicker.SelectedItem;
             Action = selected.ToString();
         }

         private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
         {
             SelectedDate = e.OldDate.ToString("yyyy-MM-dd");
             SelectedDate = e.NewDate.ToString("yyyy-MM-dd");
         }

         void remarks_change(object sender, TextChangedEventArgs e)
         {
             var oldText = e.OldTextValue;
             var newText = e.NewTextValue;
             Remarks = newText;
         }

         async void callEmpCode()
         {
             try
             {
                 string url = BaseLink + "/api/EmpUtility/GetEmpCode?GpId=" + GpId + "&CompId=" + CId + "&PlantId=" + PlntId;
                 var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                 EmployeePicker.DataSource = data;
                 EmployeePicker.DisplayMemberPath = "Code";
                 EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                 EmployeePicker.SelectionChanged += Emp_select;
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

         private void Emp_select(object sender, EventArgs e)
         {
             var selected = (TestClass)EmployeePicker.SelectedItem;
             EmpId = selected.Value;
             NameEntry.Text = selected.Text;
             MobileNoEntry.Text = selected.CellPhnNo;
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

         private void LoadModel()
         {
             var _feedback = new EmployeeFeedBackModel();
             var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
             if (Ip != null)
             {
                 Ip.ToString();
             }
             _feedback.AddedFromIP = Ip.ToString();
             _feedback.AddedBy = UserName;
             _feedback.EmpSystemId = EmpId;
             _feedback.Action = Action;
             _feedback.Remarks = Remarks;
             _feedback.Date = SelectedDate;
             _feedback.ReasoningId = ReasonId;
             DataToSave.Add(_feedback);
         }

         private async void SfButton_Clicked(object sender, EventArgs e)
         {
             try
             {
                 var current = Connectivity.NetworkAccess;
                 if (current == NetworkAccess.Internet)
                 {
                     if (ReasonId != "" && Action != "" && EmpId != "")
                     {
                         LoadModel();
                         string url = BaseLink + URL+ "SaveEmployeeFeedback";

                         var client = new HttpClient();
                         client.BaseAddress = new Uri(url);
                         client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                         StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                         HttpResponseMessage response = await client.PostAsync(url, content);

                         var result = await response.Content.ReadAsStringAsync();

                         var MasterId = JsonConvert.DeserializeObject(result);

                         if (MasterId.ToString().Contains("EF"))
                         {
                             string HiEmoji = new Emoji(0x1F917).ToString();
                             Device.BeginInvokeOnMainThread(() =>
                             {
                                 DisplayAlert("Hello " + HiEmoji, "Saved Successfully ...", "OK");
                             });

                             await Navigation.PushAsync(new EmpUtilityHomePage());
                         }
                         else
                         {
                             Device.BeginInvokeOnMainThread(() =>
                             {
                                 DisplayAlert("Alert", MasterId.ToString(), "OK");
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
                 else
                 {
                     Device.BeginInvokeOnMainThread(() =>
                     {
                         DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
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
         }*/
        #endregion
    }
}