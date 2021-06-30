using EssentialUIKit.Models;
using EssentialUIKit.Views;
using Flurl.Http;
using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Model = EssentialUIKit.Models.Article;


namespace EssentialUIKit.ViewModels
{
    public class MyTaskToCrossCheckViewModel : BaseViewModel
    {
        public SQLiteConnection conn; 
        decimal x = 0, y = 0, z = 0, a = 0, b = 0, c = 0;
        private ObservableCollection<Model> featuredStories;
        private ObservableCollection<Model> latestStories;
        private ObservableCollection<TaskDetailData> tskDetailsx = null;
        private ObservableCollection<TaskDetailData> tskDetailsy = null;
        private ObservableCollection<TaskDetailData> tskDetailsz = null;
        private ObservableCollection<TaskDetailData> tskDetailsa = null;
        private ObservableCollection<TaskDetailData> tskDetailsb = null;
        private ObservableCollection<TaskDetailData> tskDetailsc = null;
        string EmpId, BaseLink;
        public MyTaskToCrossCheckViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<PageDeciderDataModel>();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault(); 
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();


            this.FeaturedStories = new ObservableCollection<Model>
             {
                new Model
                {
                    ImagePath = "action",
                    Name = "Actionable",
                    AverageReadingTime ="Count :- "+y.ToString()
                },
                new Model
                {
                    ImagePath = "nonaction1.png",
                    Name = "Non-Actionable",
                    AverageReadingTime = "Count :- "+x.ToString()
                },
                new Model
                {
                    ImagePath = "unread_",
                    Name = "Unread",
                    AverageReadingTime = "Count :- "+z.ToString()
                }

              };

            this.LatestStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "Action_.png",
                    Name = "Actionable",
                    Author = "Count :- "+b.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath ="nonaction.png",
                    Name = "Non-Actionable",
                    Author = "Count :- "+a.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "unread.png",
                    Name = "Unread",
                    Author = "Count :- "+c.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                }
             };

            string url = BaseLink+ "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=All&taskstatus=Active";
            string urlx = BaseLink+ "/api/MyTask/GetTasks?EmpId=" + EmpId + "&authorizationType=CrossCheckBy&flag=All&taskstatus=Closed";

            Function(url,urlx);
            
            this.BookmarkCommand = new Command(this.BookmarkButtonClicked);
            this.FeatureStoriesCommand = new Command(this.FeatureStoriesClicked);
            this.ItemSelectedCommand = new Command(this.ItemSelected);
        }
        async void Function(string url,string urlx)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (data != null)
                {
                    this.TskDetailsx = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.CurrentStatus != "ToClose")
                            {
                                this.TskDetailsx.Add(new TaskDetailData()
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
                            if (tsk.CurrentStatus.Equals("ToClose"))
                            {
                                this.TskDetailsy.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                y = y + 1;
                            }
                        }
                    }
                    this.TskDetailsz = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in data)
                        {
                            if (tsk.IsRead.Equals("false"))
                            {
                                this.TskDetailsz.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                z = z + 1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
            }
            try
            {
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<TaskDetailData>>();
                if (datax != null)
                {
                    this.TskDetailsa = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in datax)
                        {
                            if (tsk.CurrentStatus != "ToClose")
                            {
                                this.TskDetailsa.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,

                                });
                                a = a + 1;
                            }
                        }
                    }
                    this.TskDetailsb = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in datax)
                        {
                            if (tsk.CurrentStatus.Equals("ToClose"))
                            {
                                this.TskDetailsb.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                b = b + 1;
                            }
                        }
                    }
                    this.TskDetailsc = new ObservableCollection<TaskDetailData>();
                    {
                        foreach (TaskDetailData tsk in datax)
                        {
                            if (tsk.IsRead.Equals("false"))
                            {
                                this.TskDetailsc.Add(new TaskDetailData()
                                {
                                    TaskDescription = tsk.TaskDescription,
                                });
                                c = c + 1;
                            }
                        }

                    }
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
                    ImagePath = "action.jpg",
                    Name = "Actionable",
                    AverageReadingTime ="Count :- "+y.ToString()
                },
                new Model
                {
                    ImagePath = "nonaction1.png",
                    Name = "Non-Actionable",
                    AverageReadingTime = "Count :- "+x.ToString()
                },
                new Model
                {
                    ImagePath = "unread_.jpg",
                    Name = "Unread",
                    AverageReadingTime = "Count :- "+z.ToString()
                }

              };

            this.LatestStories = new ObservableCollection<Model>
            {
                new Model
                {
                    ImagePath = "Action_.png",
                    Name = "Actionable",
                    Author = "Count :- "+b.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath ="nonaction.png",
                    Name = "Non-Actionable",
                    Author = "Count :- "+a.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                },
                new Model
                {
                    ImagePath = "unread.png",
                    Name = "Unread",
                    Author = "Count :- "+c.ToString(),
                    Date="Hi",
                    AverageReadingTime = "Hello"
                }
             };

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

        public Command BookmarkCommand { get; set; }

        public Command FeatureStoriesCommand { get; set; }

        public Command ItemSelectedCommand { get; set; }

        private async void BookmarkButtonClicked(object obj)
        {
            if (obj is Model article)
            {
                article.IsBookmarked = !article.IsBookmarked;
                var x = article.Name; 
                PageDeciderDataModel pg = new PageDeciderDataModel();
                int z = 0;
                var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Id).ToList();

                switch (x)
                {
                    case "Actionable":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Actionable Closed";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Actionable Closed";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Application.Current.MainPage.Navigation.PushAsync(new ToCrossCheckDetails());
                        break;

                    case "Non-Actionable":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Non-Actionable Closed";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Non-Actionable Closed";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Application.Current.MainPage.Navigation.PushAsync(new ToCrossCheckDetails());
                        break;


                    case "Unread":
                        if (xy.Count() == 0)
                        {
                            pg.Page = "Unread Closed";
                            z = conn.Insert(pg);
                        }
                        else
                        {
                            var id = xy.SingleOrDefault();
                            pg.Page = "Unread Closed";
                            pg.Id = id;
                            z = conn.Update(pg);
                        }
                        await Application.Current.MainPage.Navigation.PushAsync(new ToCrossCheckDetails());
                        break;
                }

            }
        }
        private void FeatureStoriesClicked(object obj)
        {
            // Do something
        }

        private void ItemSelected(object obj)
        {
            // Do something
        }
        public ObservableCollection<TaskDetailData> TskDetailsx
        {
            get { return tskDetailsx; }
            set
            {
                if (tskDetailsx == value)
                {
                    return;
                }
                this.tskDetailsx = value;
                this.NotifyPropertyChanged();

            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsy
        {
            get { return tskDetailsy; }
            set
            {
                if (tskDetailsy == value)
                {
                    return;
                }
                this.tskDetailsy = value;
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsz
        {
            get { return tskDetailsz; }
            set
            {
                if (tskDetailsz == value)
                {
                    return;
                }
                this.tskDetailsz = value;
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsa
        {
            get { return tskDetailsa; }
            set
            {
                if (tskDetailsa == value)
                {
                    return;
                }
                this.tskDetailsa = value;
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsb
        {
            get { return tskDetailsb; }
            set
            {
                if (tskDetailsb == value)
                {
                    return;
                }
                this.tskDetailsb = value;
                this.NotifyPropertyChanged();
            }
        }
        public ObservableCollection<TaskDetailData> TskDetailsc
        {
            get { return tskDetailsc; }
            set
            {
                if (tskDetailsc == value)
                {
                    return;
                }
                this.tskDetailsc = value;
                this.NotifyPropertyChanged();
            }
        }


    }
}
