using EssentialUIKit.Models;
using Flurl.Http;
using Newtonsoft.Json;
using Plugin.Connectivity;
using SQLite;
using Syncfusion.XForms.Buttons;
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
    public partial class TaskModificationPage : ContentPage
    {
        public SQLiteConnection conn;
        List<TaskMasterData> DataToSave = new List<TaskMasterData>();
        List<TaskAuditData> DataToSavex = new List<TaskAuditData>();
        List<TaskModelData> DataToSavea = new List<TaskModelData>();
        List<TaskModelData> DataToSaveb = new List<TaskModelData>();
        string EmpId, Md, CatId, SubCatId, CreatedBy, AssignedId, AssignedName, AuditId, Comm, RevComm;
        string Desc, Detail,Cat, Pagex, Date, Point, Status, AuditIdCr, CheckId, AuditCh, CheckName, ApprName;
        decimal Rating;string counter = "0",AuditCck, TaskTypeGp,BaseLink, CrossCheckId, CrheckName, AuditApId, ApproveId, CommDate;
        public TaskModificationPage()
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
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();
            var valuea = (from y in conn.Table<ChoosePage>() select y.Page).ToList();
            Pagex = valuea.SingleOrDefault();
            if (Pagex.Contains("Close"))
            {
                checkBox.Text = "Open Task ?";
            }
            else
            {
                checkBox.Text = "Close Task ?";
            }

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

        public async void Function()
        {
            try
            {
                var Urlx = BaseLink + "/api/MyTask/GetCreatedBy?MasterId=" + Md;
                var datax = await Urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (datax.Count() > 0)
                {
                    var x = datax.ToArray();
                    AuditIdCr = x[0].AuditId;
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
                    }

                    chklabel.IsVisible = true;
                    chkbd.IsVisible = true;
                    CheckEntry.Text = CheckName;
                }

                var Url = BaseLink + "/api/MyTask/GetTaskData?MasterId=" + Md;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (data.Count() > 0)
                {
                    string y = "", z = "", a = "", d = "", e = "", h = "", f = "", g = "", b = "", c = "";
                    string i = "", j = "";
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
                            c = emp.TaskPriority.ToString();
                        }
                        d = emp.TaskCategory;
                        e = emp.TaskSubCategory;
                        h = emp.DueDate;
                        f = emp.TaskSubCategoryId;
                        g = emp.TaskCategoryId;

                        TaskTypeGp = emp.TaskTypeGroup;
                        AuditId = emp.AuditId;

                        AssignedId = emp.AssignedId;
                        CreatedBy = emp.CreatedBy;
                        AssignedName = emp.AssignedName;
                        i = emp.CommitmentDate;
                        j = emp.RevisedCommitmentDate;
                    }

                    if (j != null)
                    {
                        string p = j.Split(' ')[0];
                        RevComm = p.Split('/')[2] + "-" + p.Split('/')[0] + "-" + p.Split('/')[1];

                    }
                    if (y != null)
                    {
                        TaskEntry.Text = y;
                        Desc = y;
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
                        DetailEntry.Text = z;
                        Detail = z;
                    }
                    if (a != null)
                    {
                        StatusPicker.Text = a;
                        Status = a;
                    }
                    if (b != "")
                    {
                        Point = b.ToString().Split('.')[0];
                        PointsEntry.Text = Point;
                    }
                    if (d != null)
                    {
                        Cat = d;
                        CatEntry.Text = Cat;
                        CatId = g;
                    }
                    if (e != null)
                    {
                        TaskTypeEntry.Text = e;
                        SubCatId = f;
                    }
                    if (c != "")
                    {
                        rating.Value = Convert.ToDouble(c);
                        Rating = Convert.ToDecimal(c);
                    }
                    if (h != null)
                    {
                        string m = h.Split(' ')[0];
                        Date = m.Split('/')[2] + "-" + m.Split('/')[0] + "-" + m.Split('/')[1];
                        DuedateEntry.Text = Date;
                    }

                    if (Comm != null)
                    {
                        DateEntry.Date = Convert.ToDateTime(Comm);
                        CommDate = Comm;
                    }
                    else
                    {
                        DateEntry.Date = Convert.ToDateTime(Date);
                        CommDate = Date;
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
                    }

                    crosslabel.IsVisible = true;
                    crossbd.IsVisible = true;
                    CrossEntry.Text = CrheckName;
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
                    }
                    aprbd.IsVisible = true;
                    Apprlabel.IsVisible = true;
                    ApproveEntry.Text = ApprName;
                }

                StatusPicker.SelectionChanged += status_select;
                rating.ValueChanged += Rating_ValueChanged;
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

        private void status_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = StatusPicker.SelectedItem;
            Status = selected.ToString();
        }

        private void DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            CommDate = e.OldDate.ToString("yyyy-MM-dd");
            CommDate = e.NewDate.ToString("yyyy-MM-dd");
        }

        private void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }
            var tk = new TaskMasterData();
            tk.Id = Md;
            tk.AddedBy = CreatedBy;
            tk.UpdatedBy = CreatedBy;
            tk.UpdatedFromIP = Ip.ToString();
            tk.TaskType = "ToDo";
            tk.TaskDescription = Desc;
            tk.TaskDetailDescription = Detail;
            tk.TaskCategoryId = CatId;
            tk.TaskSubCategoryId = SubCatId;
            tk.CurrentStatus = Status;
            tk.TaskPriority = Rating.ToString();
            tk.StoryPoint = Point;
            tk.AddedFromIP = Ip.ToString();
            tk.TaskTypeGroup = "ToDo";
            tk.IsExpiredSchedule = "false";
            tk.TakenForNotification = "false";
            if (AssignedId.Equals(CreatedBy))
            {
                tk.isOwnTask = "true";
            }
            else
            {
                tk.isOwnTask = "false";
            }

            DataToSave.Add(tk);

            var tak = new TaskAuditData();
            tak.Id = AuditIdCr;
            tak.TaskManagerMasterId = Md;
            tak.AddedFromIP = Ip.ToString();
            tak.AddedBy = CreatedBy;
            tak.UpdatedFromIP = Ip.ToString();
            tak.UpdatedBy = CreatedBy;
            tak.AuthorizationType = "CreatedBy";
            tak.DueDate = Date;
            if (Comm != null)
            {
                tak.RevisedCommitmentDate = CommDate;
            }
            else
            {
                tak.CommitmentDate = CommDate;
            }
            tak.ResponsiblePersonId = EmpId;
            tak.isRead = "true";
            tak.isDone = "false";
            tak.isReadComment = "false";
            tak.TakenForNotification = "true";
            DataToSavex.Add(tak);

            var takx = new TaskAuditData();
            takx.Id = AuditId;
            takx.TaskManagerMasterId = Md;
            takx.AddedFromIP = Ip.ToString();
            takx.UpdatedBy = CreatedBy;
            takx.UpdatedFromIP = Ip.ToString();
            takx.AddedBy = CreatedBy;
            takx.AuthorizationType = "AssignTo";
            takx.DueDate = Date;
            if (Comm != null)
            {
                takx.RevisedCommitmentDate = CommDate;
            }
            else
            {
                takx.CommitmentDate = CommDate;
            }
            takx.ResponsiblePersonId = AssignedId;
            takx.isRead = "false";
            takx.isDone = "false";
            takx.isReadComment = "false";
            takx.TakenForNotification = "true";
            DataToSavex.Add(takx);

            if (CheckId != null)
            {
                var taky = new TaskAuditData();
                taky.Id = AuditCh;
                taky.TaskManagerMasterId = Md;
                taky.AddedFromIP = Ip.ToString();
                taky.UpdatedBy = CreatedBy;
                taky.UpdatedFromIP = Ip.ToString();
                taky.AddedBy = CreatedBy;
                taky.AuthorizationType = "CheckBy";
                taky.DueDate = Date;
                if (Comm != null)
                {
                    taky.RevisedCommitmentDate = CommDate;
                }
                else
                {
                    taky.CommitmentDate = CommDate;
                }
                taky.ResponsiblePersonId = CheckId;
                taky.isRead = "false";
                taky.isDone = "false";
                taky.isReadComment = "false";
                taky.TakenForNotification = "true";
                DataToSavex.Add(taky);
            }
            if (CrossCheckId != null)
            {
                var takz = new TaskAuditData();
                takz.Id = AuditCck;
                takz.TaskManagerMasterId = Md;
                takz.AddedFromIP = Ip.ToString();
                takz.UpdatedBy = CreatedBy;
                takz.UpdatedFromIP = Ip.ToString();
                takz.AddedBy = CreatedBy;
                takz.AuthorizationType = "CrossCheckBy";
                takz.DueDate = Date;
                if (Comm != null)
                {
                    takz.RevisedCommitmentDate = CommDate;
                }
                else
                {
                    takz.CommitmentDate = CommDate;
                }
                takz.ResponsiblePersonId = CrossCheckId;
                takz.isRead = "false";
                takz.isDone = "false";
                takz.isReadComment = "false";
                takz.TakenForNotification = "true";
                DataToSavex.Add(takz);
            }

            if (ApproveId != null)
            {
                var taka = new TaskAuditData();
                taka.Id = AuditApId;
                taka.TaskManagerMasterId = Md;
                taka.AddedFromIP = Ip.ToString();
                taka.UpdatedBy = CreatedBy;
                taka.UpdatedFromIP = Ip.ToString();
                taka.AddedBy = CreatedBy;
                taka.AuthorizationType = "ApproveBy";
                taka.DueDate = Date;
                if (Comm != null)
                {
                    taka.RevisedCommitmentDate = CommDate;
                }
                else
                {
                    taka.CommitmentDate = CommDate;
                }
                taka.ResponsiblePersonId = ApproveId;
                taka.isRead = "false";
                taka.isDone = "false";
                taka.isReadComment = "false";
                taka.TakenForNotification = "true";
                DataToSavex.Add(taka);
            }
        }

        private void LoadStatusData()
        {
            try
            {
                var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

                if (Ip != null)
                {
                    Ip.ToString();
                }

                if (TaskTypeGp == "ToDo")
                {
                    if (Pagex.Equals("Check Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CheckBy";
                        takx.closed = false;
                        DataToSavea.Add(takx);
                    }

                    else if (Pagex.Equals("Check Active"))
                    {
                        counter = "1";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CheckBy";
                        takx.closed = true;
                        DataToSavea.Add(takx);
                    }
                    else if (Pagex.Equals("CrossCheck Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CrossCheckBy";
                        takx.closed = false;
                        DataToSavea.Add(takx);
                    }

                    else if (Pagex.Equals("CrossCheck Active"))
                    {
                        counter = "2";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CrossCheckBy";
                        takx.closed = true;
                        DataToSavea.Add(takx);
                    }
                    else if (Pagex.Equals("Approve Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "ApproveBy";
                        takx.closed = false;
                        DataToSavea.Add(takx);
                    }

                    else
                    {
                        counter = "3";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "ApproveBy";
                        takx.closed = true;
                        DataToSavea.Add(takx);
                    }
                }
                else
                {
                    if (Pagex.Equals("Check Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CheckBy";
                        takx.closed = false;
                        DataToSaveb.Add(takx);
                    }

                    else if (Pagex.Equals("Check Active"))
                    {
                        counter = "1";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CheckBy";
                        takx.closed = true;
                        DataToSaveb.Add(takx);
                    }
                    else if (Pagex.Equals("CrossCheck Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CrossCheckBy";
                        takx.closed = false;
                        DataToSaveb.Add(takx);
                    }

                    else if (Pagex.Equals("CrossCheck Active"))
                    {
                        counter = "2";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "CrossCheckBy";
                        takx.closed = true;
                        DataToSaveb.Add(takx);
                    }
                    else if (Pagex.Equals("Approve Close"))
                    {
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "ApproveBy";
                        takx.closed = false;
                        DataToSaveb.Add(takx);
                    }

                    else
                    {
                        counter = "3";
                        var takx = new TaskModelData();
                        takx.Ip = Ip.ToString();
                        takx.EmpId = EmpId;
                        takx.authorizationtype = "ApproveBy";
                        takx.closed = true;
                        DataToSaveb.Add(takx);
                    }
                }
            }
            catch (Exception) { }
        }

        private async void CheckBox_StateChanged(object sender, StateChangedEventArgs e)
        {
            if (e.IsChecked.HasValue && e.IsChecked.Value)
            {
                try
                {
                    string action;
                    LoadStatusData();
                    if (counter.Equals("1") || counter == "2" || counter == "3")
                    {
                        action = await DisplayActionSheet("Are you sure you want to Close this Task !", "No", "Yes");
                    }
                    else
                    {
                        action = await DisplayActionSheet("Are you sure you want to Open this Task !", "No", "Yes");
                    }
                    if (action == "Yes")
                    {
                        string url = "";
                        if (TaskTypeGp == "ToDo")
                        {
                            url = BaseLink + "/api/ToDoStatus/MId/" + Md;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url); 
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSavea), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var Mdx = JsonConvert.DeserializeObject(result);
                            if (Mdx.ToString() =="true")
                            {
                                await Navigation.PushAsync(new MyTaskHomePage());
                            }
                        }
                        else
                        {
                            url = BaseLink + "/api/Status/MId/" + Md;
                            var client = new HttpClient();
                            client.BaseAddress = new Uri(url);
                            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSaveb), Encoding.UTF8, "application/json");
                            HttpResponseMessage response = await client.PostAsync(url, content);
                            var result = await response.Content.ReadAsStringAsync();
                            var Mdx = JsonConvert.DeserializeObject(result);
                            if (Mdx.ToString() == "true")
                            {
                                await Navigation.PushAsync(new MyTaskHomePage());
                            }
                        }
                    }
                    else
                    {
                        return;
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

        private async void SfButton_Clicked(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (Status != null && CommDate != null)
                    {
                        submitbtn.IsVisible = false;
                        LoadData();
                        string url = BaseLink + "/api/MyTask/TasksCreate";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        var result = await response.Content.ReadAsStringAsync();
                        var Mdx = JsonConvert.DeserializeObject(result);
                        if (Mdx.ToString().Contains("TD"))
                        {
                            string urlx = BaseLink + "/api/UpdateAud/MId/" + Md;

                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Mdy = JsonConvert.DeserializeObject(resultx);
                            if (Mdy.Equals("true"))
                            {
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Updated Sucessfully !!", "OK");
                                });
                                await Navigation.PushAsync(new UpdateTasksNav());

                            }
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
                            DisplayAlert("Alert", "You have to choose required fields", "OK");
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