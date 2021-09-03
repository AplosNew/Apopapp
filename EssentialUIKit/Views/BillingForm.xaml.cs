using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.XForms.Pickers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class BillingForm : ContentPage
    {
        public SQLiteConnection conn;
        string ShiftId, Service, CategoryId, BaseLink, Form = "",Date,Time,Name, SelectionMode;
        string EmpService = "/api/ServiceTypeAndCategory/", PlantId;
        List<EmployeeData> DataToSave = new List<EmployeeData>();
       public BillingForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            DateEntry.MaximumDate = DateTime.Now;
            DateEntry.MinimumDate = DateTime.Now.AddDays(-1);
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            Name = valuex.SingleOrDefault();

            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = IDy.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            BaseLink = "https://cloud1.aplos.co/PSLNew/";

            Date = DateTime.Now.ToString("yyyy-MM-dd");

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
            TimeEntry.Time = DateTime.Now.TimeOfDay;
            CallShift(PlantId);
            CallService();
        }
        async void CallShift(string PlantId)
        {
            try 
            {
                string Url = BaseLink + "/api/EmployeeData/GetShift?PlantId=" + PlantId;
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

        private void DateEntry_DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }

        async void CallService()
        {
            try
            {
                string Url = BaseLink + EmpService + "GetAllServices";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeServices>>();
                ServicePicker.DataSource = data;
                ServicePicker.DisplayMemberPath = "Service";
                ServicePicker.SelectionChanged += Service_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
           
        private void Service_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (EmployeeServices)ServicePicker.SelectedItem;
            var Val = selected.Service;
            var valx = selected.SelectionMode;
            if(valx=="0.0")
            {
                SelectionMode = "Entry";
            }
            else if(valx == "1.0")
            {
                SelectionMode = "Scan";
            }
            
            Service = Val;
            CategoryPicker.Text = "";
            CallCategory(Service);
        }

        async void CallCategory(string service)
        {
            try {
               
                string Url = BaseLink + EmpService + "GetCategoryList?Service=" + service;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeServices>>();
                CategoryPicker.DataSource = data;
                CategoryPicker.DisplayMemberPath = "Category";
                CategoryPicker.SelectionChanged += Category_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Category_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (EmployeeServices)CategoryPicker.SelectedItem;
            var Val = selected.Id;
            CategoryId = Val;
            CallForm();
        }

        async void CallForm()
        {
            try
            {
                string Url = BaseLink + EmpService + "GetList?Service=" + Service;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<EmployeeServices>>();

                foreach (EmployeeServices emp in data)
                {
                    Form = emp.Form;
                }
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
            if (Service != null && CategoryId != null && Form != null)
            {

                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                if (Ip != null)
                {
                    Ip.ToString();
                }

                var emp = new EmployeeData();
                emp.AddedBy = Name;
                emp.UpdatedBy = Name;
                emp.AddedDate = DateTime.Now.ToString();
                emp.UpdatedDate = DateTime.Now.ToString();
                emp.AddedFromIP = Ip.ToString();
                emp.UpdatedFromIP = Ip.ToString();
                emp.Date = Date;
                emp.Time = TimeEntry.Time.ToString() ;
                emp.ShiftId = ShiftId;
                emp.EmployeeServiceCategoryId = CategoryId;

                DataToSave.Add(emp);
                if (Form.Contains("Quantity"))
                {
                    await Navigation.PushAsync(new QuantityForm(DataToSave, Service,SelectionMode));
                }
                else if (Form.Contains("Reading"))
                {
                    await Navigation.PushAsync(new ReadingForm(DataToSave, Service, SelectionMode));
                }
                else
                {
                    await Navigation.PushAsync(new ValueForm(DataToSave, Service, SelectionMode));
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
   
        private void Shift_item_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {            
            var selected = (MyClass)ShiftPicker.SelectedItem;
            var Id = selected.Value;
            ShiftId = Id;
            Time = TimeEntry.Time.ToString("HH:mm");
        }      
           
    }
    
}