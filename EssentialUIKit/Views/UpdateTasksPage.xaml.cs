using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using EssentialUIKit.Models;
using Flurl.Http;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using SQLite;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json;
using System.Text;
using Xamarin.Essentials;
using System.Net;
using Syncfusion.SfAutoComplete.XForms;
using Syncfusion.XForms.Buttons;
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class UpdateTasksPage : ContentPage
    {
        public SQLiteConnection conn;
        string Date,Md,Status,Desc,Detail,Point,EmpId,AuditId,AId,AuditIdCr,CrossCheckId,CrCId;
        string CatId, SubCatId,CreatedBy,AssignedId,AssignedName,AuditCh,AuditCck,AuditApId,ApproveId;
        decimal Rating, counter = 1, count = 1, countx = 1,county=1;
        string Cat, CId,idx, CheckId, CheckName, CrheckName, TaskTypeGp,AprId, ApprName,BaseLink;
        List<TaskMasterData> DataToSave = new List<TaskMasterData>();
        List<TaskAuditData> DataToSavex = new List<TaskAuditData>();
        List<TaskModelData> DataToSavea = new List<TaskModelData>();
        List<TaskModelData> DataToSaveb = new List<TaskModelData>();
        public UpdateTasksPage()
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
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();
            var valuex = (from y in conn.Table<MasterIdFetchTable>() select y.MasterId).ToList();
            Md = valuex.SingleOrDefault();
            var xyz = (from m in conn.Table<toggleswitchModel>() select m.count).ToList();
            idx = xyz.SingleOrDefault();
            if (idx.Equals("0"))
            {
                checkBox.Text = "Open Task ?";
            }
            else
            {
                checkBox.Text = "Close Task ?";
            }

            TaskEntry.TextChanged += Task_Text;
            DetailEntry.TextChanged += Detail_Text;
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

                var Url = BaseLink + "/api/MyTask/GetTaskData?MasterId=" + Md;
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (data.Count() > 0)
                {
                    string y = "", z = "", a = "", d = "", e = "", h = "", f = "", g = "", b = "", c = "";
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

                        AId = emp.AssignedId;
                        CreatedBy = emp.CreatedBy;
                        AssignedName = emp.AssignedName;
                    }

                    if (y != null)
                    {
                        TaskEntry.Text = y;
                        Desc = y;
                    }
                    if (AId != null)
                    {
                        AssignedEntry.Text = AssignedName;
                        AssignedId = AId;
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
                        CategoryPicker.Text = Cat;
                        CId = g;
                    }
                    if (e != null)
                    {
                        TasktypePicker.Text = e;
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
                    }
                    DueDateEntry.Date = Convert.ToDateTime(Date);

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
                    CalldefaultCheck();

                }

                var Urlz = BaseLink + "/api/MyTask/GetCrossCkData?MasterId=" + Md;
                var dataz = await Urlz.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (dataz.Count() > 0)
                {
                    foreach (TaskMasterData emp in dataz)
                    {
                        AuditCck = emp.AuditId;
                        CrCId = emp.AssignedId;
                        CrheckName = emp.AssignedName;
                    }
                    CrossCheckId = CrCId;
                    CalldefaultCrossCheck();
                }

                var Urlb = BaseLink + "/api/MyTask/GetApproveData?MasterId=" + Md;
                var datab = await Urlb.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskMasterData>>();
                if (datab.Count() > 0)
                {
                    foreach (TaskMasterData emp in datab)
                    {
                        AuditApId = emp.AuditId;
                        AprId = emp.AssignedId;
                        ApprName = emp.AssignedName;
                    }

                    ApproveId = AprId;
                    CalldefaultApprove();
                }

                Calldefaultassign();
                StatusPicker.SelectionChanged += status_select;
                PointsEntry.TextChanged += Point_Text;
                rating.ValueChanged += Rating_ValueChanged;
                CallCategory();
                CallSubCategory();
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void switch1_Toggled(object sender, ToggledEventArgs e)
        {
            try
            {
                countx += 1;
                if (countx % 2 == 0)
                {
                    CrossCheckPicker.IsVisible = true;
                    bd6.IsVisible = true;
                    CrossCheckEntry.IsVisible = false;
                    bd5.IsVisible = false;
                    CallCrossCheckTo();
                }
                else
                {
                    CrossCheckEntry.IsVisible = true;
                    bd5.IsVisible = true;
                    CrossCheckPicker.IsVisible = false;
                    bd6.IsVisible = false;
                    CalldefaultCrossCheck();
                }
            }catch(Exception)
            {

            }
        }

        async void CallCategory()
        {
            try
            {
                CatId = CId;
                CategoryPicker.Text = Cat;
                string Url = BaseLink + "/api/MyTask/GetTaskCategory";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CategoryPicker.DataSource = data;
                CategoryPicker.DisplayMemberPath = "Text";
                CategoryPicker.SelectionChanged += Cat_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
     
        private void Cat_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CategoryPicker.SelectedItem;
            var Val = selected.Value;
            CatId = Val;
        }

        private void switch_Toggled_1(object sender, ToggledEventArgs e)
        {
            count += 1;
            if (count % 2 == 0)
            {
                CheckPicker.IsVisible = true;
                bd4.IsVisible = true;
                CheckEntry.IsVisible = false;
                bd3.IsVisible = false;
                CallCheckTo();
            }
            else
            {
                CheckEntry.IsVisible = true;
                bd3.IsVisible = true;
                CheckPicker.IsVisible = false;
                bd4.IsVisible = false;
                CalldefaultCheck();
            }

        }

        private void switch_Toggled_2(object sender, ToggledEventArgs e)
        {
            county += 1;
            if (county % 2 == 0)
            {
                ApprovePicker.IsVisible = true;
                bd8.IsVisible = true;
                ApproveEntry.IsVisible = false;
                bd7.IsVisible = false;
                CallApproveTo();
            }
            else
            {
                ApproveEntry.IsVisible = true;
                bd7.IsVisible = true;
                ApprovePicker.IsVisible = false;
                bd8.IsVisible = false;
                CalldefaultApprove();
            }

        }
        async void CallSubCategory()
        {
            try
            {
                string Url = BaseLink + "/api/MyTask/GetTaskSubCategory";
                var data = await Url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                TasktypePicker.DataSource = data;
                TasktypePicker.DisplayMemberPath = "Text";
                TasktypePicker.SelectionChanged += SubCat_select;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void SubCat_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)TasktypePicker.SelectedItem;
            var Val = selected.Value;
            SubCatId = Val;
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
     
        void Point_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Point = newText;
        }

        void Task_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Desc = newText;
        }
    
        void Detail_Text(object sender, TextChangedEventArgs e)
        {
            string oldText = e.OldTextValue;
            string newText = e.NewTextValue;
            Detail = newText;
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
            takx.ResponsiblePersonId = AssignedId;
            takx.isRead = "false";
            takx.isDone = "false";
            takx.isReadComment = "false";
            takx.TakenForNotification = "true";
            DataToSavex.Add(takx);

            if (CheckId != null)
            {
                if (AuditCh != null)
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
                    taky.ResponsiblePersonId = CheckId;
                    taky.isRead = "false";
                    taky.isDone = "false";
                    taky.isReadComment = "false";
                    taky.TakenForNotification = "true";
                    DataToSavex.Add(taky);
                }

                else
                {
                    var taky = new TaskAuditData();
                    taky.TaskManagerMasterId = Md;
                    taky.AddedFromIP = Ip.ToString();
                    taky.UpdatedBy = CreatedBy;
                    taky.UpdatedFromIP = Ip.ToString();
                    taky.AddedBy = CreatedBy;
                    taky.AuthorizationType = "CheckBy";
                    taky.DueDate = Date;
                    taky.ResponsiblePersonId = CheckId;
                    taky.isRead = "false";
                    taky.isDone = "false";
                    taky.isReadComment = "false";
                    taky.TakenForNotification = "true";
                    DataToSavex.Add(taky);

                }
            }
            if (CrossCheckId != null)
            {
                if (AuditCck != null)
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
                    takz.ResponsiblePersonId = CrossCheckId;
                    takz.isRead = "false";
                    takz.isDone = "false";
                    takz.isReadComment = "false";
                    takz.TakenForNotification = "true";
                    DataToSavex.Add(takz);
                }

                else
                {
                    var takz = new TaskAuditData();
                    takz.TaskManagerMasterId = Md;
                    takz.AddedFromIP = Ip.ToString();
                    takz.UpdatedBy = CreatedBy;
                    takz.UpdatedFromIP = Ip.ToString();
                    takz.AddedBy = CreatedBy;
                    takz.AuthorizationType = "CrossCheckBy";
                    takz.DueDate = Date;
                    takz.ResponsiblePersonId = CrossCheckId;
                    takz.isRead = "false";
                    takz.isDone = "false";
                    takz.isReadComment = "false";
                    takz.TakenForNotification = "true";
                    DataToSavex.Add(takz);

                }
            }
            if (ApproveId != null)
            {
                if (AuditApId != null)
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
                    taka.ResponsiblePersonId = ApproveId;
                    taka.isRead = "false";
                    taka.isDone = "false";
                    taka.isReadComment = "false";
                    taka.TakenForNotification = "true";
                    DataToSavex.Add(taka);
                }

                else
                {
                    var taka = new TaskAuditData();
                    taka.TaskManagerMasterId = Md;
                    taka.AddedFromIP = Ip.ToString();
                    taka.UpdatedBy = CreatedBy;
                    taka.UpdatedFromIP = Ip.ToString();
                    taka.AddedBy = CreatedBy;
                    taka.AuthorizationType = "ApproveBy";
                    taka.DueDate = Date;
                    taka.ResponsiblePersonId = ApproveId;
                    taka.isRead = "false";
                    taka.isDone = "false";
                    taka.isReadComment = "false";
                    taka.TakenForNotification = "true";
                    DataToSavex.Add(taka);

                }
            }
        }

        void CalldefaultCrossCheck()
        {
            CrossCheckId = CrCId;
            CrossCheckEntry.Text = CrheckName;
        }

        void CalldefaultApprove()
        {
            ApproveId = AprId;
            ApproveEntry.Text = ApprName;
        }
        async void CallApproveTo()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                ApprovePicker.DataSource = data;
                ApprovePicker.DisplayMemberPath = "EmployeeName";
                ApprovePicker.Margin = new Thickness(8, 3, 0, -3);
                ApprovePicker.SelectionChanged += App_select;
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

        private void App_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)ApprovePicker.SelectedItem;
            var Id = selected.Id;
            ApproveId = Id;
        }

        async void CallCrossCheckTo()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                CrossCheckPicker.DataSource = data;
                CrossCheckPicker.DisplayMemberPath = "EmployeeName";
                CrossCheckPicker.Margin = new Thickness(8, 3, 0, -3);
                CrossCheckPicker.SelectionChanged += CrossCheck_select;
                CrossCheckPicker.HeightRequest = 40;
                CrossCheckPicker.TextSize = 16;
                CrossCheckPicker.ShowBorder = true;
                CrossCheckPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void CrossCheck_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CrossCheckPicker.SelectedItem;
            var Id = selected.Id;
            CrossCheckId = Id;
        }

        void CalldefaultCheck()
        {            
            CheckEntry.Text = CheckName;
        }

        async void CallCheckTo()
        {
            try {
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
            var Id = selected.Id;
            CheckId = Id;
        }

        void Calldefaultassign()
        {
            AssignedId = AId;
            AssignedEntry.Text = AssignedName;
        }
   
        async void CallAssignedTo()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetEmp?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                AssignedPicker.DataSource = data;
                AssignedPicker.DisplayMemberPath = "EmployeeName";
                AssignedPicker.Margin = new Thickness(8, 3, 0, -3);
                AssignedPicker.SelectionChanged += Assigned_select;
                AssignedPicker.HeightRequest = 40;
                AssignedPicker.TextSize = 16;
                AssignedPicker.ShowBorder = true;
                AssignedPicker.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }

        private void Assigned_select(object sender, Syncfusion.SfAutoComplete.XForms.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)AssignedPicker.SelectedItem;
            var Id = selected.Id;
            AssignedId = Id;
        }

        private void switch_Toggled(object sender, ToggledEventArgs e)
        {
            counter += 1;
            if (counter % 2 == 0)
            {
                AssignedPicker.IsVisible = true;
                bd2.IsVisible = true;
                AssignedEntry.IsVisible = false;
                bd1.IsVisible = false;
                CallAssignedTo();
            }
            else
            {
                AssignedEntry.IsVisible = true;
                bd1.IsVisible = true;
                AssignedPicker.IsVisible = false;
                bd2.IsVisible = false;
                Calldefaultassign();
            }
        }

        private void DateSelected(object sender, Xamarin.Forms.DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");
        }
    
        private void LoadStatusData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }
            if (TaskTypeGp == "ToDo")
            {
                if (idx.Equals("0"))
                {

                    var takx = new TaskModelData();
                    takx.Ip = Ip.ToString();
                    takx.EmpId = EmpId;
                    takx.authorizationtype = "CreatedBy";
                    takx.closed = false;
                    DataToSavea.Add(takx);
                }
                else
                {
                    var takx = new TaskModelData();
                    takx.Ip = Ip.ToString();
                    takx.EmpId = EmpId;
                    takx.authorizationtype = "CreatedBy";
                    takx.closed = true;
                    DataToSavea.Add(takx);
                }

            }
            else
            {
                if (idx.Equals("0"))
                {
                    var takx = new TaskModelData();
                    takx.Ip = Ip.ToString();
                    takx.EmpId = EmpId;
                    takx.authorizationtype = "CreatedBy";
                    takx.closed = false;
                    DataToSaveb.Add(takx);
                }
                else
                {
                    var takx = new TaskModelData();
                    takx.Ip = Ip.ToString();
                    takx.EmpId = EmpId;
                    takx.authorizationtype = "CreatedBy";
                    takx.closed = true;
                    DataToSaveb.Add(takx);
                }
            }
        }

        private async void CheckBox_StateChanged(object sender, StateChangedEventArgs e)
        {
            if (e.IsChecked.HasValue && e.IsChecked.Value)
            {
                try {
                    string action;
                    LoadStatusData();
                    if (idx.Equals("0"))
                    {
                        action = await DisplayActionSheet("Are you sure you want to Open this Task !", "No", "Yes");
                    }
                    else
                    {
                        action = await DisplayActionSheet("Are you sure you want to Close this Task !", "No", "Yes");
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
                            if (Mdx.ToString()=="true")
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

        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (Desc != null && Status != null && AssignedId != null)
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
                            string urlx = BaseLink + "/api/Aud/MId/" + Md;

                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Mdy = JsonConvert.DeserializeObject(resultx);
                            if (Mdy.Equals("true"))
                            {
                                conn.CreateTable<DueDateTable>();
                                DueDateTable d = new DueDateTable();
                                var IDx = (from y in conn.Table<DueDateTable>() select y.Id).ToList();
                                var yx = IDx.Count();

                                if (yx == 1)
                                {
                                    var val = IDx.FirstOrDefault();
                                    d.Date = Date;
                                    d.Id = val;
                                    conn.Update(d);
                                }
                                else
                                {
                                    d.Date = Date;
                                    conn.Insert(d);
                                }
                                Device.BeginInvokeOnMainThread(() =>
                                {
                                    DisplayAlert("Alert", "Updated Sucessfully !!", "OK");
                                });
                                await Navigation.PushAsync(new UpdateTasksBottomNav());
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