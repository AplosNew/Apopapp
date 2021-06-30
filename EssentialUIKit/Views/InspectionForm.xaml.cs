using EssentialUIKit.Models;
using EssentialUIKit.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Flurl.Http;
using Syncfusion.SfAutoComplete.XForms;
using SQLite;
using System.Net;
using Plugin.Connectivity;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class InspectionForm : ContentPage
    {
        public SQLiteConnection conn;
        string InspectionMasterId, InspectionTypeId, InspectionLevelId, ProcessId, LocationId, ProductionRefId;
        string ShiftId, RespersonId, EmpID, BaseLink, InspUrl;
        string CompanyGpId, Batch, Sample, BatchRef, PlantId;
        List<QMSInspection> DataToSave = new List<QMSInspection>();

        public InspectionForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<UserInfo>();
            conn.CreateTable<AuthModel>();
            var IDx = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = IDx.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            InspUrl = "/api/QMSInspection/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            callFunctions();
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
        public void callFunctions()
        {
            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = ID.SingleOrDefault();

            BatchRefEntry.TextChanged += batchref_change;
            BatchSizeEntry.TextChanged += batch_change;
            SampleSizeEntry.TextChanged += sample_change;
            Callprocess();
            CallLocation();
            Callprodref();
            CallInspectiontype();
            CallShift();
            CallInspectionMaster();
            callEmpName();
            callResPerson();
            callCustomer();

        }

        void batch_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Batch = newText;
        }

        void batchref_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            BatchRef = newText;
        }
        void sample_change(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Sample = newText;
        }
        async void callEmpName()
        {
            try
            {
                var current = Connectivity.NetworkAccess;
                if (current == NetworkAccess.Internet)
                {
                    string url = BaseLink+InspUrl+ "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
                    var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                    EmpNamePicker.DataSource = data;
                    EmpNamePicker.DisplayMemberPath = "Text";
                    EmpNamePicker.Margin = new Thickness(8, 3, 0, -3);
                    EmpNamePicker.SelectionChanged += Emp_select;
                    EmpNamePicker.HeightRequest = 40;
                    EmpNamePicker.TextSize = 16;
                    EmpNamePicker.ShowBorder = true;
                    EmpNamePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                }
            }
            catch(Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                throw ex;
            }
        }

        private void Emp_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EmpNamePicker.SelectedItem;
            var Id = selected.Value;
            EmpID = Id;
        }


        async void CallInspectionMaster()
        {
          try
          {
            var current = Connectivity.NetworkAccess;
            if (current == NetworkAccess.Internet)
            {
            string Url = BaseLink+InspUrl+ "GetInspectionMasterList";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            InspectionMasterPicker.DataSource = data;
            InspectionMasterPicker.DisplayMemberPath = "Text";
            InspectionMasterPicker.SelectionChanged += InspectionMasterSelect;
                
            }
          }
            catch (HttpRequestException)
            {
                Device.BeginInvokeOnMainThread(async() =>
                {
                   await DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
                
            }

        }

        private void InspectionMasterSelect(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)InspectionMasterPicker.SelectedItem;
            var Id = selected.Value;
            InspectionMasterId = Id;
            callInspectionLevel(InspectionMasterId);
        }


        async void callInspectionLevel(string InspectionMasterId)
        {
            string Url = BaseLink+InspUrl+ "GetInspectionLevel?InspectionMasterId=" + InspectionMasterId;
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            InspectionLevelPicker.DataSource = data;
            InspectionLevelPicker.DisplayMemberPath = "Text";
            InspectionLevelPicker.SelectionChanged += InspectionLevelSelect;
        }

        private void InspectionLevelSelect(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)InspectionLevelPicker.SelectedItem;
            var Id = selected.Value;
            InspectionLevelId = Id;
        }

        async void Callprocess()
        {
            string Url = BaseLink + InspUrl + "GetProcess";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ProcessPicker.DataSource = data;
            ProcessPicker.DisplayMemberPath = "Text";
            ProcessPicker.SelectionChanged += Process_item_select;
        }

        private void Process_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProcessPicker.SelectedItem;
            var Id = selected.Value;
            ProcessId = Id;

        }


        async void callCustomer()
        {
            string Url = BaseLink + InspUrl + "GetCustomer";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
            CustomerPicker.DataSource = data;
            CustomerPicker.DisplayMemberPath = "Customer";
            CustomerPicker.SelectionChanged += Customer_item_select;
        }

        private void Customer_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (CustomerClass)CustomerPicker.SelectedItem;
            var CustomerId = selected.Value;
        }

        async void callResPerson()
        {
            string url = BaseLink + InspUrl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ResponsiblePersonPicker.DataSource = data;
            ResponsiblePersonPicker.DisplayMemberPath = "Text";
            ResponsiblePersonPicker.Margin = new Thickness(8, 3, 0, -3);
            ResponsiblePersonPicker.SelectionChanged += respicker_select;

            ResponsiblePersonPicker.HeightRequest = 40;
            ResponsiblePersonPicker.TextSize = 16;
            ResponsiblePersonPicker.ShowBorder = true;
            ResponsiblePersonPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        }

        private void respicker_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ResponsiblePersonPicker.SelectedItem;
            var Id = selected.Value;
            RespersonId = Id;
        }


        async void CallShift()
        {
            string Url = BaseLink + InspUrl + "GetShiftGroupCbo?plantId=" + PlantId;
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ShiftPicker.DataSource = data;
            ShiftPicker.DisplayMemberPath = "Text";
            ShiftPicker.SelectionChanged += Shift_item_select;

        }

        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ShiftPicker.SelectedItem;
            ShiftId = selected.Value;

        }

        async void Callprodref()
        {
            string Url = BaseLink + InspUrl + "GetProductionReference";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ProductionRefPicker.DataSource = data;
            ProductionRefPicker.DisplayMemberPath = "Text";
            ProductionRefPicker.SelectionChanged += Prodref_item_select;
        }

        private void Prodref_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProductionRefPicker.SelectedItem;
            var Id = selected.Value;
            ProductionRefId = Id;
        }

        async void CallInspectiontype()
        {
            string Url = BaseLink + InspUrl + "GetInspectionType";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            InspectionTypePicker.DataSource = data;
            InspectionTypePicker.DisplayMemberPath = "Text";
            InspectionTypePicker.SelectionChanged += InspectionType_item_select;

        }

        private void InspectionType_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)InspectionTypePicker.SelectedItem;
            var Id = selected.Value;
            InspectionTypeId = Id;
        }

        async void CallLocation()
        {
            string Url = BaseLink + InspUrl + "GetLocationList";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            LocationPicker.DataSource = data;
            LocationPicker.DisplayMemberPath = "Text";
            LocationPicker.SelectionChanged += Location_item_select;
        }

        private void Location_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)LocationPicker.SelectedItem;
            var Id = selected.Value;
            LocationId = Id;
        }

        private void InsertInDb()
        {
            LocationModel lnt = new LocationModel();
            LocationModel lntx = new LocationModel();
            var ID = (from y in conn.Table<LocationModel>() select y.Id).ToList();
            var x = ID.Count();
            if (x == 1)
            {
                var val = ID.FirstOrDefault();
                lnt.locationid = LocationId;
                lnt.Id = val;
                conn.Update(lnt);
            }

            else
            {
                lntx.locationid = LocationId;
                conn.Insert(lntx);
            }

        }

        private async void Button_Clicked(object sender, EventArgs e)
        {

            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (ShiftId!= null && InspectionMasterId != null && InspectionTypeId != null
                && InspectionLevelId != null && EmpID != null && ProcessPicker.SelectedItem != null
                && LocationId != null && RespersonId != null && CustomerPicker.SelectedItem != null &&
                 ProductionRefId != null && Batch != null && Sample != null && BatchRef != null)
                {
                    var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();

                    string UserName = Info.SingleOrDefault();

                    var insp = new QMSInspection();

                    DateTime obj = DateTime.Today;
                    string day = obj.Day.ToString("00");
                    string month = obj.Month.ToString("00");
                    string year = obj.Year.ToString();
                    string sourceDateText = day.ToString() + "-" + month.ToString() + "-" + year.ToString();

                    var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

                    if (Ip != null)
                    {
                        Ip.ToString();
                    }

                    insp.Date = sourceDateText.ToString();
                    insp.ProcessId = ProcessId;
                    insp.InspectionMasterId = InspectionMasterId;
                    insp.InspectionLevelId = InspectionLevelId;
                    insp.InspectionTypeId = InspectionTypeId;
                    insp.ProductionReferenceId = ProductionRefId;
                    insp.ResponsiblePersonId = RespersonId;
                    insp.ShiftMasterId = ShiftId;
                    insp.EmployeeId = EmpID;
                    insp.SampleSize = Sample;
                    insp.BatchSize = Batch;
                    insp.BatchReferenceNo = BatchRef;
                    insp.AddedBy = UserName;
                    insp.AddedDate = DateTime.Now.ToString();
                    insp.AddedFromIP = Ip.ToString(); ;
                    insp.LocationId = LocationId;
                    insp.UpdatedBy = UserName;
                    insp.UpdatedDate = DateTime.Now.ToString();
                    insp.UpdatedFromIP = Ip.ToString(); ;


                    DataToSave.Add(insp);
                    InsertInDb();

                    await Navigation.PushAsync(new Inspection2ndForm(DataToSave));
                }
                else
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await DisplayAlert("Alert", "You have to choose required fields", "OK");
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