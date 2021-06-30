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
    public class ToCrossCheckDetailsViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<TaskDetailData> tskDetails = null;

        public SQLiteConnection conn;
        string EmpId, Page, BaseLink;
        public ToCrossCheckDetailsViewModel()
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
            if (Page.Equals("Actionable Active"))
            {
                ActionActive();
            }
            else if (Page.Equals("Non-Actionable Active"))
            {
                ActiveNAction();
            }
            else if (Page.Equals("Unread Active"))
            {
                ActiveUnread();
            }
            else if (Page.Equals("Unread Closed"))
            {
                ClosedUnread();
            }
            else if (Page.Equals("Non-Actionable Closed"))
            {
                ClosedNaction();
            }
            else
            {
                ClosedAction();
            }

        }

        public async void ClosedUnread()
        {
            try
            {
                string url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=NotRead&taskstatus=Closed";
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.IsRead.Equals("false"))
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

        public async void ClosedNaction()
        {
            try { 
            string url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=NonAction&taskstatus=Closed";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
            if (data != null)
            {
                this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus != "ToClose")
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

        public async void ActiveUnread()
        {
            try { 
            string url =BaseLink+ "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=NotRead&taskstatus=Active";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
            if (data != null)
            {
                this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.IsRead.Equals("false"))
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

        public async void ActiveNAction()
        {
            try { 
            string url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=NonAction&taskstatus=Active";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
            if (data != null)
            {
                this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus != "ToClose")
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

        public async void ClosedAction()
        {
            try { 
            string url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=All&taskstatus=Closed";

            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus.Equals("ToClose"))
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

        public async void ActionActive()
        {
            try{ 
            string url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=All&taskstatus=Active";
            var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
            if (data != null)
            {
                this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus.Equals("ToClose"))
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