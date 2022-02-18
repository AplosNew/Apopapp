using EssentialUIKit.Models;
using Flurl.Http;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GateVerification_InEntry_Form : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, Category,ToMeet,Type,API = "/api/VisitorService/";
        string Purpose, VisitorName,_Id,Desg,Department, SearchedValue="";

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
                    
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            visitorInfo = new ObservableCollection<DataGridVisitorVerification>();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });   
            SearchEntry.TextChanged += Search_Change;
            VisitorDataFunction();
        }
        void Search_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            SearchedValue = newText;
            DataSourceChange(SearchedValue);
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
                        Category = emp.VisitorCategory;
                        Type = emp.VisitorType;
                        ToMeet = emp.ToMeet;
                        Purpose = emp.Purpose;
                        VisitorName = emp.VisitorName;
                        _Id = emp.Id;
                        Desg= emp.Designation;
                        Department = emp.Department;
                        visitorInfo.Add(new DataGridVisitorVerification(Category, VisitorName, ToMeet, Type, Purpose, _Id,Desg,Department));

                    }
                    dataGrid.IsVisible = true;
                    dataGrid.ItemsSource = VisitorInformation;
                    SubmitBtn.IsVisible = true;
                    SearchEntry.IsVisible = true;
                    searchborder.IsVisible = true;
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
        private  async void NewEntryBtn_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GateNewEntryForm());
        }

        async void LoadData()
        {
            try
            {             
                IList row = dataGrid.SelectedItems;
                if (row.Count ==1)
                {
                    #region Finding of Selected DataGrid Items

                    foreach (var i in row)
                    {
                        var x = (DataGridVisitorVerification)i;
                        _Id = x.Id;
                        Type = x.VisitorType;
                        Category = x.VisitorCategory;
                        VisitorName = x.VisitorName;
                        Purpose = x.Purpose;
                        ToMeet = x.ToMeet;
                        Desg = x.Designation;
                        Department = x.Department;
                    }
                    #endregion
                    await Navigation.PushAsync(new VisitorGateEntryForm(Category, Type, ToMeet, Purpose, VisitorName, _Id, Desg, Department));

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        void DataSourceChange(string SearchedValue)
        {
            if (SearchedValue != "")
            {
                var y = VisitorInformation.Where(x => x.VisitorName.StartsWith(SearchedValue) || x.ToMeet.StartsWith(SearchedValue));
                this.dataGrid.ItemsSource = y;
            }
            else
            {
                this.dataGrid.ItemsSource = VisitorInformation;
            }
        }
        
        private void SubmitBtn_Clicked(object sender, EventArgs e)
        {          
            LoadData();
        }
    }
}