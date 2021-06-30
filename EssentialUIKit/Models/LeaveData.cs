using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class LeaveData
    {
        public string SystemID { get; set; }
        public string FromDate { get; set; }
        public string EmailId { get; set; }
        public string ToDate { get; set; }
        public string LTSystemID { get; set; }
        public string EmpSystemID { get; set; }
        public string PlantID { get; set; }
        public string EmpName { get; set; }
        public string GroupID { get; set; }
        public string IsApproved { get; set; }
        public decimal LeaveDays { get; set; }
        public string LvReason { get; set; }

        public string AddedBy { get; set; }
        public string DateAdded { get; set; }
        public string AppliedDate { get; set; }
        public string ApprovedBy { get; set; }
        public DateTime? ApprovedDate { get; set; }
        public DateTime? CancelationDate { get; set; }
        public DateTime? ExpectedDelivaryDate { get; set; }
        public DateTime? FirstApprovingDate { get; set; }

        public string CompanyId { get; set; }
        public string IsPostApplied { get; set; }
        public string IsAdminApproved { get; set; }
        public string CancelationReason { get; set; }
        public string AppliedBy { get; set; }
        public string LeaveDay { get; set; }
        public string LeaveStatus { get; set; }
        public string LeaveDayType { get; set; }
        public string IsCancel { get; set; }
        public string ExceptionLeave { get; set; }
        public string ApprovalPerson { get; set; }
        public string MaternityLeavePolicyId { get; set; }
        public decimal BabyNo { get; set; }
        public string FirstApprovingAuthority { get; set; }
        public string FirstApprovingStatus { get; set; }

        // Extra Field for get method 
        public string RespersonId { get;set;}
        public string ResPersonName { get; set; }
     }
}
