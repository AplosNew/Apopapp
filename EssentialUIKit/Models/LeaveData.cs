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
    public class LeaveVM
    {
        #region New Fields
        public string UserId { get; set; }
        public string PlantId { get; set; }
        public string GroupID { get; set; }
        public string CompanyId { get; set; }

        #endregion
        public bool isNoBenefit { get; set; }
        public bool CheckBoxSelect { get; set; }
        public string EmployeeID { get; set; }
        public string LvTrnMsID { get; set; }
        public string EmployeeCode { get; set; }
        public string BudgetCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmpType { get; set; }
        public string NationalID { get; set; }
        public string GivenDesignation { get; set; }
        public string Entity { get; set; }
        public string DOJ { get; set; }
        public string LeaveName { get; set; }
        public string LeaveDescription { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string LeaveDays { get; set; }
        public string Reason { get; set; }
        public string ComAssignLvSystemID { get; set; }
        public string LTSystemID { get; set; }
        public string LvTransSystemID { get; set; }
        public string CalanderYearID { get; set; }
        public bool MPolicyId { get; set; }
    }

}
