using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class LeaveApprovalForm : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, BaseLink, GroupId, EmpType, CompId, PlantId, API = "/api/LeaveSystem/",Reason="";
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

        #region DataSet Functions
       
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
                string urly = BaseLink + API + "GetLeaveApprovalList?plantId=" + PlantId + "&isControlAdmin=false&isSysAdmin=false&EmpId=" + EmpId + "&CompId=" + CompId;
                var datay = await urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveVM>>();
                if (datay.Count() > 0)
                {
                    foreach (LeaveVM emp in datay)
                    {
                        string EmpCode = emp.EmployeeCode;
                        string EmpxId = emp.EmployeeID;
                        string LvtrnsId = emp.LvTransSystemID;
                        string EmpName = emp.EmployeeName;
                        string DOJ = emp.DOJ;
                        string Desgn = emp.GivenDesignation;
                        string LTSystemId = emp.LTSystemID;
                        string CalanderId = emp.CalanderYearID;
                        string Entity = emp.Entity;
                        string leaveName = emp.LeaveName;
                        string FromDate = emp.FromDate;
                        string ToDate = emp.ToDate;
                        string LDays = emp.LeaveDays;
                        string EmployeePlant = emp.PlantId;
                        string EmpCompany = emp.CompanyId;
                        leaveapprovalInfo.Add(new DataGridLeaveApproval(EmpCode, EmpName, DOJ, Desgn, leaveName, FromDate, ToDate, LDays, Entity, EmpxId, LvtrnsId,EmployeePlant,EmpCompany,CalanderId, LTSystemId,false));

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
            try
            {
                var records = dataGrid.View.Records;
                foreach (var record in records)
                {
                    var x = (DataGridLeaveApproval)record.Data;
                    if (x.IsCheck == true)
                    {
                        var ad = new LeaveVM();
                        ad.EmployeeID = x.EmployeeId;
                        ad.LvTransSystemID = x.LvTransactionId;
                        ad.FromDate = x.FromDate;
                        ad.ToDate = x.ToDate;
                        ad.UserId = EmpId;
                        ad.GroupID = GroupId;
                        ad.PlantId = x.EmpPlant;
                        ad.CompanyId = x.EmpCompany;
                        ad.CalanderYearID = x.CalanderYearID;
                        ad.LTSystemID = x.LTSystemId;
                        DataToSave.Add(ad);
                    }
                }
            }
            catch(Exception)
            {
               
            }
        }

        private void dataGrid_SelectionChanged(object sender, Syncfusion.SfDataGrid.XForms.GridSelectionChangedEventArgs e)
        {
            try
            {

                //var records = dataGrid.View.Records;
                //foreach (var record in records)
                //{
                //    DataRow dr = record.Data as DataRow;
                //    dr.BeginEdit();
                //    dr["IsCheck"] = false;
                //    dr.EndEdit();
                //}

                    
                var addedItem =dataGrid.SelectedItems;
                foreach (var record in addedItem)
                {
                   // addedItem.
                    //dataGrid.SelectedItems.
                  //  this.dataGrid.BeginEdit(;
                    DataRow dr = record as DataRow;
                    dr.BeginEdit();
                    dr["IsCheck"] = true;
                    dr.EndEdit();
                }
                
            }
            catch(Exception ex)
            {
                throw ex;
            }
            
        }


        #endregion

         #region Saving Functions 

         private async void ApproveBtn_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    LoadData();
                    if (DataToSave.Count > 0)
                    {
                        string urlx = BaseLink + API + "LeaveApprove";
                        var clientx = new HttpClient();
                        clientx.BaseAddress = new Uri(urlx);
                        clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await clientx.PostAsync(urlx, contentx);
                        var resultx = await response.Content.ReadAsStringAsync();
                        var MasterId = JsonConvert.DeserializeObject(resultx);
                        if (MasterId.ToString() == "true")
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Leave Approved Successfully !!", "OK");

                            });
                            DataToSave.Clear();
                            await Navigation.PushAsync(new LeaveApprovalForm());

                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", MasterId.ToString(), "OK");
                            });
                        }
                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Plz Choose Leave you want to Approve ...", "OK");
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
        }

         private async void RejectBtn_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try
                {
                    LoadData();
                    if (DataToSave.Count > 0)
                    {
                        string HiEmoji = new Emoji(0x1F917).ToString();
                        Reason = await DisplayPromptAsync("Hi  " + HiEmoji, "Could you plz update the reason for Cancellation ?");

                        if (string.IsNullOrEmpty(Reason) == false)
                        {
                            string urlx = BaseLink + "/api/Reject/Reason/" + Reason;
                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await clientx.PostAsync(urlx, contentx);
                            var resultx = await response.Content.ReadAsStringAsync();
                            var MasterId = JsonConvert.DeserializeObject(resultx);
                            if (MasterId.ToString() == "true")
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Leave Rejected Successfully !!", "OK");

                                });
                                DataToSave.Clear();
                                await Navigation.PushAsync(new LeaveApprovalForm());
                            }
                            else
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", MasterId.ToString(), "OK");
                                });
                            }
                        }
                    }                                                                                                                                                                                                                                                                                                  
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Plz Choose Leave you want to Reject ...", "OK");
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
        }

         #endregion
    }
     
}