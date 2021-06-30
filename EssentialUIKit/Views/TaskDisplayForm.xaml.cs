using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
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
    public partial class TaskDisplayForm : ContentPage
    {
        public SQLiteConnection conn;
        List<TaskAuditData> DataToSavex = new List<TaskAuditData>();
        string EmpId, Md, CreatedBy, AssignedId, AssignedName, AuditId, Comm, RevComm;
        string Cat, Date, Point, AuditIdCr, CheckId,ReadCheck, AuditCh, CheckName, ApprName;
        decimal Rating; string AuditCck, CrossCheckId, CrheckName, AuditApId, ApproveId;
        string CreatedRead, AssRead, ChRead, CrossRead, ApprRead, BaseLink;
        string CreatedCRead, AssCRead, ChCRead, CrossCRead, ApprCRead;

        public TaskDisplayForm()
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var value = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = value.SingleOrDefault();
            var valuex = (from y in conn.Table<MasterIdFetchTable>() select y.MasterId).ToList();
            Md = valuex.SingleOrDefault();
            var valuea = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuea.SingleOrDefault();
            var valuey = (from y in conn.Table<ReadStatusModel>() select y.Status).ToList();
            ReadCheck= valuey.SingleOrDefault();

            Function();

        }
        public async void Function()
        {
            try {
                var Urlx = BaseLink + "/api/MyTask/GetCreatedBy?MasterId=" + Md;
                var datax = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (datax.Count() > 0)
                {
                    foreach (TaskMasterData emp in datax)
                    {
                        AuditIdCr = emp.AuditId;
                        CreatedRead = emp.isRead;
                        CreatedCRead = emp.isReadComment;
                    }
                }

                var Urly = BaseLink + "/api/MyTask/GetCheckData?MasterId=" + Md;
                var datay = await Urly.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (datay.Count() > 0)
                {
                    foreach (TaskMasterData emp in datay)
                    {
                        AuditCh = emp.AuditId;
                        CheckId = emp.AssignedId;
                        CheckName = emp.AssignedName;
                        ChRead = emp.isRead;
                        ChCRead = emp.isReadComment;
                    }

                    if (CheckName != null)
                    {
                        chklabel.IsVisible = true;
                        chkbd.IsVisible = true;
                        CheckEntry.Text = CheckName;
                    }
                }

                var Url = BaseLink + "/api/MyTask/GetTaskData?MasterId=" + Md;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (data.Count() > 0)
                {
                    string y = "", z = "", a = "", d = "", e = "", h = "", i = "", j = "", b = "", c = "";
                    foreach (TaskMasterData emp in data)
                    {
                        y = emp.TaskDescription;
                        z = emp.TaskDetailDescription;
                        a = emp.CurrentStatus;
                        if (emp.StoryPoint != null)
                        {
                            b = emp.StoryPoint.ToString();
                        }
                        if (emp.TaskPriority != null)
                        {
                            c = emp.TaskPriority;
                        }
                        d = emp.TaskCategory;
                        e = emp.TaskSubCategory;
                        h = emp.DueDate;
                        i = emp.CommitmentDate;
                        j = emp.RevisedCommitmentDate;
                        AssRead = emp.isRead;
                        AssCRead = emp.isReadComment;
                        AuditId = emp.AuditId;

                        AssignedId = emp.AssignedId;
                        CreatedBy = emp.CreatedBy;
                        AssignedName = emp.AssignedName;

                    }


                    if (j != null)
                    {
                        string p = j.Split(' ')[0];
                        RevComm = p.Split('/')[2] + "-" + p.Split('/')[0] + "-" + p.Split('/')[1];

                    }
                    if (y != "")
                    {
                        TaskEntry.Text = y;
                    }
                    if (i != null)
                    {
                        string m = i.Split(' ')[0];
                        Comm = m.Split('/')[2] + "-" + m.Split('/')[0] + "-" + m.Split('/')[1];
                    }
                    if (AssignedId != null)
                    {
                        AssignedEntry.Text = AssignedName;
                    }
                    if (z != null)
                    {
                        detailborder.IsVisible = true;
                        detaillbl.IsVisible = true;
                        DetailEntry.Text = z;
                    }
                    if (a != null)
                    {
                        StatusPicker.Text = a;
                    }
                    if (b != "")
                    {
                        Point = b.ToString().Split('.')[0];
                        PointsEntry.Text = Point;
                        pntlbl.IsVisible = true;
                        pntborder.IsVisible = true;
                    }

                    if (d != null)
                    {
                        Cat = d;
                        CatEntry.Text = Cat;
                        catlbl.IsVisible = true;
                        catborder.IsVisible = true;
                    }
                    if (e != null)
                    {
                        TaskTypeEntry.Text = e;
                        subcatbd.IsVisible = true;
                        subcatlbl.IsVisible = true;
                    }
                    if (c != "")
                    {
                        rating.Value = Convert.ToDouble(c);
                        Rating = Convert.ToDecimal(c);
                    }
                    if (h != "")
                    {
                        string m = h.Split(' ')[0];
                        Date = m.Split('/')[2] + "-" + m.Split('/')[0] + "-" + m.Split('/')[1];
                        DuedateEntry.Text = Date;
                    }

                    if (Comm != null)
                    {
                        comlbl.IsVisible = true;
                        bordcomm.IsVisible = true;
                        CommdateEntry.Text = Comm;
                    }

                    if (RevComm != null)
                    {
                        revlbl.IsVisible = true;
                        commtbord.IsVisible = true;
                        CommEntry.Text = RevComm;
                    }

                }

                var Urlz = BaseLink + "/api/MyTask/GetCrossCkData?MasterId=" + Md;
                var dataz = await Urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (dataz.Count() > 0)
                {
                    foreach (TaskMasterData emp in dataz)
                    {
                        AuditCck = emp.AuditId;
                        CrossCheckId = emp.AssignedId;
                        CrheckName = emp.AssignedName;
                        CrossRead = emp.isRead;
                        CrossCRead = emp.isReadComment;
                    }

                    if (CrheckName != null)
                    {
                        crosslabel.IsVisible = true;
                        crossbd.IsVisible = true;
                        CrossEntry.Text = CrheckName;
                    }
                }

                var Urlb = BaseLink + "/api/MyTask/GetApproveData?MasterId=" + Md;
                var datab = await Urlb.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (datab.Count() > 0)
                {
                    foreach (TaskMasterData emp in datab)
                    {
                        AuditApId = emp.AuditId;
                        ApproveId = emp.AssignedId;
                        ApprName = emp.AssignedName;
                        ApprRead = emp.isRead;
                        ApprCRead = emp.isReadComment;

                    }
                    if (ApprName != null)
                    {
                        aprbd.IsVisible = true;
                        Apprlabel.IsVisible = true;
                        ApproveEntry.Text = ApprName;
                    }
                }
                rating.ValueChanged += Rating_ValueChanged;
                Updatefunc();
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }

        }
        void Updatefunc()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }

            if (ReadCheck.Equals("Comment"))
            {
                var takb = new TaskAuditData();
                takb.Id = AuditIdCr;
                takb.AuthorizationType = "CreatedBy";
                takb.TaskManagerMasterId = Md;
                takb.isRead = CreatedRead;
                takb.ResponsiblePersonId = CreatedBy;
                takb.isDone = "false";
                takb.isReadComment = "true";
                takb.AddedBy = EmpId;
                takb.UpdatedBy = EmpId;
                takb.UpdatedFromIP = Ip.ToString();
                takb.AddedFromIP = Ip.ToString();
                takb.DueDate = Date;
                takb.TakenForNotification = "true";
                DataToSavex.Add(takb);
            }
            else if(ReadCheck.Equals("Task"))
            {
                var takb = new TaskAuditData();
                takb.Id = AuditIdCr;
                takb.AuthorizationType = "CreatedBy";
                takb.TaskManagerMasterId = Md;
                takb.isRead = "true";
                takb.ResponsiblePersonId = CreatedBy;
                takb.isDone = "false";
                takb.isReadComment = CreatedCRead;
                takb.AddedBy = EmpId;
                takb.UpdatedBy = EmpId;
                takb.UpdatedFromIP = Ip.ToString();
                takb.AddedFromIP = Ip.ToString();
                takb.DueDate = Date;
                takb.TakenForNotification = "true";
                DataToSavex.Add(takb);
            }

            if (ApproveId != null)
            {
                if (ApproveId.Equals(EmpId))
                {
                    if (ReadCheck.Equals("Task"))
                    {
                        var taka = new TaskAuditData();
                        taka.Id = AuditApId;
                        taka.TaskManagerMasterId = Md;
                        taka.isRead = "true";
                        taka.isDone = "false";
                        taka.AddedBy = EmpId;
                        taka.UpdatedBy = EmpId;
                        taka.ResponsiblePersonId = ApproveId;
                        taka.AuthorizationType = "ApproveBy";
                        taka.UpdatedFromIP = Ip.ToString();
                        taka.AddedFromIP = Ip.ToString();
                        taka.isReadComment = ApprCRead;
                        taka.DueDate = Date;
                        taka.TakenForNotification = "true";
                        DataToSavex.Add(taka);
                    }
                    else
                    {
                        var taka = new TaskAuditData();
                        taka.Id = AuditApId;
                        taka.DueDate = Date;
                        taka.TaskManagerMasterId = Md;
                        taka.isRead = ApprRead;
                        taka.isDone = "false";
                        taka.AddedBy = EmpId;
                        taka.UpdatedBy = EmpId;
                        taka.ResponsiblePersonId = ApproveId;
                        taka.AuthorizationType = "ApproveBy";
                        taka.UpdatedFromIP = Ip.ToString();
                        taka.AddedFromIP = Ip.ToString();
                        taka.isReadComment = "true";
                        taka.TakenForNotification = "true";
                        DataToSavex.Add(taka);
                    }
                }
            }
            if (AssignedId != null)
            {
                if (AssignedId.Equals(EmpId))
                {
                    if (ReadCheck.Equals("Task"))
                    {
                        var takx = new TaskAuditData();
                        takx.Id = AuditId;
                        takx.ResponsiblePersonId = AssignedId;
                        takx.TaskManagerMasterId = Md;
                        takx.isRead = "true";
                        takx.isDone = "false";
                        takx.DueDate = Date;
                        takx.AddedBy = EmpId;
                        takx.AuthorizationType = "AssignTo";
                        takx.UpdatedBy = EmpId;
                        takx.UpdatedFromIP = Ip.ToString();
                        takx.AddedFromIP = Ip.ToString();
                        takx.isReadComment = AssCRead;
                        takx.TakenForNotification = "true";
                        DataToSavex.Add(takx);
                    }
                    else
                    {
                        var takx = new TaskAuditData();
                        takx.Id = AuditId;
                        takx.ResponsiblePersonId = AssignedId;
                        takx.TaskManagerMasterId = Md;
                        takx.isRead = AssRead;
                        takx.isDone = "false";
                        takx.DueDate = Date;
                        takx.AddedBy = EmpId;
                        takx.AuthorizationType = "AssignTo";
                        takx.UpdatedBy = EmpId;
                        takx.UpdatedFromIP = Ip.ToString();
                        takx.AddedFromIP = Ip.ToString();
                        takx.isReadComment = "true";
                        takx.TakenForNotification = "true";
                        DataToSavex.Add(takx);
                    }
                }
            }
            if (CheckId != null)
            {
                if (CheckId.Equals(EmpId))
                {
                    if (ReadCheck.Equals("Task"))
                    {
                        var taky = new TaskAuditData();
                        taky.Id = AuditCh;
                        taky.AuthorizationType = "CheckBy";
                        taky.TaskManagerMasterId = Md;
                        taky.isReadComment = ChCRead;
                        taky.isRead = "true";
                        taky.ResponsiblePersonId = CheckId;
                        taky.isDone = "false";
                        taky.AddedBy = EmpId;
                        taky.UpdatedBy = EmpId;
                        taky.UpdatedFromIP = Ip.ToString();
                        taky.AddedFromIP = Ip.ToString();
                        taky.DueDate = Date;
                        taky.TakenForNotification = "true";
                        DataToSavex.Add(taky);
                    }
                    else
                    {
                        var taky = new TaskAuditData();
                        taky.Id = AuditCh;
                        taky.AuthorizationType = "CheckBy";
                        taky.TaskManagerMasterId = Md;
                        taky.isRead = ChRead;
                        taky.ResponsiblePersonId = CheckId;
                        taky.isDone = "false";
                        taky.isReadComment = "true";
                        taky.AddedBy = EmpId;
                        taky.UpdatedBy = EmpId;
                        taky.UpdatedFromIP = Ip.ToString();
                        taky.AddedFromIP = Ip.ToString();
                        taky.DueDate = Date;
                        taky.TakenForNotification = "true";
                        DataToSavex.Add(taky);
                    }
                }
            }
            if (CrossCheckId != null)
            {
                if (CrossCheckId.Equals(EmpId))
                {
                    if (ReadCheck.Equals("Task"))
                    {
                        var takz = new TaskAuditData();
                        takz.Id = AuditCck;
                        takz.TaskManagerMasterId = Md;
                        takz.DueDate = Date;
                        takz.isRead = "true";
                        takz.isDone = "false";
                        takz.AuthorizationType = "CrossCheckBy";
                        takz.AddedBy = EmpId;
                        takz.UpdatedBy = EmpId;
                        takz.ResponsiblePersonId = CrossCheckId;
                        takz.UpdatedFromIP = Ip.ToString();
                        takz.AddedFromIP = Ip.ToString();
                        takz.isReadComment = CrossCRead;
                        takz.TakenForNotification = "true";
                        DataToSavex.Add(takz);
                    }
                    else
                    {
                        var takz = new TaskAuditData();
                        takz.Id = AuditCck;
                        takz.TaskManagerMasterId = Md;
                        takz.DueDate = Date;
                        takz.isRead = CrossRead;
                        takz.isDone = "false";
                        takz.AuthorizationType = "CrossCheckBy";
                        takz.AddedBy = EmpId;
                        takz.UpdatedBy = EmpId;
                        takz.ResponsiblePersonId = CrossCheckId;
                        takz.UpdatedFromIP = Ip.ToString();
                        takz.AddedFromIP = Ip.ToString();
                        takz.isReadComment = "true";
                        takz.TakenForNotification = "true";
                        DataToSavex.Add(takz);
                    }
                }
            }
            PostFunc();
        }
        async void PostFunc()
        {
            try
            {
                string urlx = BaseLink + "/api/UpdateAud/MId/" + Md;
                var clientx = new HttpClient();
                clientx.BaseAddress = new Uri(urlx); 
                clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                var resultx = await responsex.Content.ReadAsStringAsync();
                var Mdy = JsonConvert.DeserializeObject(resultx);
                DataToSavex.Clear();
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }

        }
        private void Rating_ValueChanged(object sender, Syncfusion.SfRating.XForms.ValueEventArgs e)
        {
            Rating = Convert.ToDecimal(e.Value);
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

    }
}