using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using EssentialUIKit.Models;
using Flurl.Http;
using SQLite;
using Xamarin.Forms;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
    public class StatusCheckViewModel : BaseViewModel
    {
        public SQLiteConnection conn;
        string BudgetId, BaseLink, Type,FromDate,ToDate,x="",y="",z="",a="";
        private ObservableCollection<MyClass> attndinfo = new ObservableCollection<MyClass>();

        public ObservableCollection<MyClass> AttdnInfo
        {
            get
            {
                return this.attndinfo;
            }
            set
            {
                this.attndinfo = value;
                this.NotifyPropertyChanged();
            }
        }
        public StatusCheckViewModel()
        {
            conn = DependencyService.Get<Isqlite>().GetConnection();

            var valx = (from y in conn.Table<AttdnStatusModel>() select y.BudgetId).ToList();
            BudgetId = valx.SingleOrDefault();
            var value = (from y in conn.Table<AuthModel>() select y.BaseLink).ToList();
            BaseLink = value.SingleOrDefault();
            var IDx = (from y in conn.Table<AttdnStatusModel>() select y.FromDate).ToList();
            FromDate = IDx.SingleOrDefault();
            var IDz = (from y in conn.Table<AttdnStatusModel>() select y.ToDate).ToList();
            ToDate = IDz.SingleOrDefault();
            var IDy = (from y in conn.Table<AttdnStatusModel>() select y.Type).ToList();
            Type = IDy.SingleOrDefault();
            string url = "";
            if(Type== "Reporting Officer")
            {
                url =BaseLink+ "/api/EmpUtility/GetROEmp?BudgetId=" + BudgetId + "&FromDate=" + FromDate+"&ToDate="+ToDate;
            }
            else
            {
                url =BaseLink+ "/api/EmpUtility/GetPREmp?BudgetId=" + BudgetId + "&FromDate=" + FromDate+"&ToDate="+ToDate;
            }
            Function(url);
        }
        async void Function(string url)
        {
            try
            {
                var data = await url.WithHeader("Authorization", "Basic Mzg0MDA2NTk4NzFiODg5NDM1OTQ1M2YxNDViMmZjZDM6MWI3NDc5Njg1OWYxM2QxOWM2MDM1MzUzYTY3OGRmMDY=").GetJsonAsync<List<MyClass>>();
                if (data != null)
                {
                    this.AttdnInfo = new ObservableCollection<MyClass>();
                    {
                        foreach (MyClass my in data)
                        {
                            if (my.InTime != null && my.OutTime != null)
                            {
                                if (my.Category == "Late")
                                {
                                    x = "Orange";
                                }
                                else if (my.Category == "Absent")
                                {
                                    x = "Coral";
                                }
                                else if (my.Category == "Leave")
                                {
                                    x = "Yellow";
                                }
                                else
                                {
                                    x = "LightGreen";
                                }
                                this.AttdnInfo.Add(new MyClass()
                                {
                                    EmployeeCode = "Code: " + my.EmployeeCode,
                                    Ecode = my.EmployeeCode,
                                    EmpId = my.EmpId,
                                    EmployeeName = my.EmployeeName,
                                    DayStatus = "Status: " + my.DayStatus,
                                    Category = my.Category,
                                    Shift = my.Shift,
                                    Status = my.DayStatus,
                                    ShiftId = my.ShiftId,
                                    Date = "WorkDate: "+my.WorkDate,
                                    Department = "Department: " + my.Department,
                                    InTime = "InTime: " + my.InTime.Split(' ')[1],
                                    OutTime = "OutTime: " + my.OutTime.Split(' ')[1],
                                    In = my.InTime,
                                    Out = my.OutTime,
                                    color = x
                                });
                            }
                            else if (my.InTime != null && my.OutTime == null)
                            {
                                if (my.Category == "Late")
                                {
                                    y = "Orange";
                                }
                                else if (my.Category == "Absent")
                                {
                                    y = "Coral";
                                }
                                else if (my.Category == "Leave")
                                {
                                    y = "Yellow";
                                }
                                else
                                {
                                    y = "LightGreen";
                                }
                                this.AttdnInfo.Add(new MyClass()
                                {
                                    EmployeeCode = "Code: " + my.EmployeeCode,
                                    Ecode = my.EmployeeCode,
                                    EmpId = my.EmpId,
                                    EmployeeName = my.EmployeeName,
                                    DayStatus = "Status: " + my.DayStatus,
                                    Shift = my.Shift,
                                    Date = "WorkDate: " + my.WorkDate,
                                    Status = my.DayStatus,
                                    ShiftId = my.ShiftId,
                                    Category = my.Category,
                                    Department = "Department: " + my.Department,
                                    InTime = "InTime: " + my.InTime.Split(' ')[1] + " " + my.InTime.Split(' ')[2],
                                    OutTime = "OutTime: " + my.OutTime,
                                    In = my.InTime,
                                    Out = my.OutTime,
                                    color = y,
                                });
                            }
                            else if (my.OutTime != null && my.InTime == null)
                            {
                                if (my.Category == "Late")
                                {
                                    z = "Orange";
                                }
                                else if (my.Category == "Absent")
                                {
                                    z = "Coral";
                                }
                                else if (my.Category == "Leave")
                                {
                                    z = "Yellow";
                                }
                                else
                                {
                                    z = "LightGreen";
                                }
                                this.AttdnInfo.Add(new MyClass()
                                {
                                    EmployeeCode = "Code: " + my.EmployeeCode,
                                    Ecode = my.EmployeeCode,
                                    EmpId = my.EmpId,
                                    Date = "WorkDate: " + my.WorkDate,
                                    EmployeeName = my.EmployeeName,
                                    DayStatus = "Status: " + my.DayStatus,
                                    Shift = my.Shift,
                                    ShiftId = my.ShiftId,
                                    Status = my.DayStatus,
                                    Category = my.Category,
                                    Department = "Department: " + my.Department,
                                    OutTime = "OutTime: " + my.OutTime.Split(' ')[1] + " " + my.OutTime.Split(' ')[2],
                                    InTime = "InTime: " + my.InTime,
                                    In = my.InTime,
                                    Out = my.OutTime,
                                    color = z,
                                });
                            }
                            else
                            {
                                if (my.Category == "Late")
                                {
                                    a = "Orange";
                                }
                                else if (my.Category == "Absent")
                                {
                                    a = "Coral";
                                }
                                else if (my.Category == "Leave")
                                {
                                    a = "Yellow";
                                }
                                else
                                {
                                    a = "LightGreen";
                                }
                                this.AttdnInfo.Add(new MyClass()
                                {
                                    EmployeeCode = "Code: " + my.EmployeeCode,
                                    Ecode = my.EmployeeCode,
                                    EmpId = my.EmpId,
                                    EmployeeName = my.EmployeeName,
                                    DayStatus = "Status: " + my.DayStatus,
                                    Status = my.DayStatus,
                                    ShiftId = my.ShiftId,
                                    Date = "WorkDate: " + my.WorkDate,
                                    Shift = my.Shift,
                                    Category = my.Category,
                                    Department = "Department: " + my.Department,
                                    OutTime = "OutTime: " + my.OutTime,
                                    InTime = "InTime: " + my.InTime,
                                    In = my.InTime,
                                    Out = my.OutTime,
                                    color = a,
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
    }
}
