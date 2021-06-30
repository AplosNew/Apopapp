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
    public class LeaveHistoryViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<LeaveHistory> lvDetails = null;

        public SQLiteConnection conn;
        string BaseLink, GroupId, EmpId, CompId, PlantId;
        public LeaveHistoryViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuey = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = valuey.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            string url = BaseLink+"/api/LeaveSystem/GetEmp?EmpId="+EmpId;
            Function(url);
        }

        public async void Function(string urlx)
        {
            try {
                var datax = await urlx.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveData>>();
                if (datax != null)
                {
                    foreach (LeaveData emp in datax)
                    {
                        PlantId = emp.PlantID;
                        CompId = emp.CompanyId;
                    }
                }

                string url = BaseLink + "/api/LeaveSystem/GetHistory?CGId=" + GroupId + "&CompId=" + CompId +
                 "&plantId=" + PlantId + "&EmpId=" + EmpId;

                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveHistory>>();
                if (data != null)
                {
                    this.LvDetails = new ObservableCollection<LeaveHistory>();
                    {
                        foreach (LeaveHistory emp in data)
                        {
                            if (emp.IsApproved == "true")
                            {
                                this.LvDetails.Add(new LeaveHistory()
                                {
                                    FromDate = emp.FromDate.Split(' ')[0],
                                    ToDate = emp.ToDate.Split(' ')[0],
                                    IsApproved = "Approved: Yes",
                                    LvReason = "Reason: " + emp.LvReason,
                                    leaveTypeName = emp.leaveTypeName,
                                    LeaveDayType = emp.LeaveDayType,
                                    BackgroundGradientStart = "#d54381",
                                    BackgroundGradientEnd = "#7644ad",
                                    CardTypeIcon = "Visa.png"
                                });
                            }
                            else
                            {
                                this.LvDetails.Add(new LeaveHistory()
                                {
                                    FromDate = emp.FromDate.Split(' ')[0],
                                    ToDate = emp.ToDate.Split(' ')[0],
                                    IsApproved = "Approved: No",
                                    LvReason = "Reason: " + emp.LvReason,
                                    leaveTypeName = emp.leaveTypeName,
                                    LeaveDayType = emp.LeaveDayType,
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
        public ObservableCollection<LeaveHistory> LvDetails
        {
            get { return lvDetails; }
            set
            {
                if (lvDetails != value)
                {
                    lvDetails = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string lvDetails = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(lvDetails));
        }

    }
}
