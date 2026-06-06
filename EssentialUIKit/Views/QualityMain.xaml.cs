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
using System.Collections.Specialized;
using System.Globalization;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QualityMain : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId, Date;
        string ResponsiblePersonId;
        #region General Issue
        List<ListViewItem> Items = new List<ListViewItem>();
        List<Field1> field1 = new List<Field1>();
        List<Field2> field2 = new List<Field2>();
        List<Field3> field3 = new List<Field3>();
        List<Field4> field4 = new List<Field4>();
        StringCollection StrRefNo = new StringCollection();
        #endregion General Issue

        #region PO Issue
        List<POListViewItem> POItems = new List<POListViewItem>();
        List<POField1> POfield1 = new List<POField1>();
        List<POField2> POfield2 = new List<POField2>();
        List<POField3> POfield3 = new List<POField3>();
        List<POField4> POfield4 = new List<POField4>();
        List<POField5> POfield5 = new List<POField5>();
        StringCollection POStrRefNo = new StringCollection();
        #endregion PO Issue
        public QualityMain()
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
            var IDy = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            UserId = IDy.SingleOrDefault();
            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();
            Date = DateTime.Now.ToString("yyyy-MM-dd");

            #region clear
            POItems.Clear();
            POfield1.Clear();
            POfield2.Clear();
            POfield3.Clear();
            POfield4.Clear();
            POfield5.Clear();
            POStrRefNo.Clear();

            Items.Clear();
            field1.Clear();
            field2.Clear();
            field3.Clear();
            field4.Clear();
            StrRefNo.Clear();
            #endregion clear
            
            var Sysid = (from y in conn.Table<AplosUser>() select y.EmpSystemId).ToList();
            string EmpsysId = Sysid.SingleOrDefault();
            calluserinfo(EmpsysId);
            CallGiResponsible();
            CallPIResponsible();
            Creationlist.SelectionChanged += DataGrid_selectedChange;
            Statuslist.SelectionChanged += PODataGrid_selectedChange;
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
                    EmployeePicker.Text = z;
                    PIEmployeePicker.Text = z;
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

        async void CallGiResponsible()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetGIEmployee";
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
            ResponsiblePersonId = Id;
        }

        async void CallPIResponsible()
        {
            try
            {
                string url = BaseLink + "/api/DetentionAPI/GetPIEmployee";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                PIEmployeePicker.DataSource = data;
                PIEmployeePicker.DisplayMemberPath = "Name";
                PIEmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                PIEmployeePicker.SelectionChanged += PIAssigned_select;
                PIEmployeePicker.HeightRequest = 40;
                PIEmployeePicker.TextSize = 16;
                PIEmployeePicker.ShowBorder = true;
                PIEmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
        private void PIAssigned_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Default2)PIEmployeePicker.SelectedItem;
            var Id = selected.Value;
            var name = selected.Name;
            ResponsiblePersonId = Id;
        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");

        }

        

        async void CallGeneralIsue()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityGeneraWiseIssue?ResposibleId=" + ResponsiblePersonId;
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityGenaralIssue>>(result);
                Creationlist.ItemsSource = ResultList;

                if (ResultList != null)
                {
                    var x = ResultList.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        var list = new ListViewItem();
                        list.Entity = x[i].Entity;
                        list.QGIssue = x[i].QGIssue;
                        list.Process = x[i].Process;
                        list.Id = x[i].Id;
                        list.IssueNameId = x[i].IssueNameId;
                        list.RepeatEntry = x[i].RepeatEntry;
                        list.QualityIssueDate = x[i].QualityIssueDate;
                        list.QualityIssueTime = x[i].QualityIssueTime;
                        list.EntityId = x[i].EntityId;
                        list.ProcessId = x[i].ProcessId;
                        list.QGIEmployee = x[i].QGIEmployee;
                        list.IssueId = x[i].IssueId;
                        list.DefineIssueId = x[i].DefineIssueId;
                        list.PositionEmployee = x[i].PositionEmployee;
                        list.QGIEmployeeId = x[i].QGIEmployeeId;
                        Items.Add(list);
                        if (StrRefNo.Contains(x[i].Entity))
                        {

                        }
                        else
                        {
                            StrRefNo.Add(x[i].Entity);
                            var fd1 = new Field1();
                            fd1.Entity = x[i].Entity;
                            field1.Add(fd1);
                        }
                        if (StrRefNo.Contains(x[i].QGIssue))
                        {

                        }
                        else
                        {
                            StrRefNo.Add(x[i].QGIssue);
                            var fd3 = new Field3();
                            fd3.QGIssue = x[i].QGIssue;
                            field3.Add(fd3);
                        }
                        if (StrRefNo.Contains(x[i].Process))
                        {

                        }
                        else
                        {
                            StrRefNo.Add(x[i].Process);
                            var fd2 = new Field2();
                            fd2.Process = x[i].Process;
                            field2.Add(fd2);
                        }
                        if (StrRefNo.Contains(x[i].QGIEmployee))
                        {

                        }
                        else
                        {
                            StrRefNo.Add(x[i].QGIEmployee);
                            var fd4 = new Field4();
                            fd4.QGIEmployee = x[i].QGIEmployee;
                            field4.Add(fd4);
                        }
                    }
                }

                #region Entity
                EntityPicker.DataSource = field1;
                EntityPicker.Margin = new Thickness(8, 3, 0, -3);
                EntityPicker.SelectionChanged += searchBar2_TextChanged;
                EntityPicker.HeightRequest = 40;
                EntityPicker.TextSize = 16;
                EntityPicker.ShowBorder = true;
                EntityPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Entity

                #region Process
                ProcessPicker.DataSource = field2;
                ProcessPicker.Margin = new Thickness(8, 3, 0, -3);
                ProcessPicker.SelectionChanged += searchBar_TextChanged;
                ProcessPicker.HeightRequest = 40;
                ProcessPicker.TextSize = 16;
                ProcessPicker.ShowBorder = true;
                ProcessPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Process

                #region Issue
                IssuePicker.DataSource = field3;
                IssuePicker.Margin = new Thickness(8, 3, 0, -3);
                IssuePicker.SelectionChanged += Issue_TextChanged;
                IssuePicker.HeightRequest = 40;
                IssuePicker.TextSize = 16;
                IssuePicker.ShowBorder = true;
                IssuePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Issue

                #region Employee
               /* EmployeePicker.DataSource = field4;
                EmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                EmployeePicker.SelectionChanged += Employee_TextChanged;
                EmployeePicker.HeightRequest = 40;
                EmployeePicker.TextSize = 16;
                EmployeePicker.ShowBorder = true;
                EmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;*/
                #endregion Employee

            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Next_clicked(object sender, EventArgs e)
        {
            podate.IsVisible = false;
            POIssueFilter.IsVisible = true;
            view.IsVisible = false;
            if (EmployeePicker.Text == "" || EmployeePicker.Text == null)
            {
                ResponsiblePersonId = "null";
            }
            CallPOIssue();
        }


        async void CallPOIssue()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url1 = BaseLink + "/api/DetentionAPI/GetQualityPOWiseIssue?POIssueDate=" + Date + "&ResponsibleId=" + ResponsiblePersonId;
                var result1 = await client.GetStringAsync(Url1);
                var ResultList1 = JsonConvert.DeserializeObject<List<QualityPOIssue>>(result1);
                Statuslist.ItemsSource = ResultList1;

                if (ResultList1 != null)
                {
                    var y = ResultList1.ToArray();
                    for (int i = 0; i < y.Count(); i++)
                    {
                        var POlist = new POListViewItem();
                        POlist.Entity = y[i].Entity;
                        POlist.QPIssue = y[i].QPIssue;
                        POlist.Process = y[i].Process;
                        POlist.QPEmployee = y[i].QPEmployee;
                        POlist.POId = y[i].POId;
                        POlist.PODate = y[i].PODate;
                        POlist.QPDate = y[i].QPDate;
                        POlist.Id = y[i].Id;
                        POlist.IssueId = y[i].IssueId;
                        POlist.ProcessId = y[i].ProcessId;
                        POlist.EntityId = y[i].EntityId;
                        POlist.DependentOn = y[i].DependentOn;
                        POlist.Legdays = y[i].Legdays;
                        POlist.RepeatEntry = y[i].RepeatEntry;
                        POlist.Date = y[i].Date;
                        POlist.QualityPlanDate = y[i].QualityPlanDate;
                        POlist.Remarks = y[i].Remarks;
                        POlist.LotNumber = y[i].LotNumber;
                        POlist.Customer = y[i].Customer;
                        POlist.POStatus = y[i].POStatus;
                        POlist.QPEmployeeId = y[i].QPEmployeeId;
                        POItems.Add(POlist);
                        if (POStrRefNo.Contains(y[i].Entity))
                        {

                        }
                        else
                        {
                            POStrRefNo.Add(y[i].Entity);
                            var POfd1 = new POField1();
                            POfd1.Entity = y[i].Entity;
                            POfield1.Add(POfd1);
                        }
                        if (POStrRefNo.Contains(y[i].QPIssue))
                        {

                        }
                        else
                        {
                            POStrRefNo.Add(y[i].QPIssue);
                            var POfd3 = new POField3();
                            POfd3.QPIssue = y[i].QPIssue;
                            POfield3.Add(POfd3);
                        }
                        if (POStrRefNo.Contains(y[i].Process))
                        {

                        }
                        else
                        {
                            POStrRefNo.Add(y[i].Process);
                            var POfd2 = new POField2();
                            POfd2.Process = y[i].Process;
                            POfield2.Add(POfd2);
                        }
                        if (POStrRefNo.Contains(y[i].QPEmployee))
                        {

                        }
                        else
                        {
                            POStrRefNo.Add(y[i].QPEmployee);
                            var POfd4 = new POField4();
                            POfd4.QPEmployee = y[i].QPEmployee;
                            POfield4.Add(POfd4);
                        }
                        if (POStrRefNo.Contains(y[i].POId))
                        {

                        }
                        else
                        {
                            POStrRefNo.Add(y[i].POId);
                            var POfd5 = new POField5();
                            POfd5.POId = y[i].POId;
                            POfield5.Add(POfd5);
                        }
                    }
                }

                #region PO
                POPicker.DataSource = POfield5;
                POPicker.Margin = new Thickness(8, 3, 0, -3);
                POPicker.SelectionChanged += PO_TextChanged;
                POPicker.HeightRequest = 40;
                POPicker.TextSize = 16;
                POPicker.ShowBorder = true;
                POPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion PO

                #region Entity
                POEntityPicker.DataSource = POfield1;
                POEntityPicker.Margin = new Thickness(8, 3, 0, -3);
                POEntityPicker.SelectionChanged += searchBar22_TextChanged;
                POEntityPicker.HeightRequest = 40;
                POEntityPicker.TextSize = 16;
                POEntityPicker.ShowBorder = true;
                POEntityPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Entity

                #region Process
                POProcessPicker.DataSource = POfield2;
                POProcessPicker.Margin = new Thickness(8, 3, 0, -3);
                POProcessPicker.SelectionChanged += searchBar23_TextChanged;
                POProcessPicker.HeightRequest = 40;
                POProcessPicker.TextSize = 16;
                POProcessPicker.ShowBorder = true;
                POProcessPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Process

                #region Issue
                POIssuePicker.DataSource = POfield3;
                POIssuePicker.Margin = new Thickness(8, 3, 0, -3);
                POIssuePicker.SelectionChanged += Issue2_TextChanged;
                POIssuePicker.HeightRequest = 40;
                POIssuePicker.TextSize = 16;
                POIssuePicker.ShowBorder = true;
                POIssuePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                #endregion Issue

                #region Employee
               /* POEmployeePicker.DataSource = POfield4;
                POEmployeePicker.Margin = new Thickness(8, 3, 0, -3);
                POEmployeePicker.SelectionChanged += Employee2_TextChanged;
                POEmployeePicker.HeightRequest = 40;
                POEmployeePicker.TextSize = 16;
                POEmployeePicker.ShowBorder = true;
                POEmployeePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;*/
                #endregion Employee


            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        #region General issue

        private void searchBar2_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Field1)EntityPicker.SelectedItem;
            Creationlist.ItemsSource = FilterItem2(selected.Entity);
        }
        IEnumerable<ListViewItem> FilterItem2(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return Items;
            return Items.Where(p => p.Entity.StartsWith(filter));
        }

        private void searchBar_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Field2)ProcessPicker.SelectedItem;
            Creationlist.ItemsSource = FilterItem1(selected.Process);
        }

        IEnumerable<ListViewItem> FilterItem1(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return Items;
            return Items.Where(p => p.Process.StartsWith(filter));
        }

        private void Issue_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Field3)IssuePicker.SelectedItem;
            Creationlist.ItemsSource = FilterItem3(selected.QGIssue);
        }

        IEnumerable<ListViewItem> FilterItem3(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return Items;
            return Items.Where(p => p.QGIssue.StartsWith(filter));
        }

        private void Employee_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (Field4)EmployeePicker.SelectedItem;
            Creationlist.ItemsSource = FilterItem4(selected.QGIEmployee);
        }

        IEnumerable<ListViewItem> FilterItem4(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return Items;
            return Items.Where(p => p.QGIEmployee.StartsWith(filter));
        }



        #endregion General issue

        #region PO issue

        private void searchBar22_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (POField1)POEntityPicker.SelectedItem;
            Statuslist.ItemsSource = FilterItem22(selected.Entity);
        }
        IEnumerable<POListViewItem> FilterItem22(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return POItems;
            return POItems.Where(p => p.Entity.StartsWith(filter));
        }

        private void searchBar23_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (POField2)POProcessPicker.SelectedItem;
            Statuslist.ItemsSource = FilterItem12(selected.Process);
        }

        IEnumerable<POListViewItem> FilterItem12(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return POItems;
            return POItems.Where(p => p.Process.StartsWith(filter));
        }

        private void Issue2_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (POField3)POIssuePicker.SelectedItem;
            Statuslist.ItemsSource = FilterItem32(selected.QPIssue);
        }

        IEnumerable<POListViewItem> FilterItem32(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return POItems;
            return POItems.Where(p => p.QPIssue.StartsWith(filter));
        }

        /*private void Employee2_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (POField4)POEmployeePicker.SelectedItem;
            Statuslist.ItemsSource = FilterItem42(selected.QPEmployee);
        }*/

        IEnumerable<POListViewItem> FilterItem42(string filter = null)
        {

            if (string.IsNullOrEmpty(filter))
                return POItems;
            return POItems.Where(p => p.QPEmployee.StartsWith(filter));
        }

        private void PO_TextChanged(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (POField5)POPicker.SelectedItem;
            Statuslist.ItemsSource = FilterItem52(selected.POId);
        }

        IEnumerable<POListViewItem> FilterItem52(string filter = null)
        {
            if (string.IsNullOrEmpty(filter))
                return POItems;
            return POItems.Where(p => p.POId.StartsWith(filter));
        }

        #endregion PO issue

        private void Submit_clicked(object sender, EventArgs e)
        {
            GeneralIssueFilter.IsVisible = false;
            view.IsVisible = true;
        }

        private void POSubmit_clicked(object sender, EventArgs e)
        {
            POIssueFilter.IsVisible = false;
            view.IsVisible = true;
        }


        private async void DataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {
                if (EmployeePicker.SelectedItem != null  || EntityPicker.SelectedItem != null || ProcessPicker.SelectedItem != null || IssuePicker.SelectedItem != null)
                {
                    ListViewItem row = (ListViewItem)Creationlist.SelectedItem;
                    if (row != null)
                    {
                        await Navigation.PushAsync(new QualityControl(row.Entity, row.EntityId, row.Process, row.ProcessId, row.QGIssue, row.IssueId, row.QualityIssueDate, "GeneralIssue"));
                    }
                    else
                    {

                    }
                }
                else
                {
                    QualityGenaralIssue row = (QualityGenaralIssue)Creationlist.SelectedItem;
                    if (row != null)
                    {
                        await Navigation.PushAsync(new QualityControl(row.Entity, row.EntityId, row.Process, row.ProcessId, row.QGIssue, row.IssueId, row.QualityIssueDate, "GeneralIssue"));
                    }
                    else
                    {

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

        private async void PODataGrid_selectedChange(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            var PCode = e.AddedItems[0];
            try
            {
                if ( POPicker.SelectedItem != null || POEntityPicker.SelectedItem != null || POProcessPicker.SelectedItem != null || POIssuePicker.SelectedItem != null)
                {

                    POListViewItem row = (POListViewItem)Statuslist.SelectedItem;
                    if (row != null)
                    {
                        await Navigation.PushAsync(new QualityControl(row.Entity, row.EntityId, row.Process, row.ProcessId, row.QPIssue, row.IssueId,null, "POIssue"));
                    }
                    else
                    {

                    }

                }
                else
                {
                    QualityPOIssue row = (QualityPOIssue)Statuslist.SelectedItem;
                    if (row != null)
                    {
                        await Navigation.PushAsync(new QualityControl(null, null, null, null, null, null,null, "POIssue"));
                    }
                    else
                    {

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
        private void Status_Clicked(object sender, EventArgs e)
        {
            #region clear
            POItems.Clear();
            POfield1.Clear();
            POfield2.Clear();
            POfield3.Clear();
            POfield4.Clear();
            POfield5.Clear();
            POStrRefNo.Clear();
            #endregion clear
            responsibleper.IsVisible = false;
            GeneralIssueFilter.IsVisible = false;
            podate.IsVisible = true;
            //POIssueFilter.IsVisible = true;
            view.IsVisible = false;
            status.TextColor = Color.LightGreen;
            creations.TextColor = Color.White;
            Creationlist.IsVisible = false;
            Statuslist.IsVisible = true;
        }

        private void Creation_Clicked(object sender, EventArgs e)
        {
            #region clear
            Items.Clear();
            field1.Clear();
            field2.Clear();
            field3.Clear();
            field4.Clear();
            StrRefNo.Clear();
            #endregion clear

            CallGeneralIsue();
            responsibleper.IsVisible = true;
            POIssueFilter.IsVisible = false;
            podate.IsVisible = false;
            view.IsVisible = false;
            creations.TextColor = Color.LightGreen;
            status.TextColor = Color.White;
            Statuslist.IsVisible = false;
            Creationlist.IsVisible = true;
        }

        private void Next1_clicked(object sender, EventArgs e)
        {
            responsibleper.IsVisible = false;
            GeneralIssueFilter.IsVisible = true;
            if(EmployeePicker.Text == "" || EmployeePicker.Text == null)
            {
                ResponsiblePersonId = "null";
            }
            CallGeneralIsue();
        }

        private async void ImageButton_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QualityMain());
        }

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new Transection());

            });
            return true;
        }
    }
}