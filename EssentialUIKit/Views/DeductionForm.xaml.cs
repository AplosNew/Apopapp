using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DeductionForm : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Service,Value="0",EmpId;
        public DeductionForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<DeductionService>();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var Info = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = Info.SingleOrDefault();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            CallService();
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

        async void CallService()
        {
            try {
                string Url = BaseLink + "/api/ServiceTypeAndCategory/GetAllServices";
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
            Service = Val;
            Value = "0";
            CountEntry.Text = string.Empty;
            CallCount(Service);
            
        }
       async void CallCount(string Service)
        {
            try
            {
                string url = BaseLink + "/api/EmployeeData/GetCount?EmpId=" + EmpId + "&&Service=" + Service;
                var datax = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datax.Count() > 0)
                {
                    foreach (MyClass emp in datax)
                    {
                        Value = emp.Value;
                    }
                    CountEntry.Text = Value;
                }
                else
                {
                    CountEntry.Text = Value;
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            if (Value != "0")
            {
                DeductionService d = new DeductionService();
                var IDx = (from y in conn.Table<DeductionService>() select y.Id).ToList();
                var z = IDx.Count();
                if (z == 1)
                {
                    var val = IDx.FirstOrDefault();
                    d.Service = Service;
                    d.Id = val;
                    conn.Update(d);
                }
                else
                {
                    d.Service = Service;
                    conn.Insert(d);
                }
                await Navigation.PushAsync(new DeductionSummaryPage());
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "Please Choose some other service !!", "OK");
                });
            }
        }



    }
}