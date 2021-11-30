using EssentialUIKit.Models;
using Plugin.Connectivity;
using SQLite;
using System;
using System.Linq;
using Xamarin.Forms;
using Xamarin.Forms.Internals;
using Xamarin.Forms.Xaml;

namespace EssentialUIKit.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyTasksLandingPage
    {
        int counter ; 
        public SQLiteConnection conn;
        public MyTasksLandingPage(string Param)
        {
            InitializeComponent();
            var seconds = TimeSpan.FromSeconds(1);
            Device.StartTimer(seconds, () =>
            {
                CheckConnection();
                return false;
            });
            conn = DependencyService.Get<Isqlite>().GetConnection();
            conn.CreateTable<toggleswitchModel>();
            conn.CreateTable<PageDeciderDataModel>();
            if (Param.Equals("Active"))
            {
                Funcn();
            }
            else
            {
                ClosedFuncn();
            }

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
        void Funcn()
        {
            lbl.Text = "Active Tasks";
            counter = 1;
            toggleswitchModel ts = new toggleswitchModel();
            int x = 0;
            var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

            if (xy.Count() == 0)
            {
                ts.count = "1";
                x = conn.Insert(ts);
            }
            else
            {
                var id = xy.SingleOrDefault();
                ts.count = "1";
                ts.Id = id;
                x = conn.Update(ts);
            }
        }
        void ClosedFuncn()
        {
            lbl.Text = "Closed Tasks";
            counter = 0;
            toggleswitchModel ts = new toggleswitchModel();
            int x = 0;
            var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

            if (xy.Count() == 0)
            {
                ts.count = "0";
                x = conn.Insert(ts);
            }
            else
            {
                var id = xy.SingleOrDefault();
                ts.count = "0";
                ts.Id = id;
                x = conn.Update(ts);
            }
        }

        private async void TapGestureRecognizer_Tapped(object sender, EventArgs e)
        {
            var x = (((TappedEventArgs)e).Parameter) as Article;
            var y = x.Name.Split(' ')[0];

            PageDeciderDataModel pg = new PageDeciderDataModel();
            int z = 0;
            var xy = (from m in conn.Table<PageDeciderDataModel>() select m.Id).ToList();
                       
            switch (y)
            {
                case "OverDue":
                    if (xy.Count() == 0)
                    {
                        pg.Page = "OverDue";
                        z = conn.Insert(pg);
                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        pg.Page = "OverDue";
                        pg.Id = id;
                        z = conn.Update(pg);
                    }
                    await Navigation.PushAsync(new TasksDetailPage());
                    break;

                case "Today":                  
                    if (xy.Count() == 0)
                    {
                        pg.Page = "Today";
                        z = conn.Insert(pg);
                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        pg.Page = "Today";
                        pg.Id = id;
                        z = conn.Update(pg);
                    }
                    await Navigation.PushAsync(new TasksDetailPage());
                    break;

                case "NextWeek":
                    if (xy.Count() == 0)
                    {
                        pg.Page = "Next Week";
                        z = conn.Insert(pg);
                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        pg.Page = "Next Week";
                        pg.Id = id;
                        z = conn.Update(pg);
                    }
                    await Navigation.PushAsync(new TasksDetailPage());
                    break;

                case "Future-Tasks":
                    if (xy.Count() == 0)
                    {
                        pg.Page = "Future";
                        z = conn.Insert(pg);
                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        pg.Page = "Future";
                        pg.Id = id;
                        z = conn.Update(pg);
                    }
                    await Navigation.PushAsync(new TasksDetailPage());
                    break;
            }                   
        }

        private async void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            try {
                toggleswitchModel ts = new toggleswitchModel();
                int x = 0;
                var xy = (from y in conn.Table<toggleswitchModel>() select y.Id).ToList();

                counter += 1;
                if (counter % 2 == 0)
                {
                    lbl.Text = "Closed Tasks";
                    if (xy.Count() == 0)
                    {
                        ts.count = "0";
                        x = conn.Insert(ts);
                        await Navigation.PushAsync(new MyTasksLandingPage("Closed"));

                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        ts.count = "0";
                        ts.Id = id;
                        x = conn.Update(ts);
                        await Navigation.PushAsync(new MyTasksLandingPage("Closed"));

                    }
                }
                else
                {
                    lbl.Text = "Active Tasks";
                    if (xy.Count() == 0)
                    {
                        ts.count = "1";
                        x = conn.Insert(ts);
                        await Navigation.PushAsync(new MyTasksLandingPage("Active"));

                    }
                    else
                    {
                        var id = xy.SingleOrDefault();
                        ts.count = "1";
                        ts.Id = id;
                        x = conn.Update(ts);
                        await Navigation.PushAsync(new MyTasksLandingPage("Active"));

                    }
                }
            }
            catch(Exception)
            {

            }
            
        }
    }
}