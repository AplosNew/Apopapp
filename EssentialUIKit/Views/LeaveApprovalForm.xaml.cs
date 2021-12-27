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
    public partial class LeaveApprovalForm : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink,GroupId, EmpType, CompId,PlantId;
        List<LeaveVM> DataToSave = new List<LeaveVM>();

        private ObservableCollection<DataGridLeaveApproval> leaveapprovalInfo;

        public ObservableCollection<DataGridLeaveApproval> LeaveApprovalCollection
        {
            get { return leaveapprovalInfo; }
            set { this.leaveapprovalInfo = value; }
        }

        public LeaveApprovalForm()
        {
            InitializeComponent();
          
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();

            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();

            var value = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = value.SingleOrDefault();

            leaveapprovalInfo = new ObservableCollection<DataGridLeaveApproval>();

            var seconds = TimeSpan.FromSeconds(0.5);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            EmpTypeFunction();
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

        public async void EmpTypeFunction()
        {
            try
            {
                string urly = BaseLink + "/api/EmployeeData/GetEmpType?EmpId=" + EmpId;
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (datay.Count() > 0)
                {
                    foreach (MyClass emp in datay)
                    {
                        EmpType = emp.EmpType;
                    }

                }
                if (EmpType != "Guest")
                {

                    string urlx = BaseLink + "/api/LeaveSystem/GetEmp?EmpId=" + EmpId;
                    var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                    if (datax != null)
                    {
                        foreach (LeaveData emp in datax)
                        {
                            PlantId = emp.PlantID;
                            CompId = emp.CompanyId;                           
                        }
                        LeaveDataFunction();
                    }                   
                }
                else
                {
                    Device.BeginInvokeOnMainThread(() =>
                    {
                        DisplayAlert("Alert", "Hi there, Guest User you can not Approve Leave !! ", "OK");
                    });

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

        public async void LeaveDataFunction()
        {
            try
            {
                string urly = BaseLink + "/api/LeaveSystem/GetLeaveApprovalList?CGId="+GroupId+ "&plantId="+PlantId+ "&isControlAdmin=false&isSysAdmin=false&EmpId=" + EmpId+ "&CompId="+CompId;
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveVM>>();
                if (datay.Count() > 0)
                {
                    foreach (LeaveVM emp in datay)
                    {
                        string EmpCode = emp.EmployeeCode;
                        string EmpName = emp.EmployeeName;
                        string DOJ = emp.DOJ;
                        string Desgn = emp.GivenDesignation;
                        string Entity = emp.Entity;
                        string leaveName = emp.LeaveName;
                        string FromDate = emp.FromDate;
                        string ToDate = emp.ToDate;
                        string LDays = emp.LeaveDays;
                        leaveapprovalInfo.Add(new DataGridLeaveApproval(EmpCode, EmpName,DOJ,Desgn, leaveName,FromDate,ToDate,LDays,Entity));
                    }
                    dataGrid.IsVisible = true;
                    ApproveBtn.IsVisible = true;
                    RejectBtn.IsVisible = true;
                    dataGrid.ItemsSource = LeaveApprovalCollection;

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

        void LoadData()
        {
            //var ad = new LeaveVM();
            //ad.EmployeeID = UserId;
            //ad.InOutParam = "In";
            //ad.EmpSystemId = empsystemId;
            //ad.AddedFromIP = Ip.ToString();
            //ad.WorkDate = Date;
            //DataToSave.Add(ad);
        }

        private void ApproveBtn_Clicked(object sender, EventArgs e)
        {

        }

        private void RejectBtn_Clicked(object sender, EventArgs e)
        {

        }
        private void dataGrid_SelectionChanged(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            //var selectedItem = Convert.to e.AddedItems[0]; //dataGrid.CurrentItem; 
            //var x = selectedItem.ToString();
            //var y = x[0].employeeid;

            //var ad = new LeaveVM();
            //ad.EmployeeID = UserId;
            //ad.InOutParam = "In";
            //ad.EmpSystemId = empsystemId;
            //ad.AddedFromIP = Ip.ToString();
            //ad.WorkDate = Date;
           // DataToSave.Add(ad);
        }


    }
}