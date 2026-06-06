using EssentialUIKit.Models;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SQLite;
using Model = EssentialUIKit.Models.TaskNotificationsListModel;
using System.Linq;
using Plugin.Connectivity;
using Flurl.Http;
using System.Collections.Generic;
using Xamarin.Essentials;
using System.Net.Mail;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class AppDeciderForm
    {

        string BaseLink = "", PlayStoreVersion = "", Uid;
        public SQLiteConnection conn;
        Int64 CountVal1;
        public string EmpId;
        public AppDeciderForm()
        {
            InitializeComponent();
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });

            /*var startTimeSpan = TimeSpan.Zero;
            var periodTimeSpan = TimeSpan.FromSeconds(1);

            var timer = new System.Threading.Timer((e) =>
            {
                callVersionChecker();
            }, null, startTimeSpan, periodTimeSpan);*/

            VersionTracking.Track();

            var count1 = (from y in conn.Table<AuthModel>() select y.Id).ToList();
            CountVal1 = count1.Count();

            var countx = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = countx.SingleOrDefault();
            var valuex = (from y in conn.Table<EmpUserInfo>() select y.UserId).ToList();
            Uid = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuey.SingleOrDefault();
            var A = (from f in conn.Table<EmpUserInfo>() select f.UserId).ToList();
            string ui1 = A.SingleOrDefault();

            callEmployeeCheck();
            if (EmpId == null)
            {
                myappicon.IsVisible = false;
                dashboard.IsVisible = false;
                dashboard2.IsVisible = false;
            }
            
            if (ui1 != null)
            {
                callHRMSvisibleapi();
                callOperationvisibleapi();
                callTransectionvisibleapi();
                callCheckApproveapi();
            }
            else
            {
                operationtab.IsVisible = false;
                utilitytab.IsVisible = false;
            }
            if (CountVal1 > 0)
            {
                callVersionChecker();
            }
            var valx = (from yx in conn.Table<EmpUtilityModel>() select yx.CompanyName).ToList();
            string cp = valx.SingleOrDefault();
            if (cp == null)
            {
                titletext.Text = "aPOP International PVT LDT";
            }
            else
            {
                titletext.Text = cp;
            }
            CallDashboard();
           // callTaskAlert();
            
        }

        async void callEmployeeCheck()
        {
            string Url = BaseLink + "/api/DetentionAPI/GetActiveEmployee?EmpSysId=" + EmpId;
            var dataxz = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
            if (dataxz.Count > 0)
            {
                var x = dataxz.ToArray();
                if (x[0].Value == "Active")
                {

                }
                else
                {
                    System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
                }
            }


        }

        async void CallDashboard()
        {
            string url = BaseLink + "/api/DetentionAPI/GetDeshboard?UserId=" + EmpId;

            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Default2>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    for (int i = 0; i < x.Count(); i++)
                    {
                        if (x[i].Name == "GRNCount")
                        {
                            grn.Text = x[i].Value;
                            if (grn.Text != "0")
                            {
                                grn.TextColor = Color.Red;
                                grntext.TextColor = Color.Red;
                            }
                            
                        }
                        if (x[i].Name == "RequisitionCount")
                        {
                            requisition.Text = x[i].Value;
                            if (requisition.Text != "0")
                            {
                                requisition.TextColor = Color.Red;
                                requisitiontext.TextColor = Color.Red;
                            }
                           
                        }


                        if (x[i].Name == "POCount")
                        {
                            po.Text = x[i].Value;
                            if (po.Text != "0")
                            {
                                po.TextColor = Color.Red;
                                potext.TextColor = Color.Red;
                            }
                           
                        }
                        if (x[i].Name == "ServicePOCount")
                        {
                            survicepo.Text = x[i].Value;
                            if (survicepo.Text != "0")
                            {
                                survicepo.TextColor = Color.Red;
                                survicepotext.TextColor = Color.Red;
                            }
                           
                        }

                        if (x[i].Name == "AdvanceCount")
                        {
                            advance.Text = x[i].Value;
                            if (advance.Text != "0")
                            {
                                advance.TextColor = Color.Red;
                                advancetext.TextColor = Color.Red;
                            }
                            
                        }

                        if (x[i].Name == "ExpenseCount")
                        {
                            expense.Text = x[i].Value;
                            if (expense.Text != "0")
                            {
                                expense.TextColor = Color.Red;
                                expensetext.TextColor = Color.Red;
                            }
                            
                        }

                        if (x[i].Name == "IssueCount")
                        {
                            issue.Text = x[i].Value;
                            if (issue.Text != "0")
                            {
                                issue.TextColor = Color.Red;
                                issuetext.TextColor = Color.Red;
                            }
                            
                        }

                        if (x[i].Name == "LeaveCount")
                        {
                            leave.Text = x[i].Value;
                            if (leave.Text != "0")
                            {
                                leave.TextColor = Color.Red;
                                leavetext.TextColor = Color.Red;
                            }
                        }

                        if (x[i].Name == "TaskCount")
                        {
                            task.Text = x[i].Value;
                            if (task.Text != "0")
                            {
                                task.TextColor = Color.Red;
                                tasktext.TextColor = Color.Red;
                            }
                        }

                        if (x[i].Name == "ServiceAckCount")
                        {
                            surviceacknowledgement.Text = x[i].Value;
                            if (surviceacknowledgement.Text != "0")
                            {
                                surviceacknowledgement.TextColor = Color.Red;
                                surviceacktext.TextColor = Color.Red;
                            }
                        }
                        if (x[i].Name == "GatePassCount")
                        {
                            gatepass.Text = x[i].Value;
                            if (gatepass.Text != "0")
                            {
                                gatepass.TextColor = Color.Red;
                                gatepasstext.TextColor = Color.Red;
                            }
                        }
                        if (x[i].Name == "InvoiceRemarks")
                        {
                            invoiceremarks.Text = x[i].Value;
                            if (invoiceremarks.Text != "0")
                            {
                                invoiceremarks.TextColor = Color.Red;
                                invtext.TextColor = Color.Red;
                            }
                        }
                        #region total
                        int val1 = int.Parse(grn.Text);
                        int val2 = int.Parse(task.Text);
                        int val3 = int.Parse(expense.Text);
                        int val4 = int.Parse(issue.Text);
                        int val5 = int.Parse(leave.Text);
                        int val7 = int.Parse(advance.Text);
                        int val8 = int.Parse(survicepo.Text);
                        int val9 = int.Parse(requisition.Text);
                        int val10 = int.Parse(surviceacknowledgement.Text);
                        int val11 = int.Parse(po.Text);
                        int val12 = int.Parse(gatepass.Text);
                        int val13 = int.Parse(invoiceremarks.Text);

                        int Ttl = val1 + val2 + val3 + val4 + val5 + val7 + val8 + val9 + val10 + val11 + val12 + val13;
                        total.Text = Ttl.ToString();
                        if (total.Text != "0")
                        {
                            total.TextColor = Color.Red;
                            totaltext.TextColor = Color.Red;
                        }
                        #endregion total

                    }

                }
               // callPopAlert();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }
        #region popup Notification 
        /*async void callPopAlert()
        {
            if(total.Text.ToString().Equals(0))
            {

            }
            else
            {
                await DisplayAlert("Notification", "Task:" + task.Text + "                  " + "GRN:" + grn.Text + "\n" +"Expenses:" + expense.Text + "           " + "Issue Slip:" + issue.Text 
                    + "\n" + "Leave:" + leave.Text + "               " + "Service:" + survice.Text + "\n" + "Advance:" + advance.Text + "           " + "Service PO:" + survicepo.Text
                    + "\n" + "PR:" + requisition.Text + "                   " + "Service Ack:" + surviceacknowledgement.Text + "\n" + "PO:" + po.Text + "                   " + "Gate Pass:" + gatepass.Text, "ok");
            }
        }*/

        #endregion popup Notification 


        async void callHRMSvisibleapi()
        {
            List<Authentication> list = new List<Authentication>();
            string url4 = BaseLink + "/api/DetentionAPI/getModuleaccess?userid=" + Uid + "&Moduleid=" + 2;
            var data14 = await url4.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            foreach (var item in data14)
            {
                list.Add(item);
                if (list.Count() > 0)
                {
                    utilitytab.IsVisible = true;
                }
               
            }
        }
        async void callOperationvisibleapi()
        {
            List<Authentication> list = new List<Authentication>();
            string url4 = BaseLink + "/api/DetentionAPI/getModuleaccess?userid=" + Uid + "&Moduleid=" + 3;
            var data14 = await url4.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            if (data14 != null)
            {
                foreach (var item in data14)
                {
                    list.Add(item);
                    if(list.Count() > 0)
                    {
                        operationtab.IsVisible = true;
                    }
                   
                }
            }


        }

        async void callTransectionvisibleapi()
        {
            List<Authentication> list = new List<Authentication>();
            string url4 = BaseLink + "/api/DetentionAPI/getModuleaccess?userid=" + Uid + "&Moduleid=" + 22;
            var data14 = await url4.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            if (data14 != null)
            {
                foreach (var item in data14)
                {
                    list.Add(item);
                    if (list.Count() > 0)
                    {
                        transectiontab.IsVisible = true;
                    }

                }
            }


        }

        async void callCheckApproveapi()
        {
            List<Authentication> list = new List<Authentication>();
            string url4 = BaseLink + "/api/DetentionAPI/getModuleaccess?userid=" + Uid + "&Moduleid=" + 23;
            var data14 = await url4.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Authentication>>();
            if (data14 != null)
            {
                foreach (var item in data14)
                {
                    list.Add(item);
                    if (list.Count() > 0)
                    {
                        checkingtab.IsVisible = true;
                    }

                }
            }


        }

        async void callVersionChecker()
        {
            try
            {
                var currentVersion = VersionTracking.CurrentVersion;

                string url = BaseLink + "/api/MyTask/GetPlayStoreAppVersion";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TestClass>>();
                if (data.Count > 0)
                {
                    var x = data.ToArray();
                    var y = x[0].Version;
                    PlayStoreVersion = y;
                }

                int result = Convert.ToInt32(String.Compare(currentVersion, PlayStoreVersion));

                if (result < 0)
                {
                    bool isActionSelected = false;
                    while (!isActionSelected)
                    {
                        string Message = "Plz,download the newest version of apop.";

                        string action = await DisplayActionSheet(Message, "", "Update");
                        if (action == "Update")
                        {
                            isActionSelected = true;
                            string uri = "https://play.google.com/store/apps/details?id=com.xamarin.uikit";
                            await Browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
                        }
                        
                        else
                        {
                            isActionSelected = false;
                        }
                    }
                    #region Commt
                    /* Device.BeginInvokeOnMainThread(async () =>
                     {
                         string Message = "Plz,download the newest version of apop.";

                         string action = await DisplayActionSheet(Message, "", "Update");
                         if (action == "Update")
                         {
                             string uri = "https://play.google.com/store/apps/details?id=com.xamarin.uikit";
                             await Browser.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
                         }

                         else
                         {
                             return;
                         }
                     });
                    */
                    #endregion Commt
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

        #region Dashboard Click
        private async void Invremarkstap(object sender, EventArgs e)
        {
            if(transectiontab.IsVisible)
            {
                await Navigation.PushAsync(new InvoiceRemarks());
            }
            else
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", "You don't have Permission.", "OK");
                });
            }
        }
        #endregion Dashboard Click

        private async void ImageBtnClick(object sender, EventArgs e)
        {
            // Application.Current.Properties["IsLoggedIn"] = Boolean.FalseString;
            await Navigation.PushAsync(new AuthPage());
        }

        private async void Myapptap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new MyAppHomePage());
        }

        private async void utilitytap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EmpUtilityHomePage());
        }

        private async void operationtap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new HomePage());
        }

        private async void transectiontap(object sender, EventArgs e)
        {
           await Navigation.PushAsync(new Transection());
        }

        private async void checkingtap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CheckApprove());
        }
        private async void stitchtap(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StitchMaster());
        }

        #region mail

        /* private async void mail(object sender, EventArgs e)
         {
             try
             {

                 MailMessage mail = new MailMessage();
                 SmtpClient SmtpServer = new SmtpClient("smtp.office365.com");
                 mail.From = new MailAddress("aman@apopinternational.com");
                 mail.To.Add("nitesh@apopinternational.com");
                 mail.Subject = "Message Subject";
                 mail.Body = "Message Body";
                 SmtpServer.Port = 587;
                 SmtpServer.Credentials = new NetworkCredential("aman@apopinternational.com", "Aplos@123");
                 SmtpServer.EnableSsl = true;
                 SmtpServer.UseDefaultCredentials = false;
                 SmtpServer.Send(mail);
                 await DisplayAlert("Success", "Mail Successfully send", "OK");

             }
             catch (Exception ex)
             {
                 await DisplayAlert("Faild", ex.Message, "OK");
             }

         }*/
        #endregion mail

        /* async void callTaskAlert()
         {
             string url = BaseLink + "/api/MyTask/GetUnreadTasks?EmpId=" + EmpId;
             var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Model>>();
             if (data.Count > 0)
             {
                 await DisplayAlert("Alert", "You Have a New Task Assigned", "OK");
             }

         }*/

        protected override bool OnBackButtonPressed()
        {
            System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
            return false;
        }

    }

}


