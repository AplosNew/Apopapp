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
    public class LeaveBalanceViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<LeaveBalanceData> lvDetails = null;

        public SQLiteConnection conn;
        string BaseLink,GroupId,EmpId,CalId,PlantId;
        public LeaveBalanceViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var valuey = (from y in conn.Table<AuthModel>() select y.GroupId).ToList();
            GroupId = valuey.SingleOrDefault();
            var valuex = (from y in conn.Table<MyAppUserInfo>() select y.UserId).ToList();
            EmpId = valuex.SingleOrDefault();
            var valuez = (from y in conn.Table<CalenderIdModel>() select y.EmpPlantId).ToList();
            PlantId = valuez.SingleOrDefault();
            var valuea = (from y in conn.Table<CalenderIdModel>() select y.CalId).ToList();
            CalId = valuea.SingleOrDefault();

            Function();
        }

        public async void Function()
        {
        string url = BaseLink+"/api/LeaveSystem/GetLeaveBalance?EmpId="+EmpId+"&CalId="+CalId;
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<LeaveBalanceData>>();
                if (data != null)
                {
                    this.LvDetails = new ObservableCollection<LeaveBalanceData>();
                    {
                        foreach (LeaveBalanceData emp in data)
                        {

                            this.LvDetails.Add(new LeaveBalanceData()
                            {
                                Id = emp.Id,
                                LeaveName = emp.LeaveName,
                                OpeningBalance= "Opening : " + (Convert.ToDecimal(emp.CarryForwardOpeningBalance) + Convert.ToDecimal(emp.BroughtForward)).ToString("F2"),
                                AvailedDays = "Availed : " + Convert.ToDecimal(emp.AvailedDays).ToString("F2"),
                                AppliedLeave = "Applied : " + Convert.ToDecimal(emp.AppliedLeave).ToString("F2"),
                                CurrentYearAllocation = "Allocation : " + Convert.ToDecimal(emp.CurrentYearAllocation).ToString("F2"),
                                ClosingBalance= "Closing : "+ (Convert.ToDecimal(emp.CarryForwardOpeningBalance)+ Convert.ToDecimal(emp.BroughtForward)+ Convert.ToDecimal(emp.CurrentYearAllocation)- Convert.ToDecimal(emp.AvailedDays)).ToString("F2"),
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
        public ObservableCollection<LeaveBalanceData> LvDetails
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
