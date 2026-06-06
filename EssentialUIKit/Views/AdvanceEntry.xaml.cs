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
using Syncfusion.SfDataGrid.XForms;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AdvanceEntry : ContentPage
    {
        public SQLiteConnection conn;
        string BaseLink, UserId, PlntId , EmpData , EmpsysId;
        int TotalAttdn = 0;
        decimal MaxAdvance = 0 , AdvanceAbove = 0;
        string RequiredDate, ReasonAbove, Reason, Amount;
        public AdvanceEntry(string Empdata , string Empsysid)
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
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            UserId = valuex.SingleOrDefault();
            
            var IDy = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            PlntId = IDy.SingleOrDefault();
            PlantLbl.Text = PlntId;
            ReqiredDateEntry.MinimumDate = DateTime.Now;
            RequiredDate = DateTime.Now.ToString("yyyy-MMM-dd");
            EmpData = Empdata;
            EmpsysId = Empsysid;
            CallEmpinformation(EmpData);
            CallAdvDetails(EmpsysId);
            amount.TextChanged += Amount_Change;
            reason.TextChanged += Reason_Change;
            reasonabove.TextChanged += Reasonabove_Change;

            this.dataGrid1.QueryCellStyle += DataGrid_QueryCellStyle;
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
        async void CallEmpinformation(string EmpCode)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetEmpInformation?Empcode=" + EmpCode;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<EmpInformation>>(result);
                    dataGrid.ItemsSource = ResultList;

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
        }

        async void CallAdvDetails(string EmpSysID)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetEmpAdvanceDetail?EmpSysId=" + EmpSysID;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<AdavnceDetailGetSet>>(result);
                    AdvanceGrid.ItemsSource = ResultList;

                    var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<AdavnceDetailGetSet>>();
                    if (data != null)
                    {
                        var x = data.ToArray();
                        for (int i = 0; i < x.Count(); i++)
                        {
                            if (x[i].AllowedAdvance != null)
                            {
                                decimal xyz = Convert.ToDecimal(x[i].TotalAdvance) - Convert.ToDecimal(x[i].MonthDeduction);
                                decimal sy = xyz * 7 / 10;
                                MaxAdvance = Convert.ToDecimal(x[i].AllowedAdvance);
                                AdvanceAbove = Convert.ToDecimal(sy);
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");

                });
            }
        }

        async void CallAttendance(string EmpCode)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetEmpAttdn?EmpSysId=" + EmpCode;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<Default2>>(result);
                    dataGrid1.ItemsSource = ResultList;

                    var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                    if (data != null)
                    {
                        var x = data.ToArray();
                        for (int i = 0; i < x.Count(); i++)
                        {
                            if (x[i].Value == "P" || x[i].Value == "L")
                            {
                                TotalAttdn = TotalAttdn + 1;
                            }
                        }
                        AttdnTotal.Text = "Total Attdnace :- " + TotalAttdn.ToString();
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
        }

        private void DateEntry_DateSelected(object sender, DateChangedEventArgs e)
        {
            RequiredDate = e.OldDate.ToString("yyyy-MMM-dd");
            RequiredDate = e.NewDate.ToString("yyyy-MMM-dd");
        }
        void Amount_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Amount = newText;
        }
        void Reason_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Reason = newText;
        }
        void Reasonabove_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonAbove = newText;
        }

        private void Entry_Clicked(object sender, EventArgs e)
        {
            //MaxAdvance = 0;
            //AdvanceAbove = 0;
            Taken.TextColor = Color.White;
            Entry.TextColor = Color.LightGreen;
            EntryScreen.IsVisible = true;
            AttdnScreen.IsVisible = false;
        }
        private void Attdn_Clicked(object sender, EventArgs e)
        {
            TotalAttdn = 0;
            Taken.TextColor = Color.LightGreen;
            Entry.TextColor = Color.White;
            EntryScreen.IsVisible = false;
            AttdnScreen.IsVisible = true;
            CallAttendance(EmpsysId);
        }
        private void Status_Clicked(object sender, EventArgs e)
        {

        }

        private void Submit_Click(object sender, EventArgs e)
        {

        }
        private void DataGrid_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
        {
            if (e.CellValue.ToString() == "P")
            {
                e.Style.BackgroundColor = Color.LightGreen;
                e.Style.ForegroundColor = Color.Black;
            }

            if (e.CellValue.ToString() == "A")
            {
                e.Style.BackgroundColor = Color.Red;
                e.Style.ForegroundColor = Color.Black;
            }
            
            if (e.CellValue.ToString() == "L")
            {
                e.Style.BackgroundColor = Color.LightBlue;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "HDPL")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "HDCL")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "HDPL")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "HDLWP")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "PL")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "CL")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "LWP")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            if (e.CellValue.ToString() == "ML")
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            

            e.Handled = true;
        }
    }
}