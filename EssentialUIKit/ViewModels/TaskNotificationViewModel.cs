using System.Collections.ObjectModel;
using System.Runtime.Serialization;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using EssentialUIKit.Models;
using Model = EssentialUIKit.Models.TaskNotificationsListModel;
using SQLite;
using System.Linq;
using Flurl.Http;
using System.Collections.Generic;
using System;

namespace EssentialUIKit.ViewModels
{
    public class TaskNotificationViewModel : BaseViewModel
    {
        private ObservableCollection<Model> tasknot;

        private Command<object> itemTappedCommand;
        public SQLiteConnection conn; string EmpId,BaseLink;
        public TaskNotificationViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            string url =BaseLink+ "/api/MyTask/GetUnreadTasks?EmpId=" + EmpId;

            Function(url);
           
        }

        async void Function(string url)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<Model>>();
                if (data != null)
                {
                    this.TaskNotificationsList = new ObservableCollection<Model>();
                    {
                        foreach (Model tsk in data)
                        {
                            this.TaskNotificationsList.Add(new Model()
                            {
                                UserName = "-",
                                BackgroundColor = "#837bff",
                                Description = "Task:- " + tsk.TaskType,
                                Detail = tsk.TaskDescription,
                                TaskID = tsk.AuthorizationType,
                                Time = "Status:- " + tsk.CurrentStatus,
                                IsRead = false,
                                Id = tsk.Id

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
        public ObservableCollection<Model> TaskNotificationsList
        {
            get
            {
                return this.tasknot;
            }

            set
            {
                if (this.tasknot == value)
                {
                    return;
                }

                this.tasknot = value;
                this.NotifyPropertyChanged();
            }
        }

        public Command<object> ItemTappedCommand
        {
            get
            {
                return this.itemTappedCommand ?? (this.itemTappedCommand = new Command<object>(this.ItemSelected));
            }
        }      
       
        private void ItemSelected(object selectedItem)
        {
            ((selectedItem as Syncfusion.ListView.XForms.ItemTappedEventArgs)?.ItemData as Model).IsRead = true;
            // Do something
        }

    }
}