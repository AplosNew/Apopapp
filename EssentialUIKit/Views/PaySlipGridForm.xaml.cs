using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PaySlipGridForm : ContentPage
    {
        string CompId, Year, PlantId,BaseLink, EmpId,EmpName,GpId, EarnedHead = "", DeductionHead = ""; 
        int Month; double EarnedActVal, EarnedPayVal, DeductedActVal,DeductedPayVal;

        private ObservableCollection<DataGridEarning> earnInfo;
        public ObservableCollection<DataGridEarning> EarnInfoCollection
        {
            get { return earnInfo; }
            set { this.earnInfo = value; }
        }


        private ObservableCollection<DataGridBasic> basicInfo;
        public ObservableCollection<DataGridBasic> BasicInfoCollection
        {
            get { return basicInfo; }
            set { this.basicInfo = value; }
        }

        private ObservableCollection<DataGridDeduction> dedInfo;
        public ObservableCollection<DataGridDeduction> DedInfoCollection
        {
            get { return dedInfo; }
            set { this.dedInfo = value; }
        }

        private ObservableCollection<DataGridLeave> leaveInfo;
        public ObservableCollection<DataGridLeave> LeaveInfoCollection
        {
            get { return leaveInfo; }
            set { this.leaveInfo = value; }
        }

        private ObservableCollection<DataGridLeaveMaster> leavemasterInfo;
        public ObservableCollection<DataGridLeaveMaster> LeaveMasterInfoCollection
        {
            get { return leavemasterInfo; }
            set { this.leavemasterInfo = value; }
        }

        string  EmpSysId;
        public SQLiteConnection conn;

        public PaySlipGridForm(string C,string P,string E,string Y,int M,string G,string Ex,string B)
        {
            InitializeComponent();
            CompId = C;PlantId = P;GpId = G;
            EmpId = E;Year = Y;Month = M;EmpName = Ex;BaseLink = B;
            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            earnInfo = new ObservableCollection<DataGridEarning>();
            dedInfo = new ObservableCollection<DataGridDeduction>();
            leaveInfo = new ObservableCollection<DataGridLeave>(); 
            basicInfo = new ObservableCollection<DataGridBasic>();
            leavemasterInfo = new ObservableCollection<DataGridLeaveMaster>();
            Function();


            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<MasterIdFetchTable>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpSysId = valuex.SingleOrDefault();
            callempbankdetail(EmpSysId);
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
        async void callempbankdetail(string EmpCode)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string Url = BaseLink + "/api/DetentionAPI/GetEmployeeBankDetail?EmpSysId=" + EmpCode;
                    var result = await client.GetStringAsync(Url);
                    var ResultList = JsonConvert.DeserializeObject<List<Default2>>(result);
                    Empinfodetail.IsVisible = true;
                    Empinfodetail.ItemsSource = ResultList;
                    Label5.IsVisible = true;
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
        public async void Function()
        {
            try
            {
                string url =BaseLink+ "/api/MyAppPaySlip/GetData?CGId=" + GpId + "&CompId=" + CompId + "&plantId=" + PlantId + "&year=" + Year + "&month=" + Month + "&EmpId=" + EmpId + "&languageId=1&isActive=true&isSep=false&isMaternity=false";
                string json = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetStringAsync();
                json = JsonConvert.DeserializeObject<string>(json);
                MasterPaySlipData model = JsonConvert.DeserializeObject<MasterPaySlipData>(json);
                if (model != null)
                {
                    double netpay = model.NetPay;
                    double CTC = model.StrCTC;
                    double totalded = model.TotalDeduction;
                    double totalearn = model.TotalEarning;
                    string empcode = model.EmployeeCode;
                    string empstat = model.EmployeeStatus;
                    string DOJ = model.DOJ;
                    string DOB = model.DOB;

                    basicInfo.Add(new DataGridBasic("Code", empcode, "Earning", totalearn.ToString()));
                    basicInfo.Add(new DataGridBasic("Name", EmpName, "Deduction", totalded.ToString()));
                    basicInfo.Add(new DataGridBasic("Status", empstat, "NetPay", netpay.ToString()));
                    basicInfo.Add(new DataGridBasic("DOB", DOB, "", ""));
                    basicInfo.Add(new DataGridBasic("DOJ", DOJ, "", ""));


                    dataGrid3.IsVisible = true;
                    dataGrid3.ItemsSource = BasicInfoCollection;
                    Label3.IsVisible = true;

                   
                    var x = model.actearning.ToArray();
                    var y = model.earning.ToArray();

                    if (x.Count() > 0 && y.Count() > 0)
                    {
                        dataGrid.IsVisible = true;
                        int Counter = x.Count();
                        for (int i = 0; i < Counter; i++)
                        {
                            EarnedHead = x[i].Text;
                            EarnedActVal = x[i].Value;
                            EarnedPayVal = y[i].Value;
                            earnInfo.Add(new DataGridEarning(EarnedHead, EarnedActVal, EarnedPayVal));
                        }
                        dataGrid.ItemsSource = EarnInfoCollection;
                        Label1.IsVisible = true;
                    }

                    var z = model.actdeduction.ToArray();
                    var a = model.deduction.ToArray();

                    if (z.Count() > 0 && a.Count() > 0)
                    {
                        dataGrid1.IsVisible = true;
                        int Counterx = z.Count();
                        for (int i = 0; i < Counterx; i++)
                        {
                            DeductionHead = z[i].Text;
                            DeductedActVal = z[i].Value;
                            DeductedPayVal = a[i].Value;
                            dedInfo.Add(new DataGridDeduction(DeductionHead, DeductedActVal, DeductedPayVal));
                        }
                        dataGrid1.ItemsSource = DedInfoCollection;
                    }

                    string TotalAb = model.TotalAbsent; 
                    double PayDay = model.PayDay;
                    double LWP = model.LWP; string TotalPresent = model.TotalPresent;
                    string TotalWeekOff = model.TotalWeekOff;
                    string Holiday = model.TotalHoliDay; string leave = model.TotalLv;
                    
                    leaveInfo.Add(new DataGridLeave("Present", TotalPresent));
                    leaveInfo.Add(new DataGridLeave("Absent", TotalAb));
                    leaveInfo.Add(new DataGridLeave("LWP", LWP.ToString()));
                    leaveInfo.Add(new DataGridLeave("W Off", TotalWeekOff));
                    leaveInfo.Add(new DataGridLeave("Holiday", Holiday));
                    leaveInfo.Add(new DataGridLeave("Leave", leave));
                    leaveInfo.Add(new DataGridLeave("Pay Days", PayDay.ToString()));

                    dataGrid2.IsVisible = true;
                    dataGrid2.ItemsSource = LeaveInfoCollection;
                    Label2.IsVisible = true;

                    var lvm = model.Lvx.ToArray();

                    if (lvm.Count() > 0 )
                    {
                        dataGrid4.IsVisible = true;
                        int Counterb = lvm.Count();
                        for (int i = 0; i < Counterb; i++)
                        {
                            string Lv = lvm[i].Text;
                            double Val = lvm[i].Value;
                            leavemasterInfo.Add(new DataGridLeaveMaster(Lv, Val.ToString()));
                        }
                        dataGrid4.ItemsSource = LeaveMasterInfoCollection;
                        Label4.IsVisible = true;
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

        protected override bool OnBackButtonPressed()
        {
            Device.BeginInvokeOnMainThread(async () =>
            {
                await Navigation.PushAsync(new MyAppHomePage());

            });
            return true;
        }
    }
}