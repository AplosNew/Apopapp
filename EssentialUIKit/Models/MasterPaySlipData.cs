using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{   
    // PaySlip Models
    public class EarningHead
    {
        public string Text { get; set; }
        public double Value { get; set; }
    }
    public class ActEarningHead
    {
        public string Text { get; set; }
        public double Value { get; set; }
    }

    public class ActDeductionHead
    {
        public string Text { get; set; }
        public double Value { get; set; }
    }
    public class DeductionHead
    {
        public string Text { get; set; }
        public double Value { get; set; }
    }
    public class MasterPaySlipData
    {
        public List<ActEarningHead> actearning = new List<ActEarningHead>();
        public List<EarningHead> earning = new List<EarningHead>();

        public List<ActDeductionHead> actdeduction = new List<ActDeductionHead>();
        public List<DeductionHead> deduction = new List<DeductionHead>();
        public List<LeaveMaster> Lvx = new List<LeaveMaster>();
        public string TotalPresent { get; set; }
        public string TotalAbsent { get; set; }
        public double PayDay { get; set; }
        public string TotalWeekOff { get; set; }
        public string TotalHoliDay { get; set; }
        public string TotalLv { get; set; }
        public double LWP { get; set; }
        public double TotalDeduction { get; set; }
        public double TotalEarning { get; set; }
        public double NetPay { get; set; }
        public string EmployeeStatus { get; set; }
        public string EmployeeCode { get; set; }
        public string DOJ { get; set; }
        public string DOB { get; set; }
    }
    public class LeaveMaster
    {
        public string Text { get; set; }
        public double Value { get; set; }
    }
    public class DataGridBasic
    {
        private string info;
        private string value;
        private string salary;
        private string val;

        public string Info
        {
            get { return info; }
            set { this.info = value; }
        }
        public string Value
        {
            get { return value; }
            set { this.value = value; }
        }
       
        public string Salary
        {
            get { return salary; }
            set { this.salary = value; }
        }
        public string Val
        {
            get { return val; }
            set { this.val = value; }
        }



        public DataGridBasic(string info, string value, string salary, string val)
        {
            this.Info = info;
            this.Value = value;
            this.Salary = salary;
            this.Val = val;

        }

    }
    public class DataGridLeave
    {
        
        private string workday;
        private string workval;

        public string WorkDays
        {
            get { return workday; }
            set { this.workday = value; }
        }

        public string WorkValue
        {
            get { return workval; }
            set { this.workval = value; }
        }


        public DataGridLeave(string workday,string workval)
        {
            this.WorkDays = workday;
            this.WorkValue = workval;

        }

    }

    public class DataGridLeaveMaster
    {

        private string lv;
        private string Val;

        public string Leave
        {
            get { return lv; }
            set { this.lv = value; }
        }

        public string Value
        {
            get { return Val; }
            set { this.Val = value; }
        }


        public DataGridLeaveMaster(string lv, string Val)
        {
            this.Leave = lv;
            this.Value = Val;

        }

    }
    public class DataGridEarning
    {
        private string earnedh;
        private double actval;
        private double payval;
       
        public string EarnedHead
        {
            get { return earnedh; }
            set { this.earnedh = value; }
        }

        public double ActualValue
        {
            get { return actval; }
            set { this.actval = value; }
        }

        public double PayValue
        {
            get { return payval; }
            set { this.payval = value; }
        }
       

        public DataGridEarning(string earnedh, double actval, double payval)
        {
            this.EarnedHead = earnedh;
            this.ActualValue = actval;
            this.PayValue = payval;
           
        }

    }
    public class DataGridDeduction
    {
        private string dedh;
        private double actval;
        private double payval;

        public string DeductedHead
        {
            get { return dedh; }
            set { this.dedh = value; }
        }

        public double ActualValue
        {
            get { return actval; }
            set { this.actval = value; }
        }

        public double PayValue
        {
            get { return payval; }
            set { this.payval = value; }
        }


        public DataGridDeduction(string dedh, double actval, double payval)
        {
            this.DeductedHead = dedh;
            this.ActualValue = actval;
            this.PayValue = payval;

        }

    }

    /// Leave Approval Models

    public class DataGridLeaveApproval
    {
        #region Variables
        private string empcode;
        private string name;
        private string dojchild;
        private string desgn;
        private string leave;
        private string fmDate; 
        private string tdate;
        private string ldays;
        private string entity;
        private string empid;
        private string LvtrnsId;
        private string plant;
        private string company;
        private string calndid;
        private string Ltsystemid;
        private bool ischeck;
        #endregion

        #region Objects
        public bool IsCheck
        {
            get { return ischeck; }
            set { this.ischeck = value; }
        }
        public string EmployeeCode
        {
            get { return empcode; }
            set { this.empcode = value; }
        }

        public string Name
        {
            get { return name; }
            set { this.name = value; }
        }

        public string DOJ
        {
            get { return dojchild; }
            set { this.dojchild = value; }
        }

        public string Designation
        {
            get { return desgn; }
            set { this.desgn = value; }
        }
        public string Leave
        {
            get { return leave; }
            set { this.leave = value; }
        }
        public string LTSystemId
        {
            get { return Ltsystemid; }
            set { this.Ltsystemid = value; }
        }
        public string CalanderYearID
        {
            get { return calndid; }
            set { this.calndid = value; }
        }

        public string FromDate
        {
            get { return fmDate; }
            set { this.fmDate = value; }
        }

        public string ToDate
        {
            get { return tdate; }
            set { this.tdate = value; }
        }

        public string LeaveDays
        {
            get { return ldays; }
            set { this.ldays = value; }
        }

        public string Entity
        {
            get { return entity; }
            set { this.entity = value; }
        }

        public string EmployeeId
        {
            get { return empid; }
            set { this.empid = value; }
        }
        public string LvTransactionId
        {
            get { return LvtrnsId; }
            set { this.LvtrnsId = value; }
        }

        public string EmpPlant
        {
            get { return plant; }
            set { this.plant = value; }
        }
        public string EmpCompany
        {
            get { return company; }
            set { this.company = value; }
        }

        #endregion

        #region Constructor
        public DataGridLeaveApproval(string empcode, string name, string dojchild,string desgn,string leave,string fmDate,string tdate,string ldays,string entity,string empid,string LvtrnsId,string plant,string company,string calndid,string Ltsystemid,bool ischeck)
        {
            this.EmployeeCode = empcode;
            this.Name = name;
            this.DOJ = dojchild;
            this.Designation = desgn;
            this.Leave = leave;
            this.FromDate = fmDate;
            this.ToDate = tdate;
            this.LeaveDays = ldays;
            this.Entity = entity;
            this.EmployeeId = empid;
            this.LvTransactionId = LvtrnsId;
            this.EmpPlant = plant;
            this.EmpCompany = company;
            this.LTSystemId = Ltsystemid;
            this.CalanderYearID = calndid;
            this.IsCheck = ischeck;
        }
        #endregion
    }


}
