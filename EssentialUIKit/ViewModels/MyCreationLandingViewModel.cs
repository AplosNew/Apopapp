using System.Collections.ObjectModel;
using Xamarin.Forms;
using SQLite;
using System.Linq;
using Xamarin.Forms.Internals;
using Model = EssentialUIKit.Models.Article;
using EssentialUIKit.Models;
using EssentialUIKit.Views;
using Flurl.Http;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System;

namespace EssentialUIKit.ViewModels
{

    public class MyCreationLandingViewModel : BaseViewModel
    {
        public SQLiteConnection conn;
        private ObservableCollection<Model> featuredStories;
        private ObservableCollection<Model> latestStories;
        private ObservableCollection<TaskDetailData> tskDetails;
        private ObservableCollection<TaskDetailData> tskDetailsx ;
        private ObservableCollection<TaskDetailData> tskDetailsy ;
        private ObservableCollection<TaskDetailData> tskDetailsz ;
        private ObservableCollection<TaskDetailData> tskDetailsa ;
        private ObservableCollection<TaskDetailData> tskDetailsb ;
        private ObservableCollection<TaskDetailData> tskDetailsc ;

        string EmpId,m,BaseLink;
        decimal x =0,y=0,z=0,a=0,b=0,c=0,d=0;
        public MyCreationLandingViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<toggleswitchModel>();
            conn.CreateTable<PageDeciderDataModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuey = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = valuey.SingleOrDefault();
            var value = (from y in conn.Table<toggleswitchModel>() select y.count).ToList();
            m = value.SingleOrDefault();
            string url = "";

            this.LatestStories = new ObservableCollection<Model>
            {

                new Model
                {
                    ImagePath = "highp.png",
                    Name = "High Priority",
                    Author = "Count :- "+b.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "Review.png",
                    Name = "Review & Close",
                    Author = "Count :- "+x.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "taskall.png",
                    Name = "All Tasks",
                    Author ="Count :- "+y.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                }
            };

