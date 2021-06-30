using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Xamarin.Forms;

namespace EssentialUIKit.ViewModels
{
   public class TaskDetailsViewModel:INotifyPropertyChanged
    {
        private ObservableCollection<TaskDetailData> tskDetails = null;

        public SQLiteConnection conn;
        string EmpId,x,Page, BaseLink;
        public TaskDetailsViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            var valuey = (from y in conn.Table<PageDeciderDataModel>() select y.Page).ToList();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            EmpId = valuex.SingleOrDefault();
            Page = valuey.SingleOrDefault();
            Funcn();
        }

        void Funcn()
        {           
            if (Page.Equals("OverDue"))
            {
                Overdue();
            }
            else if(Page.Equals("Today"))
            {
                Today();
            }
            else if(Page.Equals("High Priority"))
            {
                HighPriority();
            }
            else if(Page.Equals("Next Week"))
            {
                NextWeek();
            }
            else if(Page.Equals("Future"))
            {
                Future();
            }
            else if(Page.Equals("Unread"))
            {
                Unread();
            }
            else
            {
                All();
            }
        }

        public async void Overdue()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                 url =BaseLink+ "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=OverDue&taskstatus=Active";
            }
            else
            {
                url = BaseLink+"/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=OverDue&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus != "ToClose" && Convert.ToDateTime(tsk.DueDateFilter) < Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")))
                            {

                                this.TskDetails.Add(new TaskDetailData()
                                {
                                    Id = tsk.Id,
                                    TaskType = "Task : " + tsk.TaskType,
                                    TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                    CurrentStatus = "Status : " + tsk.CurrentStatus,
                                    DueDate = "Due : " + tsk.DueDate,
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public async void Today()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink+ "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=Today&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=Today&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }
    
        public async void Unread()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=Unread&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=Unread&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public async void Future()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=FutureTasks&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=FutureTasks&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public async void HighPriority()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=HighPriorityTasks&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=HighPriorityTasks&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public async void NextWeek()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=ThisWeek&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=ThisWeek&taskstatus=Closed";

            }
            try { 
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }

        public async void All()
        {
            var valuex = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            x = valuex.SingleOrDefault();
            string url = "";
            if (x.Equals("1"))
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=All&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=AssignTo&flag=All&taskstatus=Closed";

            }
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {

                            this.TskDetails.Add(new TaskDetailData()
                            {
                                Id = tsk.Id,
                                TaskType = "Task : " + tsk.TaskType,
                                TaskDescription = "Descp : " + tsk.TaskDescription.Split(',')[0],
                                CurrentStatus = "Status : " + tsk.CurrentStatus,
                                DueDate = "Due : " + tsk.DueDate,
                                BackgroundGradientStart = "#d54381",
                                BackgroundGradientEnd = "#7644ad",
                                CardTypeIcon = "Visa.png"
                            });

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string tskDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(tskDetails));
        }

        public ObservableCollection<TaskDetailData> TskDetails
        {
            get { return tskDetails; }
            set
            {
                if (tskDetails != value)
                {
                    tskDetails = value;
                    OnPropertyChanged();
                }
            }
        }

    }
}
