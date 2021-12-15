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
using System.Net.Http.Headers;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class TaskCreationPage : ContentPage
    {
        public SQLiteConnection conn;
        string Date,CatId,SubCatId,EmpId,Point,Name;
        string Desc, Detail,Status,AssignedId, BaseLink;
        decimal Rating,counter=1;
        List<TaskMasterData> DataToSave = new List<TaskMasterData>();
        List<TaskAuditData> DataToSavex = new List<TaskAuditData>();

        public TaskCreationPage()
        {
            InitializeComponent(); 
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault(); 
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();

            Date = DateTime.Now.ToString("yyyy-MM-dd");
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
        
        public void Function()
        {
            StatusPicker.SelectionChanged += status_select;
            PointsEntry.TextChanged += Point_Text;
            rating.ValueChanged += Rating_ValueChanged;
            CallCategory(); 
            CallSubCategory();
            Calldefaultassign();
        }

        private void Rating_ValueChanged(object sender, Syncfusion.SfRating.XForms.ValueEventArgs e)
        {
            Rating= Convert.ToDecimal(e.Value);
        }

        private void DateSelected(object sender, DateChangedEventArgs e)
        {
            Date = e.OldDate.ToString("yyyy-MM-dd");
            Date = e.NewDate.ToString("yyyy-MM-dd");           
        }

        async void CallCategory()
        {
            try
            {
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

        private void switch_Toggled(object sender, ToggledEventArgs e)
        {
            counter += 1;
            if(counter%2==0)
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

        private void Cat_select(object sender, Syncfusion.XForms.ComboBox.SelectionChangedEventArgs e)
        {
            var selected = (MyClass)CategoryPicker.SelectedItem;
            var Val = selected.Value;
            CatId = Val;          
        }

        async void CallSubCategory()
        {
            try {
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

        async void Calldefaultassign()
        {
            try
            {
                empcode.IsVisible = false;
                empborder.IsVisible = false;
                desborder.IsVisible = false;
                desg.IsVisible = false;
                dep.IsVisible = false;
                depborder.IsVisible = false;


                string url = BaseLink + "/api/MyTask/GetEmpName?EmpId=" + EmpId;
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                var x = data.ToArray();
                AssignedId = x[0].EmployeeId;
                var y = x[0].EmpName;
                AssignedEntry.Text = y;
            }
            catch (Exception ex)
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    DisplayAlert("Alert", ex.Message, "OK");
                });
            }
        }
     
        async void CallAssignedTo()
        {
            try {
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
            Name = selected.EmployeeName;
            DispFunc(Name);
        }

        async void DispFunc(string Name)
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

        private void LoadData()
        {
            var Ip = Dns.GetHostAddresses(Dns.GetHostName()).FirstOrDefault();

            if (Ip != null)
            {
                Ip.ToString();
            }
            var tk = new TaskMasterData();
            tk.AddedBy = EmpId;
            tk.TaskType = "ToDo";
            tk.TaskDescription = Desc;
            tk.TaskDetailDescription = Detail;
            tk.TaskCategoryId = CatId;
            tk.TaskSubCategoryId = SubCatId;
            tk.CurrentStatus = Status;
            tk.TaskPriority = Rating.ToString();
            tk.StoryPoint =Point;
            tk.AddedFromIP = Ip.ToString();
            tk.TaskTypeGroup = "ToDo";
            tk.IsExpiredSchedule = "false";
            tk.TakenForNotification = "false";
            if (AssignedId.Equals(EmpId))
            {
                tk.isOwnTask = "true";
            }
            else
            {
                tk.isOwnTask = "false";
            }       

            DataToSave.Add(tk);

            var tak = new TaskAuditData();
            tak.AddedFromIP = Ip.ToString(); 
            tak.AddedBy = EmpId;
            tak.AuthorizationType = "CreatedBy";
            tak.DueDate = Date;
            tak.ResponsiblePersonId = EmpId;
            tak.isRead = "true";
            tak.isDone = "false";
            tak.isReadComment = "false";
            tak.TakenForNotification = "true";
            DataToSavex.Add(tak);

            var takx = new TaskAuditData();
            takx.AddedFromIP = Ip.ToString();
            takx.AddedBy = EmpId;
            takx.AuthorizationType = "AssignTo";
            takx.DueDate = Date;
            takx.ResponsiblePersonId = AssignedId;
            takx.isRead = "false";
            takx.isDone = "false";
            takx.isReadComment = "false";
            takx.TakenForNotification = "true";
            DataToSavex.Add(takx);

        }
       
        void LoadChildData(string Md)
        {
            DataToSavex[0].TaskManagerMasterId =Md;
            DataToSavex[1].TaskManagerMasterId =Md;
        }
            
        private async void Button_Click(object sender, EventArgs e)
        {
            var current = Connectivity.NetworkAccess;

            if (current == NetworkAccess.Internet)
            {
                try {
                    if (Desc != null && Status != null && AssignedId != null && Date != null)
                    {
                        Device.BeginInvokeOnMainThread(() =>
                        {
                            DisplayAlert("Alert", "Please Wait ...", "OK");
                        });

                        submitbtn.IsVisible = false;
                        LoadData();
                        string url = BaseLink + "/api/MyTask/TasksCreate";
                        var client = new HttpClient();
                        client.BaseAddress = new Uri(url);
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                        StringContent content = new StringContent(JsonConvert.SerializeObject(DataToSave), Encoding.UTF8, "application/json");
                        HttpResponseMessage response = await client.PostAsync(url, content);
                        var result = await response.Content.ReadAsStringAsync();
                        var Md = JsonConvert.DeserializeObject(result);
                        if (Md.ToString().Contains("TD"))
                        {
                            LoadChildData(Md.ToString());

                            string urlx = BaseLink + "/api/Aud/MId/" + Md;

                            var clientx = new HttpClient();
                            clientx.BaseAddress = new Uri(urlx);
                            clientx.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", "Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=");
                            StringContent contentx = new StringContent(JsonConvert.SerializeObject(DataToSavex), Encoding.UTF8, "application/json");
                            HttpResponseMessage responsex = await clientx.PostAsync(urlx, contentx);
                            var resultx = await responsex.Content.ReadAsStringAsync();
                            var Mdx = JsonConvert.DeserializeObject(resultx);
                            if (Mdx.Equals("true"))
                            {
                                conn.CreateTable<MasterIdFetchTable>();
                                conn.CreateTable<DueDateTable>();

                                MasterIdFetchTable md = new MasterIdFetchTable();

                                var ID = (from y in conn.Table<MasterIdFetchTable>() select y.Id).ToList();
                                var x = ID.Count();

                                if (x == 1)
                                {
                                    var val = ID.FirstOrDefault();
                                    md.MasterId = Md.ToString();
                                    md.Id = val;
                                    conn.Update(md);
                                }

                                else
                                {
                                    md.MasterId = Md.ToString();
                                    conn.Insert(md);
                                }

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

                                await Navigation.PushAsync(new TasksBottomNavigation());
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