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
using static EssentialUIKit.Models.EmpOTInfo;
using System.Net;
using Rg.Plugins.Popup.Services;
using EssentialUIKit.ViewModels;
using Syncfusion.SfDataGrid.XForms;
using Syncfusion.GridCommon.ScrollAxis;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using ZXing.Mobile;


namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class InControlReport : ContentPage
    {
        public SQLiteConnection conn;
        string PlantId, ProcessId, EntityId, ShiftId, productionLevel, UserInfo, EmpId, time, ip, ResponsiblePerson, ResponsiblePersonID;
        string BaseLink, produrl, Userid, sysadmin, ProcessName, EntityName, Date,GroupId, Location , Status;
        List<ProcessService> DataToSave = new List<ProcessService>();
        List<ProcessServiceTest> DataToSaveTest = new List<ProcessServiceTest>();
        public InControlReport(string date, string shiftid,string groupid, string locations,string entityid , string status)
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<EntityModel>();
            conn.CreateTable<ProdLevelModel>();

            var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
            ip = IpAddress.ToString();
            var ID = (from y in conn.Table<EmpUtilityModel>() select y.PlantId).ToList();
            PlantId = ID.SingleOrDefault();

           // Date = DateTime.Now.ToString("yyyy-MM-dd");
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            var valuex = (from y in conn.Table<UserInfo>() select y.UserId).ToList();
            Userid = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<UserInfo>() select y.IsSysAdmin).ToList();
            sysadmin = valuey.SingleOrDefault();

            var valuet = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuet.SingleOrDefault();

            Date = date;

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            PlantLbl.Text = "Plant:- " + Pname;
            ShiftId = shiftid;
            GroupId = groupid;
            Location = locations;
            EntityId = entityid;
            Status = status;
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            this.dataGrid.QueryCellStyle += DataGrid_QueryCellStyle;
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

        private async void Instatus(object sender, EventArgs e)
        {
            instatus.BackgroundColor = Color.LightGreen;
            weeklyoff.BackgroundColor = Color.White;
            inmissing.BackgroundColor = Color.White;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        if (Status == "TBS")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else if (Status == "LONG ABSENTEEISM")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IN" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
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

        private async void Inmissing(object sender, EventArgs e)
        {
            inmissing.BackgroundColor = Color.LightGreen;
            instatus.BackgroundColor = Color.White;
            weeklyoff.BackgroundColor = Color.White;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();

                        if (Status == "TBS")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else if (Status == "LONG ABSENTEEISM")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=IM" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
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

        private async void Weekoff(object sender, EventArgs e)
        {
            weeklyoff.BackgroundColor = Color.LightGreen;
            inmissing.BackgroundColor = Color.White;
            instatus.BackgroundColor = Color.White;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                if (Date != null && GroupId != null)
                {
                    try
                    {
                        HttpClient client = new HttpClient();
                        if (Status == "TBS")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=TBS&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else if (Status == "LONG ABSENTEEISM")
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=LongAbsent";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
                        }
                        else
                        {
                            string Url = BaseLink + "/api/DetentionAPI/GetAttdnreport?date=" + Date + "&shiftid=" + ShiftId + "&groupid=" + GroupId + "&inmis=W" + "&locations=" + Location + "&entityid=" + EntityId + "&tbs=&longabsent=";
                            var result = await client.GetStringAsync(Url);
                            var ResultList = JsonConvert.DeserializeObject<List<AttendanceReport>>(result);
                            dataGrid.ItemsSource = ResultList;
                            dataGrid.IsVisible = true;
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
        #region comment

      

        private void DataGrid_QueryCellStyle(object sender, QueryCellStyleEventArgs e)
        {
            /* if (e.CellValue.ToString() == "-1" || e.CellValue.ToString() == "-2" || e.CellValue.ToString() == "-3" || e.CellValue.ToString() == "-4" || e.CellValue.ToString() == "-5"
                 || e.CellValue.ToString() == "-6" || e.CellValue.ToString() == "-7" || e.CellValue.ToString() == "-8" || e.CellValue.ToString() == "-9" || e.CellValue.ToString() == "-10"
                 || e.CellValue.ToString() == "-11" || e.CellValue.ToString() == "-12" || e.CellValue.ToString() == "-13" || e.CellValue.ToString() == "-14" || e.CellValue.ToString() == "-15"
                 || e.CellValue.ToString() == "-16" || e.CellValue.ToString() == "-17" || e.CellValue.ToString() == "-18" || e.CellValue.ToString() == "-19" || e.CellValue.ToString() == "-20"
                 || e.CellValue.ToString() == "-21" || e.CellValue.ToString() == "-22" || e.CellValue.ToString() == "-23" || e.CellValue.ToString() == "-24" || e.CellValue.ToString() == "-25"
                 || e.CellValue.ToString() == "-26" || e.CellValue.ToString() == "-27" || e.CellValue.ToString() == "-28" || e.CellValue.ToString() == "-29" || e.CellValue.ToString() == "-30" 
                 || e.CellValue.ToString() == "-31" || e.CellValue.ToString() == "-32" || e.CellValue.ToString() == "-33" || e.CellValue.ToString() == "-34" || e.CellValue.ToString() == "-35" 
                 || e.CellValue.ToString() == "-36" || e.CellValue.ToString() == "-37" || e.CellValue.ToString() == "-38" || e.CellValue.ToString() == "-39" || e.CellValue.ToString() == "-40")
             {
                 e.Style.BackgroundColor = Color.Red;
                 e.Style.ForegroundColor = Color.Black;
             }

             if (e.CellValue.ToString()  == "0")
             {
                 e.Style.BackgroundColor = Color.Green;
                 e.Style.ForegroundColor = Color.Black;
             }*/
          
            if (e.ColumnIndex == 1)
            {
                e.Style.BackgroundColor = Color.Yellow;
                e.Style.ForegroundColor = Color.Black;
            }
            e.Handled = true;
        }

        #endregion comment

    }
}