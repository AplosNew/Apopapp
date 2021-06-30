using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using EssentialUIKit.Models;
using EssentialUIKit.Views;
using Flurl.Http;
using Newtonsoft.Json;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Model = EssentialUIKit.Models.Article;

namespace EssentialUIKit.ViewModels
{
    
    public class MyTaskHomeViewModel : BaseViewModel
    {
        private ObservableCollection<Model> featuredStories;
        private Command notificationCommand;
        string EmpId, val, valx,valf,BaseLink;
        string vald,vale;
               
        public ObservableCollection<Model> FeaturedStories
        {
            get
            {
                return this.featuredStories;
            }

            set
            {
                if (this.featuredStories == value)
                {
                    return;
                }

                this.featuredStories = value;
                this.NotifyPropertyChanged();
            }
        }
        public SQLiteConnection conn;
        public MyTaskHomeViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();           
            EmpId = valuex.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();


            string url =BaseLink+ "/api/MyTask/GetMenu?EmpId=" + EmpId + "&taskstatus=Active";
            this.FeaturedStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "creation",
                    Name = "My Creation",
                    Author=val,
                 },

                new Model
                {
                   ImagePath ="mytask",
                    Name = "My Tasks",
                    Author=valx,
                 },

                new Model
                {
                    ImagePath = "check",
                    Name = "To Check",
                    Author=vald,
                },

                new Model
                {
                    ImagePath = "crossch",
                    Name = "To Cross-Check",
                    Author=vale,
                },

                new Model
                {
                    ImagePath = "approve.png",
                    Name = "To Approve",
                     Author=valf,
                },
         
              };

            callfuncn(url);            
        }

        async void callfuncn(string url)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data != null)
                {
                    var x = data.ToArray();
                    var z = x[0].NoOfTasks;
                    var zx = x[2].NoOfTasks;
                    var zd = x[7].NoOfTasks;
                    var ze = x[8].NoOfTasks;
                    var zf = x[9].NoOfTasks;
                    val = "(" + z + ")";
                    valx = "(" + zx + ")";
                    vald = "(" + zd + ")";
                    vale = "(" + ze + ")";
                    valf = "(" + zf + ")";                  
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
            this.FeaturedStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "creation",
                    Name = "My Creation",
                    Author=val,
                 },

                new Model
                {
                    ImagePath ="mytask",
                    Name = "My Tasks",
                    Author=valx,
                 },

                new Model
                {
                    ImagePath = "check",
                    Name = "To Check",
                    Author=vald,
                },

                new Model
                {
                    ImagePath = "crossch",
                    Name = "To Cross-Check",
                    Author=vale,
                },

                new Model
                {
                    ImagePath = "approve.png",
                    Name = "To Approve",
                    Author=valf,
                },              
              
            };

        }
        public Command NotificationCommand
        {
            get { return notificationCommand ?? (notificationCommand = new Command(this.NotificationClicked)); }
        }
             
        private async void NotificationClicked(object obj)
        {
            await Application.Current.MainPage.Navigation.PushAsync(new TaskNotificationPage());

        }

    }
}