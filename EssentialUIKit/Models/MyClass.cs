using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class MyClass
    {
        public string Value { get; set; }
        public double Balance { get; set; }
        public string OperationMasterId { get; set; }
        public string WorkDate { get; set; }
        public string MasterId { get; set; }
        public int BackDays { get; set; }
        public int FutureDays { get; set; }
        public string IsLock { get; set; }
        public string RowId { get; set; }
        public string LotNo { get; set; }
        public string Date { get; set; }
        public string IsLocked { get; set; }
        public string AvailQty { get; set; }
        public string EmpId { get; set; }
        public string PackingLineItemId { get; set; }
        public string SOId { get; set; }
        public string ItemName { get; set; }
        public string Ecode { get; set; }
        public string Status { get; set; }
        public string Category { get; set; }
        public string IsOTEntitled { get; set; }
        public decimal OTHour { get; set; }
        public string Sequence { get; set; }
        public string Timings { get; set; }
        public string PlantName { get; set; }
        public string ShiftId { get; set; }
        public string EmploymentType { get; set; }
        public string color { get; set; }
        public string EmpType { get; set; }
        public string OutTime { get; set; }
        public string SystemId { get; set; }
        public string PlanQty { get; set; }
        public string EmployeeGroupSystemID { get; set; }
        public string Name { get; set; }
        public string BudgetCodeId { get; set; }
        public string BudgetId { get; set; }
        public string PlantId { get; set; }
        public string Id { get; set; }
        public string Department { get; set; }
        public string BudgetCode { get; set; }
        public string EmployeeCode { get; set; }
        public string EmpName { get; set; }
        public string Designation { get; set; }
        public string DesignationId { get; set; }
        public string LegalDesignationId { get; set; }
        public string Text { get; set; }
        public string InTime { get; set; }
        public bool IsReceived { get; set; }
        public string Shift { get; set; }
        public string DayStatus { get; set; }
        public string UserName { get; set; }
        public string CommentText { get; set; }
        public string CreatedTime { get; set; }
        public string ProductionBookingLevel { get; set; }
        public string MaterialMasterId { get; set; }
        public string ArticleId { get; set; }
        public string SalesOrderId { get; set; }
        public string Buyer { get; set; }
        public string Time { get; set; }
        public string Message { get; set; }
        public string BuyerOrder { get; set; }
        public string OwnOrder { get; set; }
        public string BookedQty { get; set; }
        public string CartonQty { get; set; }
        public string SkillId { get; set; }
        public string EmployeeName { get; set; }
        public string ProductionOrderId { get; set; }
        public string Code { get; set; }
        public string EmployeeId { get; set; }
        public string TaskType { get; set; }
        public string NoOfTasks { get; set; }
        public string In { get; set; }
        public string Out { get; set; }
        public string Section { get; set; }
        public string SubSection { get; set; }
        public string Line { get; set; }
    }
    public class TestClass
    {
        public string Code { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }
        public string Version { get; set; }
        public string CellPhnNo { get; set; }
    }

    public class AttendanceProcessNewProcess 
    {
        public string RowId { get; set; }
        public string SystemID { get; set; }
        public string ShiftName { get; set; }
        public string AddedBy { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string DayStatusCode { get; set; } 
        public string WorkDate { get; set; } 
        public string ShiftSystemID { get; set; } 
        public string ManualShiftId { get; set; } 
        public string ShiftInTime { get; set; } 
        public string ShiftOutTime { get; set; } 
        public string ShiftDuration { get; set; }
        public string ShiftHalfDayDuration { get; set; }
        public string ShiftFullDayDuration { get; set; }
        public string ShiftHoursWithoutOT { get; set; }
        public string ShiftShortDuration { get; set; }
        public string EmployeeCategoryId { get; set; }
        public bool IsManualInTime { get; set; } 
        public bool IsManualOutTime { get; set; }
        public string ManualOt { get; set; }
        public string BudgetCode { get; set; }
        public string AddedFromIP { get; set; }
        public string PlantID { get; set; }
        public string OTHr { get; set; } = "";
        public string EmpSystemID { get; set; } 
        public bool IsOTComfirm { get; set; } = false;
        public bool IsOTEntitled { get; set; } = false;
        public string InOutParam { get; set; }
        public string ShiftId { get; set; }
        public string Lineno { get; set; }
        public string SupervisorId { get; set; }
        public string EntityId { get; set; }

    }

    public class WasteTransactionModel
    {
        public string Id { get; set; }
        public string WasteMasterId { get; set; }
        public string EntityId { get; set; }
        public string Remarks { get; set; }
        public string Quantity { get; set; }
        public string Date { get; set; }
        public string AddedBy { get; set; }
        public string AddedFromIP { get; set; }
       
    }

    public class ActiveList
    {
        public string Dated { get; set; }
        public string Counted { get; set; }
    }

    public class Default
    {
        public string Text { get; set; } = "";
        public string Value { get; set; } = "";
    }

    public class Default2
    {
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
    }

    public class Emoji
    {
        readonly int[] codes;

        public Emoji(int[] codes)
        {
            this.codes = codes;
        }

        public Emoji(int code)
        {
            codes = new int[] { code };
        }

        public override string ToString()
        {
            if (codes == null)
                return string.Empty;

            var sb = new StringBuilder(codes.Length);

            foreach (var code in codes)
                sb.Append(Char.ConvertFromUtf32(code));

            return sb.ToString();
        }
    }


    public class Default3
    {
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public string SystemId { get; set; } = "";
    }

    public class AddInfoList
    {
        public string Id { get; set; }
        public string Flag { get; set; }
        public string UserName { get; set; }
        public string CharecterType { get; set; }
        public string Value { get; set; }
        public string Remarks { get; set; }
        public string SalesId { get; set; }
        public string AdditionalInfoId { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string LineItemId { get; set; }
        public string InventoryReceiveId { get; set; }
        public string PartyId { get; set; }
        public string SalesOrderId { get; set; }
        public string CharType { get; set; }
        public string datepic { get; set; }
        public string Mandatory { get; set; }
    }

    public class SalesAddinfo
    {
        public string Id { get; set; }
        public string SalesId { get; set; }
        public string AdditionalInfoId { get; set; }
        public string Value { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string LineItemId { get; set; }
        public string InventoryReceiveId { get; set; }
        public string PartyId { get; set; }
        public string SalesOrderId { get; set; }

    }
    public class EmployeeInfo
    {
        public string SystemID { get; set; } = "";
        public string GroupID { get; set; } = "";
        public string CompanyID { get; set; } = "";
        public string PlantID { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string CardNumber { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string EmpType { get; set; } = "";
        public string EmploymentType { get; set; } = "";
        public string DOB { get; set; } = "";
        public string DOJ { get; set; } = "";
        public string DOS { get; set; } = "";
        public string EmployeeStatus { get; set; } = "";
        public string NationalID { get; set; } = "";
        public string CitizenID { get; set; } = "";
        public string PresentAddress { get; set; } = "";
        public string ParmanentAddress { get; set; } = "";
        public string PlantName { get; set; } = "";
        public string DivisionName { get; set; } = "";
        public string DepartmentName { get; set; } = "";
        public string SectionName { get; set; } = "";

        public int MinYear { get; set; } = 0;
        public int MinMonth { get; set; } = 0;

        public string SubSectionName { get; set; } = "";
        public string DesignationGroupName { get; set; } = "";
        public string DesignationName { get; set; } = "";
        public string JobLocation { get; set; } = "";
        public object EmpImage { get; set; } = null;
        public string ImageLocation { get; set; } = "";
        public string ImgType { get; set; } = "";
    }

    public class SevenDaysAttdn
    {
        public string Date { get; set; }
        public string DayStatus { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }

    }

}
