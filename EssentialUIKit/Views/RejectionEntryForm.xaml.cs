using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Flurl.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using EssentialUIKit.Models;
using Newtonsoft.Json;
using Syncfusion.SfAutoComplete.XForms;
using SQLite;
using System.Net;
using Plugin.Connectivity;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class RejectionEntryForm : ContentPage
    {
        public SQLiteConnection conn;
        string ProcessID, ProductionRefId, RespersonId, ShiftId, EmpID, CustomerName, LocationId;
        List<QMSRejection> DataToSave = new List<QMSRejection>();
        string CompanyGpId, PlantId,BaseLink,RejUrl;
        public RejectionEntryForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<UserInfo>();
            conn.CreateTable<AuthModel>();

            var ID = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            CompanyGpId = ID.SingleOrDefault();

            var IDx = (from y in conn.Table<ButtonHiderCounter>() select y.PlantId).ToList();
            PlantId = IDx.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            RejUrl = "/api/QMSRejection/";

            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            CallFunctions();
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

        void CallFunctions()
        {

            CallShift();
            Callprocess();
            Callprodref();
            CallLocation();
            callResPerson();
            callEmpName();
            callCustomer();
        }

        async void callEmpName()
        {
            string url = BaseLink+RejUrl+ "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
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
        private void Emp_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)EmpNamePicker.SelectedItem;
            var Id = selected.Value;
            EmpID = Id;
        }


        async void CallShift()
        {
            string Url = BaseLink + RejUrl + "GetShiftGroupCbo?plantId=" + PlantId;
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


        async void callResPerson()
        {
            string url = BaseLink + RejUrl + "LoadAllResPersonDetailsForSelection?CompanyGroupId=" + CompanyGpId;
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ResponsiblePersonPicker.DataSource = data;
            ResponsiblePersonPicker.DisplayMemberPath = "Text";
            ResponsiblePersonPicker.SelectionChanged += respicker_select;
            ResponsiblePersonPicker.Margin = new Thickness(8, 3, 0, -3);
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

        async void callCustomer()
        {
            string Url = BaseLink + RejUrl + "GetCustomer";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<CustomerClass>>();
            CustomerPicker.DataSource = data;
            CustomerPicker.DisplayMemberPath = "Customer";
            CustomerPicker.SelectionChanged += Customer_item_select;
        }

        private void Customer_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (CustomerClass)CustomerPicker.SelectedItem;
            var Name = selected.Customer;
            CustomerName = Name;

        }

        async void Callprocess()
        {
            string Url = BaseLink + RejUrl + "GetProcess";
            var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
            ProcessPicker.DataSource = data;
            ProcessPicker.DisplayMemberPath = "Text";
            ProcessPicker.SelectionChanged += Process_item_select;
        }

        private void Process_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ProcessPicker.SelectedItem;
            var Id = selected.Value;
            ProcessID = Id;
        }

        async void Callprodref()
        {
            string Url = BaseLink + RejUrl + "GetProductionReference";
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

        async void CallLocation()
        {
            string Url = BaseLink + RejUrl + "GetLocationList";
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
                lnt.locationid = LocationId;
                conn.Insert(lnt);
            }

        }
        private async void Button_Clicked(object sender, EventArgs e)
        {

            if (ShiftId != null && EmpID != null && ProcessID != null
                && LocationId != null && RespersonId != null && CustomerName != null
                && ProductionRefId != null)
            {
                var Info = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
                string UserName = Info.SingleOrDefault();

                var rej = new QMSRejection();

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

                rej.Date = sourceDateText;
                rej.ProcessId = ProcessID;
                rej.ProductionReferenceId = ProductionRefId;
                rej.ResponsiblePersonId = RespersonId;
                rej.ShiftMasterId = ShiftId;
                rej.EmployeeId = EmpID;
                rej.AddedBy = UserName;
                rej.AddedDate = DateTime.Now.ToString();
                rej.AddedFromIP = Ip.ToString();
                rej.LocationId = LocationId;
                rej.UpdatedBy = UserName;
                rej.UpdatedDate = DateTime.Now.ToString();
                rej.UpdatedFromIP = Ip.ToString();
                rej.Customer = CustomerName;
                DataToSave.Add(rej);

                InsertInDb();

                await Navigation.PushAsync(new Rejection2ndForm(DataToSave,BaseLink));
            }
            else
            {
                Device.BeginInvokeOnMainThread(() => {
                    DisplayAlert("Alert", "You have to choose required fields", "OK");
                });

            }
        }
    }
}