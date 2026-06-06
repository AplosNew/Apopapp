using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class PhysicalVerifyModel
    {
        public string AddedBy { get; set; }
        public string Id { get; set; }
        public string InOutParam { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string EmpSystemId { get; set; }
        public string OThour { get; set; }
        public string BudgetCode { get; set; }
        public string AddedFromIP { get; set; }
        public string Remarks { get; set; }
        public string WorkDate { get; set; }
        public string ShiftId { get; set; }
        public string Lineno { get; set; }
        public string SupervisorId { get; set; }
        public string EntityId { get; set; }
    }
    public class AttendanceOTModel
    {
        public string TargetOT { get; set; }
        public string PlanOT { get; set; }
        public string AllowedOTLimit { get; set; }
        public string AppliedOTLimit { get; set; }
        public string StandardOT { get; set; }
        public string AdditionalOT { get; set; }
        public string OTWeek { get; set; }
        public string OTMonth { get; set; }
        public string OTYear { get; set; }
        public string EmpSystemID { get; set; }
        public string WorkDate { get; set; }
        public string IsOTComfirm { get; set; }
        public string OTComfirmBy { get; set; }
        public string DateOTComfirm { get; set; }


    }

}