            this.FeaturedStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "today.png",
                    Name = "Today ("+z.ToString()+")",

                },
                new Model
                {
                    ImagePath = "overdue.png",
                    Name = "OverDue ("+a.ToString()+")",

                },
                new Model
                {
                    ImagePath = "next.png",
                    Name = "NextWeek ("+c.ToString()+")",

                },
                 new Model
                {
                    ImagePath = "futuret.png",
                    Name = "Future-Tasks ("+d.ToString()+")",

                }
            };

            if (m.Equals("1"))
            {
               url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CreatedBy&flag=All&taskstatus=Active";
            }
            else
            {
                url = BaseLink + "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CreatedBy&flag=All&taskstatus=Closed";
            }
            Funcn(url);

            this.MenuCommand = new Command(this.MenuClicked);
            this.BookmarkCommand = new Command(this.BookmarkButtonClicked);
            this.FeatureStoriesCommand = new Command(this.FeatureStoriesClicked);
            this.ItemSelectedCommand = new Command(this.ItemSelected);
        }
        async void Funcn(string url)
        {
            try {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetailsx = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            this.TskDetailsx.Add(new TaskDetailData()
                            {
                                TaskDescription = tsk.TaskDescription,

                            });
                            y = y + 1;
                        }
                    }
                    this.TskDetails = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus == "ToClose")
                            {
                                this.TskDetails.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                x = x + 1;
                            }
                        }
                    }
                    this.TskDetailsy = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.DueDateFilter.Equals(DateTime.Now.ToString("dd-MMM-yyyy")))
                            {
                                this.TskDetailsy.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                z = z + 1;
                            }
                        }
                    }
                    this.TskDetailsz = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus != "ToClose" && Convert.ToDateTime(tsk.DueDateFilter) < Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")))
                            {
                                this.TskDetailsz.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                a = a + 1;
                            }
                        }
                    }

                    this.TskDetailsa = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (Convert.ToDouble(tsk.TaskPriority) > 4.5)
                            {
                                this.TskDetailsa.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                b = b + 1;
                            }
                        }
                    }

                    this.TskDetailsb = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (Convert.ToDateTime(DateTime.Now.ToString("dd-MMM-yyyy")) < Convert.ToDateTime(tsk.DueDateFilter) && Convert.ToDateTime(tsk.DueDateFilter) < Convert.ToDateTime(DateTime.Now.AddDays(9).ToString("dd-MMM-yyyy")))
                            {
                                this.TskDetailsb.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                c = c + 1;
                            }
                        }
                    }

                    this.TskDetailsc = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (Convert.ToDateTime(tsk.DueDateFilter) > Convert.ToDateTime(DateTime.Now.AddDays(8).ToString("dd-MMM-yyyy")))
                            {
                                this.TskDetailsc.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                d = d + 1;
                            }
                        }
                    }
                }

                this.LatestStories = new ObservableCollection<Model>
            {

                new Model
                {
                    ImagePath = "highp.png",
                    Name = "High Priority",
                    Author = "Count :- "+b.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "Review.png",
                    Name = "Review & Close",
                    Author = "Count :- "+x.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "taskall.png",
                    Name = "All Tasks",
                    Author ="Count :- "+y.ToString(),
                    Date = "Hi",
                    AverageReadingTime = "Hello"
                }
            };

                this.FeaturedStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "today.png",
                    Name = "Today ("+z.ToString()+")",

                },
                new Model
                {
                    ImagePath = "overdue.png",
                    Name = "OverDue ("+a.ToString()+")",

                },
                new Model
                {
                    ImagePath = "next.png",
                    Name = "NextWeek ("+c.ToString()+")",

                },
                 new Model
                {
                    ImagePath = "futuret.png",
                    Name = "Future-Tasks ("+d.ToString()+")",

                }
            };
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }

        }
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

        public ObservableCollection<Model> LatestStories
        {
            get
            {
                return this.latestStories;
            }

            set
            {
                if (this.latestStories == value)
                {
                    return;
                }

                this.latestStories = value;
                this.NotifyPropertyChanged();
            }
        }
        public Command MenuCommand { get; set; }
        public Command BookmarkCommand { get; set; }
        public Command FeatureStoriesCommand { get; set; }
        public Command ItemSelectedCommand { get; set; }
        private void MenuClicked(object obj)
        {
        }
        private void FeatureStoriesClicked(object obj)
        {

        }

        private void ItemSelected(object obj)
        {

        }
        public ObservableCollection<TaskDetailData> TskDetails
        {
            get { return tskDetails; }
            set
            {
                if (tskDetails != value)
                {
                    this.tskDetails = value;
                    return;
                }
                
                this.NotifyPropertyChanged();
                
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsx
        {
            get { return tskDetailsx; }
            set
            {
                if (tskDetailsx != value)
                {
                    this.tskDetailsx = value; 
                    return;
                }
               
                this.NotifyPropertyChanged();

            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsy
        {
            get { return tskDetailsy; }
            set
            {
                if (tskDetailsy != value)
                {
                    this.tskDetailsy = value; 
                    return;
                }
                
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsz
        {
            get { return tskDetailsz; }
            set
            {
                if (tskDetailsz != value)
                {
                    this.tskDetailsz = value; 
                    return;
                }
              
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsa
        {
            get { return tskDetailsa; }
            set
            {
                if (tskDetailsa != value)
                {
                    this.tskDetailsa = value;
                    return;
                }
               
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsb
        {
            get { return tskDetailsb; }
            set
            {
                if (tskDetailsb != value)
                {
                    this.tskDetailsb = value;
                    return;
                }
              
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsc
        {
            get { return tskDetailsc; }
            set
            {
                if (tskDetailsc != value)
                {
                    this.tskDetailsc = value;
                     return;
                }
                this.NotifyPropertyChanged();
            }
        }

        private async void BookmarkButtonClicked(object obj)
        {
            PageDeciderDataModel pg = new PageDeciderDataModel();
            int z = 0;
            var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Id).ToList();

            if (obj is Model article)
            {
                article.IsBookmarked = !article.IsBookmarked;
                var x = article.Name;
                switch (x)
                {
                    case "All Tasks":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "All";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "All";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }

                        await Application.Current.MainPage.Navigation.PushAsync(new MyCreationTaskDetails());
                        break;

                    case "High Priority":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "High Priority";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "High Priority";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Application.Current.MainPage.Navigation.PushAsync(new MyCreationTaskDetails());
                        break;


                    case "Review & Close":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Review & Close";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Review & Close";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Application.Current.MainPage.Navigation.PushAsync(new MyCreationTaskDetails());
                        break;
                }
            }
        }      
    }
}
