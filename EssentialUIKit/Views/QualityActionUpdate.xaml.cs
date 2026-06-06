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
using System.Threading.Tasks;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class QualityActionUpdate : ContentPage
    {
        public SQLiteConnection conn;
        public string ip, PlantId, BaseLink, Userid, sysadmin, EmpId;
        int Count = 0;
        public string ActionbyId , ParameterStaus , parameterId;
        string ReasonName, ReasonName1,ReasonName2,ReasonName3, ReasonName4, ReasonName5, ReasonName6, ReasonName7, ReasonName8, ReasonName9, ReasonName10, ReasonName11, ReasonName12, ReasonName13, ReasonName14, ReasonName15;
        string ActionTaken, ActionTaken1, ActionTaken2, ActionTaken3, ActionTaken4, ActionTaken5, ActionTaken6, ActionTaken7, ActionTaken8, ActionTaken9, ActionTaken10, ActionTaken11, ActionTaken12, ActionTaken13, ActionTaken14, ActionTaken15;
        string Remarks,Remarks1, Remarks2, Remarks3, Remarks4, Remarks5, Remarks6, Remarks7, Remarks8, Remarks9, Remarks10, Remarks11, Remarks12, Remarks13, Remarks14, Remarks15;
        string ID, ID1, ID2, ID3, ID4, ID5, ID6, ID7, ID8, ID9, ID10, ID11, ID12, ID13, ID14, ID15;
        List<QualityActionUpdateNew> DataToSave = new List<QualityActionUpdateNew>();
        public QualityActionUpdate(string ParameterId)
        {
            InitializeComponent();

            conn = DependencyService.Get<Isqlite>().GetConnection();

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

            var valuet = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            EmpId = valuet.SingleOrDefault();

            var valuez = (from y in conn.Table<EmpUtilityModel>() select y.PlantName).ToList();
            string Pname = valuez.SingleOrDefault();

            //PlantLbl.Text = "Plant:- " + Pname;

            var IDS = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
            string UserIds = IDS.SingleOrDefault();
            calluserinfo(UserIds);
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            ParameterStausPicker.Text = "InProgress";
            ParameterStaus = "InProgress";
            parameterId = ParameterId;
            ParameterStausPicker.SelectionChanged += ParameterStausPicker_select;
            #region Remarks
            remarks.TextChanged += Remarks_Change;
            remarks1.TextChanged += Remarks1_Change;
            remarks2.TextChanged += Remarks2_Change;
            remarks3.TextChanged += Remarks3_Change;
            remarks4.TextChanged += Remarks4_Change;
            remarks5.TextChanged += Remarks5_Change;
            remarks6.TextChanged += Remarks6_Change;
            remarks7.TextChanged += Remarks7_Change;
            remarks8.TextChanged += Remarks8_Change;
            remarks9.TextChanged += Remarks9_Change;
            remarks10.TextChanged += Remarks10_Change;
            remarks11.TextChanged += Remarks11_Change;
            remarks12.TextChanged += Remarks12_Change;
            remarks13.TextChanged += Remarks13_Change;
            remarks14.TextChanged += Remarks14_Change;

            #endregion Remarks
            #region ActionTaken
            actiobtaken.TextChanged += actiobtaken_Change;
            actiobtaken1.TextChanged += actiobtaken1_Change;
            actiobtaken2.TextChanged += actiobtaken2_Change;
            actiobtaken3.TextChanged += actiobtaken3_Change;
            actiobtaken4.TextChanged += actiobtaken4_Change;
            actiobtaken5.TextChanged += actiobtaken5_Change;
            actiobtaken6.TextChanged += actiobtaken6_Change;
            actiobtaken7.TextChanged += actiobtaken7_Change;
            actiobtaken8.TextChanged += actiobtaken8_Change;
            actiobtaken9.TextChanged += actiobtaken9_Change;
            actiobtaken10.TextChanged += actiobtaken10_Change;
            actiobtaken11.TextChanged += actiobtaken11_Change;
            actiobtaken12.TextChanged += actiobtaken12_Change;
            actiobtaken13.TextChanged += actiobtaken13_Change;
            actiobtaken14.TextChanged += actiobtaken14_Change;
            #endregion ActionTaken
            #region ReasonName
            reasonname.TextChanged += reasonname_Change;
            reasonname1.TextChanged += reasonname1_Change;
            reasonname2.TextChanged += reasonname2_Change;
            reasonname3.TextChanged += reasonname3_Change;
            reasonname4.TextChanged += reasonname4_Change;
            reasonname5.TextChanged += reasonname5_Change;
            reasonname6.TextChanged += reasonname6_Change;
            reasonname7.TextChanged += reasonname7_Change;
            reasonname8.TextChanged += reasonname8_Change;
            reasonname9.TextChanged += reasonname9_Change;
            reasonname10.TextChanged += reasonname10_Change;
            reasonname11.TextChanged += reasonname11_Change;
            reasonname12.TextChanged += reasonname12_Change;
            reasonname13.TextChanged += reasonname13_Change;
            reasonname14.TextChanged += reasonname14_Change;

            #endregion ReasonName
            CallQualityUpdate();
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

        async void CallQualityUpdate()
        {
            try
            {
                HttpClient client = new HttpClient();
                string Url = BaseLink + "/api/DetentionAPI/GetQualityActionUpdate?ParameterId=" + parameterId + "&SNO=";
                var result = await client.GetStringAsync(Url);
                var ResultList = JsonConvert.DeserializeObject<List<QualityActionUpdateNew>>(result);
                //Creationlist.ItemsSource = ResultList;
                if (ResultList != null)
                {
                    var x = ResultList.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        #region Entry View 
                        if (x[i].SNO == "1")
                        {
                            ID = x[i].Id;
                            reasonname.Text = x[i].ReasonName;
                            ReasonName = x[i].ReasonName;
                            actiobtaken.Text = x[i].ActionTaken;
                            ActionTaken = x[i].ActionTaken;
                            remarks.Text =  x[i].Remarks;
                            Remarks =  x[i].Remarks;
                            reasonname.IsEnabled = false;
                            actiobtaken.IsEnabled = false;
                            remarks.IsEnabled = false;
                        }
                        if (x[i].SNO == "2")
                        {
                            Count = 1;
                            frame1.IsVisible = true;
                            ID1 = x[i].Id;
                            reasonname1.Text = x[i].ReasonName;
                            ReasonName1 = x[i].ReasonName;
                            actiobtaken1.Text = x[i].ActionTaken;
                            ActionTaken1 = x[i].ActionTaken;
                            remarks1.Text = x[i].Remarks;
                            Remarks1 = x[i].Remarks;
                            reasonname1.IsEnabled = false;
                            actiobtaken1.IsEnabled = false;
                            remarks1.IsEnabled = false;
                        }
                        if (x[i].SNO == "3")
                        {
                            Count = 2;
                            frame2.IsVisible = true;
                            ID2 = x[i].Id;
                            reasonname2.Text = x[i].ReasonName;
                            ReasonName2 = x[i].ReasonName;
                            actiobtaken2.Text = x[i].ActionTaken;
                            ActionTaken2 = x[i].ActionTaken;
                            remarks2.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname2.IsEnabled = false;
                            actiobtaken2.IsEnabled = false;
                            remarks2.IsEnabled = false;

                        }
                        if (x[i].SNO == "4")
                        {
                            Count = 3;
                            frame3.IsVisible = true;
                            ID3 = x[i].Id;
                            reasonname3.Text = x[i].ReasonName;
                            ReasonName3 = x[i].ReasonName;
                            actiobtaken3.Text = x[i].ActionTaken;
                            ActionTaken3 = x[i].ActionTaken;
                            remarks3.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname3.IsEnabled = false;
                            actiobtaken3.IsEnabled = false;
                            remarks3.IsEnabled = false;

                        }
                        if (x[i].SNO == "5")
                        {
                            Count = 4;
                            frame4.IsVisible = true;
                            ID4 = x[i].Id;
                            reasonname4.Text = x[i].ReasonName;
                            ReasonName4 = x[i].ReasonName;
                            actiobtaken4.Text = x[i].ActionTaken;
                            ActionTaken4 = x[i].ActionTaken;
                            remarks4.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname4.IsEnabled = false;
                            actiobtaken4.IsEnabled = false;
                            remarks4.IsEnabled = false;

                        }
                        if (x[i].SNO == "6")
                        {
                            Count = 5;
                            frame5.IsVisible = true;
                            ID5 = x[i].Id;
                            reasonname5.Text = x[i].ReasonName;
                            ReasonName5 = x[i].ReasonName;
                            actiobtaken5.Text = x[i].ActionTaken;
                            ActionTaken5 = x[i].ActionTaken;
                            remarks5.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname5.IsEnabled = false;
                            actiobtaken5.IsEnabled = false;
                            remarks5.IsEnabled = false;

                        }
                        if (x[i].SNO == "7")
                        {
                            Count = 6;
                            frame6.IsVisible = true;
                            ID6 = x[i].Id;
                            reasonname6.Text = x[i].ReasonName;
                            ReasonName6 = x[i].ReasonName;
                            actiobtaken6.Text = x[i].ActionTaken;
                            ActionTaken6 = x[i].ActionTaken;
                            remarks6.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname6.IsEnabled = false;
                            actiobtaken6.IsEnabled = false;
                            remarks6.IsEnabled = false;

                        }
                        if (x[i].SNO == "8")
                        {
                            Count = 7;
                            frame7.IsVisible = true;
                            ID7 = x[i].Id;
                            reasonname7.Text = x[i].ReasonName;
                            ReasonName7 = x[i].ReasonName;
                            actiobtaken7.Text = x[i].ActionTaken;
                            ActionTaken7 = x[i].ActionTaken;
                            remarks7.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname7.IsEnabled = false;
                            actiobtaken7.IsEnabled = false;
                            remarks7.IsEnabled = false;

                        }
                        if (x[i].SNO == "9")
                        {
                            Count = 8;
                            frame8.IsVisible = true;
                            ID8 = x[i].Id;
                            reasonname8.Text = x[i].ReasonName;
                            ReasonName8 = x[i].ReasonName;
                            actiobtaken8.Text = x[i].ActionTaken;
                            ActionTaken8 = x[i].ActionTaken;
                            remarks8.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname8.IsEnabled = false;
                            actiobtaken8.IsEnabled = false;
                            remarks8.IsEnabled = false;

                        }
                        if (x[i].SNO == "10")
                        {
                            Count = 9;
                            frame9.IsVisible = true;
                            ID9 = x[i].Id;
                            reasonname9.Text = x[i].ReasonName;
                            ReasonName9 = x[i].ReasonName;
                            actiobtaken9.Text = x[i].ActionTaken;
                            ActionTaken9 = x[i].ActionTaken;
                            remarks9.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname9.IsEnabled = false;
                            actiobtaken9.IsEnabled = false;
                            remarks9.IsEnabled = false;

                        }
                        if (x[i].SNO == "11")
                        {
                            Count = 10;
                            frame10.IsVisible = true;
                            ID10 = x[i].Id;
                            reasonname10.Text = x[i].ReasonName;
                            ReasonName10 = x[i].ReasonName;
                            actiobtaken10.Text = x[i].ActionTaken;
                            ActionTaken10 = x[i].ActionTaken;
                            remarks10.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname10.IsEnabled = false;
                            actiobtaken10.IsEnabled = false;
                            remarks10.IsEnabled = false;

                        }
                        if (x[i].SNO == "12")
                        {
                            Count = 11;
                            frame11.IsVisible = true;
                            ID11 = x[i].Id;
                            reasonname11.Text = x[i].ReasonName;
                            ReasonName11 = x[i].ReasonName;
                            actiobtaken11.Text = x[i].ActionTaken;
                            ActionTaken11 = x[i].ActionTaken;
                            remarks11.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname11.IsEnabled = false;
                            actiobtaken11.IsEnabled = false;
                            remarks11.IsEnabled = false;

                        }
                        if (x[i].SNO == "13")
                        {
                            Count = 12;
                            frame12.IsVisible = true;
                            ID12 = x[i].Id;
                            reasonname12.Text = x[i].ReasonName;
                            ReasonName12 = x[i].ReasonName;
                            actiobtaken12.Text = x[i].ActionTaken;
                            ActionTaken12 = x[i].ActionTaken;
                            remarks12.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname12.IsEnabled = false;
                            actiobtaken12.IsEnabled = false;
                            remarks12.IsEnabled = false;

                        }
                        if (x[i].SNO == "14")
                        {
                            Count = 13;
                            frame13.IsVisible = true;
                            ID13 = x[i].Id;
                            reasonname13.Text = x[i].ReasonName;
                            ReasonName13 = x[i].ReasonName;
                            actiobtaken13.Text = x[i].ActionTaken;
                            ActionTaken13 = x[i].ActionTaken;
                            remarks13.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname13.IsEnabled = false;
                            actiobtaken13.IsEnabled = false;
                            remarks13.IsEnabled = false;

                        }
                        if (x[i].SNO == "15")
                        {
                            Count = 14;
                            frame14.IsVisible = true;
                            ID14 = x[i].Id;
                            reasonname14.Text = x[i].ReasonName;
                            ReasonName14 = x[i].ReasonName;
                            actiobtaken14.Text = x[i].ActionTaken;
                            ActionTaken14 = x[i].ActionTaken;
                            remarks14.Text = x[i].Remarks;
                            Remarks = x[i].Remarks;
                            reasonname14.IsEnabled = false;
                            actiobtaken14.IsEnabled = false;
                            remarks14.IsEnabled = false;

                        }

                        #endregion Entry View 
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
                    ActionbyId = w;
                    ResponsiblePicker.Text = z;
                    ResponsiblePicker1.Text = z;
                    ResponsiblePicker2.Text = z;
                    ResponsiblePicker3.Text = z;
                    ResponsiblePicker4.Text = z;
                    ResponsiblePicker5.Text = z;
                    ResponsiblePicker6.Text = z;
                    ResponsiblePicker7.Text = z;
                    ResponsiblePicker8.Text = z;
                    ResponsiblePicker9.Text = z;
                    ResponsiblePicker10.Text = z;
                    ResponsiblePicker11.Text = z;
                    ResponsiblePicker12.Text = z;
                    ResponsiblePicker13.Text = z;
                    ResponsiblePicker14.Text = z;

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
        private void ParameterStausPicker_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = ParameterStausPicker.SelectedItem;
            ParameterStaus = selected.ToString();
        }
        #region Remarks
        void Remarks_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks = newText;
        }
        void Remarks1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks1 = newText;
        }
        void Remarks2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks2 = newText;
        }
        void Remarks3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks3 = newText;
        }
        void Remarks4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks4 = newText;
        }
        void Remarks5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks5 = newText;
        }
        void Remarks6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks6 = newText;
        }
        void Remarks7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks7 = newText;
        }
        void Remarks8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks8 = newText;
        }
        void Remarks9_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks9 = newText;
        }
        void Remarks10_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks10 = newText;
        }
        void Remarks11_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks11 = newText;
        }
        void Remarks12_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks12 = newText;
        }
        void Remarks13_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks13 = newText;
        }
        void Remarks14_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            Remarks14 = newText;
        }

        #endregion Remarks
        #region Action Taken
        void actiobtaken_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken = newText;
        }
        void actiobtaken1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken1 = newText;
        }
        void actiobtaken2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken2 = newText;
        }
        void actiobtaken3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken3 = newText;
        }
        void actiobtaken4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken4 = newText;
        }
        void actiobtaken5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken5 = newText;
        }
        void actiobtaken6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken6 = newText;
        }
        void actiobtaken7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken7 = newText;
        }
        void actiobtaken8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken8 = newText;
        }
        void actiobtaken9_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken9 = newText;
        }
        void actiobtaken10_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken10 = newText;
        }
        void actiobtaken11_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken11 = newText;
        }
        void actiobtaken12_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken12 = newText;
        }
        void actiobtaken13_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken13 = newText;
        }
        void actiobtaken14_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ActionTaken14 = newText;
        }

        #endregion Action Taken
        #region ReasonName
        void reasonname_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName = newText;
        }
        void reasonname1_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName1 = newText;
        }
        void reasonname2_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName2 = newText;
        }
        void reasonname3_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName3 = newText;
        }
        void reasonname4_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName4 = newText;
        }
        void reasonname5_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName5 = newText;
        }
        void reasonname6_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName6 = newText;
        }
        void reasonname7_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName7 = newText;
        }
        void reasonname8_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName8 = newText;
        }
        void reasonname9_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName9 = newText;
        }
        void reasonname10_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName10 = newText;
        }
        void reasonname11_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName11 = newText;
        }
        void reasonname12_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName12 = newText;
        }
        void reasonname13_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName13 = newText;
        }
        void reasonname14_Change(object sender, TextChangedEventArgs e)
        {
            var newText = e.NewTextValue;
            ReasonName14 = newText;
        }

        #endregion ReasonName
        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            Count++;

            if (Count == 1)
            {
                frame1.IsVisible = true;
            }

            if (Count == 2)
            {
                frame2.IsVisible = true;
            }
            if (Count == 3)
            {
                frame3.IsVisible = true;
            }
            if (Count == 4)
            {
                frame4.IsVisible = true;
            }
            if (Count == 5)
            {
                frame5.IsVisible = true;
            }
            if (Count == 6)
            {
                frame6.IsVisible = true;
            }
            if (Count == 7)
            {
                frame7.IsVisible = true;
            }
            if (Count == 8)
            {
                frame8.IsVisible = true;
            }
            if (Count == 9)
            {
                frame9.IsVisible = true;
            }
            if (Count == 10)
            {
                frame10.IsVisible = true;
            }
            if (Count == 11)
            {
                frame11.IsVisible = true;
            }
            if (Count == 12)
            {
                frame12.IsVisible = true;
            }
            if (Count == 13)
            {
                frame13.IsVisible = true;
            }
            if (Count == 14)
            {
                frame14.IsVisible = true;
            }

        }

        void LoadData()
        {
            #region Save
            if (ReasonName != null && ActionTaken != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "1";
                    scan.ActionTaken = ActionTaken;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName1 != null && ActionTaken1 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "2";
                    scan.ActionTaken = ActionTaken1;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks1;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName1;
                    scan.Id = ID1;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName2 != null && ActionTaken2 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "3";
                    scan.ActionTaken = ActionTaken2;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks2;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID2;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName3 != null && ActionTaken3 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "4";
                    scan.ActionTaken = ActionTaken3;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks3;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID3;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName4 != null && ActionTaken4 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "5";
                    scan.ActionTaken = ActionTaken4;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks4;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID4;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName5 != null && ActionTaken5 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "6";
                    scan.ActionTaken = ActionTaken5;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks5;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID5;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName6 != null && ActionTaken6 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "7";
                    scan.ActionTaken = ActionTaken6;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks6;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID6;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName7 != null && ActionTaken7 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "8";
                    scan.ActionTaken = ActionTaken7;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks7;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID7;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName8 != null && ActionTaken8 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "9";
                    scan.ActionTaken = ActionTaken8;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks8;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID8;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName9 != null && ActionTaken9 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "10";
                    scan.ActionTaken = ActionTaken9;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks9;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID9;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName10 != null && ActionTaken10 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "11";
                    scan.ActionTaken = ActionTaken10;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks10;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID10;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName11 != null && ActionTaken11 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "12";
                    scan.ActionTaken = ActionTaken11;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks11;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID11;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName12 != null && ActionTaken12 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "13";
                    scan.ActionTaken = ActionTaken12;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks12;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID12;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName13 != null && ActionTaken13 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "14";
                    scan.ActionTaken = ActionTaken13;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks13;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID13;
                    scan.UpdatedBy = UserId;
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
            if (ReasonName14 != null && ActionTaken14 != null)
            {

                try
                {
                    var IpAddress = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();
                    string ip = IpAddress.ToString();
                    var valuex = (from y in conn.Table<AplosUser>() select y.AplosId).ToList();
                    string UserId = valuex.SingleOrDefault();
                    var scan = new QualityActionUpdateNew();
                    scan.SNO = "15";
                    scan.ActionTaken = ActionTaken14;
                    scan.ActionById = ActionbyId;
                    scan.Remarks = Remarks14;
                    scan.ParameterId = parameterId;
                    scan.ReasonName = ReasonName;
                    scan.Id = ID14;
                    scan.UpdatedBy = UserId;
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

            #endregion Save
        }
        private async void Save_clicked(object sender, EventArgs e)
        {

            submit.IsEnabled = false;
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    if (ReasonName != null && ActionTaken != null)
                    {
                        LoadData();
                        string urlx = BaseLink + "/api/DetentionAPI/PostQualityActionUpdate?PId=" + parameterId + "&Status=" + ParameterStaus;
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");

                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                        var resultx = await responsex.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString().Contains("QATM"))
                        {
                            DataToSave.Clear();
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Successfully !!", "OK");
                            });
                           // await Navigation.PushAsync(new QualityAction());
                            submit.IsEnabled = true;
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                    submit.IsEnabled = true;
                });
            }
        }
    }
}