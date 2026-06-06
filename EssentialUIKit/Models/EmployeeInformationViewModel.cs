using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{   
    public class EmployeeInformationViewModel
    {
        public string SystemId { get; set; }
        public string LegalDesignationId { get; set; }
        public string LegalDesignation { get; set; }
        public string prevdesgnId { get; set; }
        public string EmploymentType { get; set; }
        public string Department { get; set; }
        public string PositionName { get; set; }
        public string Designation { get; set; }
        public string GivenDesignationId { get; set; }
        public string LineId { get; set; }
        public string AddedFromIP { get; set; }
        public string EmployeeGroupSystemID { get; set; }
        public string UnitId { get; set; }
        public string PositionID { get; set; }
        public string DepartmentId { get; set; }
        public string BudgetCode { get; set; }
        public string BudgetId { get; set; }
        public string SubSectionId { get; set; }
        public string SubSection { get; set; }
        public string Section { get; set; }
        public string DivisionId { get; set; }
        public string prevbudgetCode { get; set; }
        public string SubDivisionId { get; set; }
        public string SectionId { get; set; }
        public string AddedBy { get; set; }
        public string DesignationGroupId { get; set; }
        public DateTime DateAdded { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DateUpdated { get; set; }
        public string DesignationSystemID { get; set; }
        public string DesignationId { get; set; }
        public string Line { get; set; }
        public string ShiftDefination { get; set; }

    }


    public class Updatebudgetcode
    {
        public string EmpSystemID { get; set; }
        public string BudgetId { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? DateUpdated { get; set; }

    }

    public class TempBudgetCode
    {
        public string Id { get; set; }
        public string EmpSystemId { get; set; }
        public string ExistingBudgetId { get; set; }
        public string NewBudgetId { get; set; }
        public string WorkDate { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
    }

}
