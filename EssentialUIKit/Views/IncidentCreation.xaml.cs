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
    public partial class IncidentCreation : ContentPage
    {
        public SQLiteConnection conn;
        string GpId, EmpCode, CId, PlntId, Desgn, Dep, Name, BCode, NewBcode, EmpType, FollowBySysId, IssueName, IssueSysid,IncedentTitle;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, Location, EmployeeSysId, status;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, shiftname, EntityName, Date, GroupName, GroupId, BId, CategoryId, RO, ROEmpName, ROSysId;
        string Remarks, Items, Details, Types, Levels, actions, points, Days, Status;
        List<Incedent> DataToSave = new List<Incedent>();
        public IncidentCreation()
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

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

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            produrl = "/api/ProductionSummary/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            Date = DateTime.Now.ToString("yyyy-MM-dd");
            TimeEntry.Time = DateTime.Now.TimeOfDay;
            CallAssignedTo();
            CallIncidentCategory();
            CallFollowby();
            CallIncidentTitle();
            Detail.TextChanged += Detail_Change;
            typePicker.SelectionChanged += Type_select;
            LevelPicker.SelectionChanged += Level_select;
            PointsPicker.SelectionChanged += Points_select;
            statusPicker.SelectionChanged += status_select;
            action.TextChanged += action_Change;
            days.TextChanged += days_Change;
            remarks.TextChanged += Remarks_Change;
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

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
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
            EmployeeSysId = Id;
            calldata(EmployeeSysId);
        }



        async void calldata(string Emp)
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetEmployeeBudget?Id=" + Emp;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<ROCode>>();
                if (datax != null)
                {
                    foreach (ROCode emp in datax)
                    {

                        BCode = emp.Name;
                        BId = emp.Value;
                        RO = emp.ROCodes;
                    }

                    if (BCode != null)
                    {
                        budgetcode.Text = BCode;
                    }
                    if (RO != null)
                    {
                        CallRoName(RO);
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

        async void CallRoName(string ROId)
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetRoName?Id=" + ROId;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (datax != null)
                {
                    foreach (Default2 emp in datax)
                    {

                        ROEmpName = emp.Name;
                        ROSysId = emp.Value;
                    }

                    if (ROEmpName != null)
                    {
                        ROName.Text = ROEmpName;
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


        async void CallIncidentCategory()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetIncidentCategory";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                CategoryPicker.DataSource = data;
                CategoryPicker.DisplayMemberPath = "Name";
                CategoryPicker.SelectionChanged += Category_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Category_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)CategoryPicker.SelectedItem;
            CategoryId = selected.Value;
            CallIssueIncharge(CategoryId);
        }

        async void CallIncidentTitle()
        {
            try
            {
                string Url = BaseLink + "/api/DetentionAPI/GetIncidentTitle";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                TitlePicker.DataSource = data;
                TitlePicker.DisplayMemberPath = "Name";
                TitlePicker.SelectionChanged += Title_item_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Title_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (Default2)TitlePicker.SelectedItem;
            IncedentTitle = selected.Value;
        }

        async void CallIssueIncharge(string Id)
        {
            try
            {
                string urlx = BaseLink + "/api/DetentionAPI/GetIncedentCategoryDetail?Id=" + Id;
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (datax != null)
                {
                    foreach (Default2 emp in datax)
                    {

                        IssueName = emp.Name;
                        IssueSysid = emp.Value;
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
        
        void Detail_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
             Details = newText;
        }
        private void Type_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = typePicker.SelectedItem;
            Types = selected.ToString();
        }

        private void Level_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = LevelPicker.SelectedItem;
            Levels = selected.ToString();
        }

        private void Points_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = PointsPicker.SelectedItem;
            points = selected.ToString();
        }

        private void status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = statusPicker.SelectedItem;
            Status = selected.ToString();
        }

        void action_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            actions = newText;
        }

        void days_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Days = newText;
        }

        async void CallFollowby()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetEmployeeInColumn";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                FollowUpPicker.DataSource = data;
                FollowUpPicker.DisplayMemberPath = "Name";
                FollowUpPicker.Margin = new Thickness(8, 3, 0, -3);
                FollowUpPicker.SelectionChanged += FolowBy_select;
                FollowUpPicker.HeightRequest = 40;
                FollowUpPicker.TextSize = 16;
                FollowUpPicker.ShowBorder = true;
                FollowUpPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void FolowBy_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)FollowUpPicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            FollowBySysId = Id;
        }


        private void CheckBox_StateChanged(object sender, StateChangedEventArgs e)
        {
            if (e.IsChecked.HasValue && e.IsChecked.Value)
            {
                followupchange.IsVisible = true;
            }
            else if (e.IsChecked.HasValue && !e.IsChecked.Value)
            {
                followupchange.IsVisible = false;
            }

        }
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }


        void LoadData()
        {

            if (Date != null && EmployeeSysId != null && CategoryId != null && IncedentTitle != null && Details != null && Types != null && Levels != null
                && actions != null && points != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new Incedent();
                    scan.Date = Date + " " + "00:00:00.000";
                    string Time = Date + " " + TimeEntry.Time.ToString(@"hh\:mm");
                    scan.Time = Time;
                    scan.EmployeeId = EmployeeSysId;
                    scan.BudgetCode = BId;
                    scan.RONameId = ROSysId;
                    scan.IncedentCategoryId = CategoryId;
                    scan.IncedentItemTitle = IncedentTitle;
                    scan.IncedentDetail = Details;
                    scan.IncedentType = Types;
                    scan.CriticalityLevel = Levels;
                    scan.ActionTaken = actions;
                    scan.StoryPoints = points;
                    if (followup.IsChecked == true)
                    {
                        scan.FollowUpApplicable = "true";
                    }
                    else
                    {
                        scan.FollowUpApplicable = "false";
                    }
                    scan.FollowUpDays = Days;
                    scan.FollowUpById = FollowBySysId;
                    scan.IssueInchargeId = IssueSysid;
                    scan.FinalStatus = Status;
                    scan.Remarks = Remarks;
                    scan.AddedBy = UserId;
                    scan.AddedFromIP = ip;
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

        private async void Submit_clicked(object sender, EventArgs e)
        {
            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (Date != null && EmployeeSysId != null && CategoryId != null && IncedentTitle != null && Details != null && Types != null && Levels != null
                         && actions != null && points != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostIncedentCreation";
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
                            await Navigation.PushAsync(new Transection());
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
    }
}