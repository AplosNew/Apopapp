using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.SfAutoComplete.XForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    public partial class TaskCreation2ndForm : ContentPage
    {
        public SQLiteConnection conn;
        string EmpId, CheckId, CrChkId,MasterId,ApprId;
        string Date, BaseLink; decimal i = 0;
        List<TaskAuditData> DataToSavex = new List<TaskAuditData>();
      
        public TaskCreation2ndForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<MasterIdFetchTable>();
            conn.CreateTable<DueDateTable>();
            var seconds = TimeSpan.FromSeconds(2);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var ID = (from y in conn.Table<MasterIdFetchTable>() select y.MasterId).ToList();
            MasterId = ID.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var IDx = (from y in conn.Table<DueDateTable>() select y.Date).ToList();
            Date = IDx.SingleOrDefault();
            Function();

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
        void Function()
        {
            CallCheckBy();
            CallCrheckBy();
            CallApproveBy();
        }
        async void CallCheckBy()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CheckPicker.DataSource = data;
                CheckPicker.DisplayMemberPath = "EmployeeName";
                CheckPicker.Margin = new Thickness(8, 3, 0, -3);
                CheckPicker.SelectionChanged += Check_select;
                CheckPicker.HeightRequest = 40;
                CheckPicker.TextSize = 16;
                CheckPicker.ShowBorder = true;
                CheckPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Check_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CheckPicker.SelectedItem;
            CheckId = selected.Id;
            string CheckName = selected.EmployeeName;
            DispFunc(CheckName);
        }

        async void DispFunc(string Name)
        {
            try { 
            string url =BaseLink+ "/api/MyTask/GetEmpDetails?Name=" + Name;
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].Designation;
                    var z = x[0].EmployeeCode;
                    var a = x[0].Department;
                    if (y != null)
                    {
                        desborder.IsVisible = true;
                        desg.IsVisible = true;
                        DesgnEntry.Text = y;
                    }
                    if (z != null)
                    {
                        empcode.IsVisible = true;
                        empborder.IsVisible = true;
                        EmpCodeEntry.Text = z;
                    }
                    if (a != null)
                    {
                        dep.IsVisible = true;
                        depborder.IsVisible = true;
                        DepEntry.Text = a;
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

        async void CallCrheckBy()
        {
            try {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CrosscheckPicker.DataSource = data;
                CrosscheckPicker.DisplayMemberPath = "EmployeeName";
                CrosscheckPicker.Margin = new Thickness(8, 3, 0, -3);
                CrosscheckPicker.SelectionChanged += Crheck_select;
                CrosscheckPicker.HeightRequest = 40;
                CrosscheckPicker.TextSize = 16;
                CrosscheckPicker.ShowBorder = true;
                CrosscheckPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Crheck_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CrosscheckPicker.SelectedItem;
            CrChkId = selected.Id;
            string chk = selected.EmployeeName;
            DispFunc1(chk);
        }

        async void DispFunc1(string Name)
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmpDetails?Name=" + Name;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].Designation;
                    var z = x[0].EmployeeCode;
                    var a = x[0].Department;
                    if (y != null)
                    {
                        desborder1.IsVisible = true;
                        desg1.IsVisible = true;
                        DesgnCEntry.Text = y;
                    }
                    if (z != null)
                    {
                        empcode1.IsVisible = true;
                        empborder1.IsVisible = true;
                        EmpCCodeEntry.Text = z;
                    }
                    if (a != null)
                    {
                        dep1.IsVisible = true;
                        depborder1.IsVisible = true;
                        DepEntry1.Text = a;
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

        async void CallApproveBy()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ApprovePicker.DataSource = data;
                ApprovePicker.DisplayMemberPath = "EmployeeName";
                ApprovePicker.Margin = new Thickness(8, 3, 0, -3);
                ApprovePicker.SelectionChanged += Approve_select;
                ApprovePicker.HeightRequest = 40;
                ApprovePicker.TextSize = 16;
                ApprovePicker.ShowBorder = true;
                ApprovePicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Approve_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ApprovePicker.SelectedItem;
            ApprId = selected.Id;
            string AppName = selected.EmployeeName;
            DispFunc2(AppName);
        }

        async void DispFunc2(string Name)
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmpDetails?Name=" + Name;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data.Count() > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].Designation;
                    var z = x[0].EmployeeCode;
                    var a = x[0].Department;
                    if (y != null)
                    {
                        desborder2.IsVisible = true;
                        desg2.IsVisible = true;
                        DesgnEntry2.Text = y;
                    }
                    if (z != null)
                    {
                        empcode2.IsVisible = true;
                        empborder2.IsVisible = true;
                        EmpCodeEntry2.Text = z;
                    }
                    if (a != null)
                    {
                        dep2.IsVisible = true;
                        depborder2.IsVisible = true;
                        DepEntry2.Text = a;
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

        private void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }
            if (CheckId != null)
            {
                i = 1;
                var tak = new TaskAuditData();
                tak.AddedFromIP = Ip.ToString();
                tak.AddedBy = EmpId;
                tak.AuthorizationType = "CheckBy";
                tak.DueDate = Date;
                tak.ResponsiblePersonId = CheckId;
                tak.isRead = "false";
                tak.isDone = "false";
                tak.isReadComment = "false";
                tak.TakenForNotification = "true";
                tak.TaskManagerMasterId = MasterId;
                DataToSavex.Add(tak);
            }
            if (ApprId != null)
            {
                i = 2;
                var takx = new TaskAuditData();
                takx.AddedFromIP = Ip.ToString();
                takx.AddedBy = EmpId;
                takx.AuthorizationType = "ApproveBy";
                takx.DueDate = Date;
                takx.ResponsiblePersonId = ApprId;
                takx.isRead = "false";
                takx.isDone = "false";
                takx.isReadComment = "false";
                takx.TakenForNotification = "true";
                takx.TaskManagerMasterId = MasterId;
                DataToSavex.Add(takx);
            }
            if (CrChkId != null)
            {
                i = 3;
                var taky = new TaskAuditData();
                taky.AddedFromIP = Ip.ToString();
                taky.AddedBy = EmpId;
                taky.AuthorizationType = "CrossCheckBy";
                taky.DueDate = Date;
                taky.ResponsiblePersonId = CrChkId;
                taky.isRead = "false";
                taky.isDone = "false";
                taky.isReadComment = "false";
                taky.TakenForNotification = "true";
                taky.TaskManagerMasterId = MasterId;
                DataToSavex.Add(taky);
            }
        }
        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {

                    submitbtn.IsVisible = false;
                    LoadData();
                    if (i != 0)
                    {
                        string url = BaseLink + "/api/Aud/MId/" + MasterId;
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        var resultx = await response.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(resultx);
                        if (Md.ToString().Equals("true"))
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Saved Sucessfully !!", "OK");
                            });
                        }
                        else
                        {
                            Device.BeginInvokeOnMainThread(() =>
                            {
                                DisplayAlert("Alert", "Something Wrong has happened", "OK");
                            });
                        }

                    }
                    else
                    {
                        Device.BeginInvokeOnMainThread(() =>
                         {
                             DisplayAlert("Alert", "You have to choose repsonsible Authority", "OK");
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
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You need an active internet connection! Please try again after connecting to the internet.", "OK");
                });
            }            
        }        
    }
}
