using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GateVerification_InEntry_Form : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId, API = "/api/VisitorService/";
       
        private ObservableCollection<DataGridVisitorVerification> visitorInfo;

        public ObservableCollection<DataGridVisitorVerification> VisitorInformation
        {
            get { return visitorInfo; }
            set { this.visitorInfo = value; }
        }
        public GateVerification_InEntry_Form()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            visitorInfo = new ObservableCollection<DataGridVisitorVerification>();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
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

        public async void VisitorDataFunction()
        {
            try
            {
                string urly = BaseLink + API + "GetExpectedInList";
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<VisitorModel>>();
                if (datay.Count() > 0)
                {
                    foreach (VisitorModel emp in datay)
                    {
                        string Category = emp.VisitorCategory;
                        string Type = emp.VisitorType;
                        string ToMeet = emp.ToMeet;
                        string Purpose = emp.Purpose;
                        string VisitorName = emp.VisitorName;
                        string Id = emp.Id;
                        visitorInfo.Add(new DataGridVisitorVerification(Category, VisitorName, ToMeet, Type, Purpose, Id));

                    }
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = VisitorInformation;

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
}