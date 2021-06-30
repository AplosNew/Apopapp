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
    public class Attndsummviewmodel : INotifyPropertyChanged
    {
        private ObservableCollection<AttndData> attnddet = null;

        public SQLiteConnection conn;
        string BaseLink,EmpId;
        public Attndsummviewmodel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            
            Function();
        }

        public async void Function()
        {
            try
            {
                string url = BaseLink + "/api/Attendance/GetAttnd?EmpId=" + EmpId;

                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<AttndData>>();
                if (data != null)
                {
                    this.AttndDetails = new ObservableCollection<AttndData>();
                    {
                        foreach (AttndData emp in data)
                        {

                            if (emp.InTime != null && emp.OutTime == null)
                            {
                                this.AttndDetails.Add(new AttndData()
                                {
                                    EmpSystemID = emp.EmpSystemID,
                                    DayStatus = "Status : " + emp.DayStatus,
                                    WorkDate = "Date : " + emp.WorkDate.Split(' ')[0],
                                    InTime = "InTime : " + emp.InTime.Split(' ')[1] + " " + emp.InTime.Split(' ')[2],
                                    OutTime = "OutTime : " + emp.OutTime,
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }
                            else if (emp.OutTime != null && emp.InTime == null)
                            {
                                this.AttndDetails.Add(new AttndData()
                                {
                                    EmpSystemID = emp.EmpSystemID,
                                    DayStatus = "Status : " + emp.DayStatus,
                                    WorkDate = "Date : " + emp.WorkDate.Split(' ')[0],
                                    InTime = "InTime : " + emp.InTime,
                                    OutTime = "OutTime : " + emp.OutTime.Split(' ')[1] + " " + emp.OutTime.Split(' ')[2],
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }
                            else if (emp.InTime != null && emp.OutTime != null)
                            {
                                this.AttndDetails.Add(new AttndData()
                                {
                                    EmpSystemID = emp.EmpSystemID,
                                    DayStatus = "Status : " + emp.DayStatus,
                                    WorkDate = "Date : " + emp.WorkDate.Split(' ')[0],
                                    InTime = "InTime : " + emp.InTime.Split(' ')[1] + " " + emp.InTime.Split(' ')[2],
                                    OutTime = "OutTime : " + emp.OutTime.Split(' ')[1] + " " + emp.OutTime.Split(' ')[2],
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }
                            else
                            {
                                this.AttndDetails.Add(new AttndData()
                                {
                                    EmpSystemID = emp.EmpSystemID,
                                    DayStatus = "Status : " + emp.DayStatus,
                                    WorkDate = "Date : " + emp.WorkDate.Split(' ')[0],
                                    InTime = "InTime : " + emp.InTime,
                                    OutTime = "OutTime : " + emp.OutTime,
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
                Device.BeginInvokeOnMainThread(() =>
                {
                    Application.Current.MainPage.DisplayAlert("Alert", ex.Message, "ok");
                });
            }

        }
        public ObservableCollection<AttndData> AttndDetails
        {
            get { return attnddet; }
            set
            {
                if (attnddet != value)
                {
                    attnddet = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string attnddet = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(attnddet));
        }

    }
}