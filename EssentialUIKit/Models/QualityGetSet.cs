using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    class QualityGetSet
    {
    }

    public class QualityGenaralIssue
    {

        public string Id { get; set; }
        public string IssueNameId { get; set; }
        public string RepeatEntry { get; set; }
        public string QualityIssueDate { get; set; }
        public string QualityIssueTime { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string IssueId { get; set; }
        public string DefineIssueId { get; set; }
        public string QGIssue { get; set; }
        public string PositionEmployee { get; set; }
        public string QGIEmployeeId { get; set; }
        public string QGIEmployee { get; set; }

    }

    public class QualityPOIssue
    {

        public string PODate { get; set; }
        public string QPDate { get; set; }
        public string Id { get; set; }
        public string QPId { get; set; }
        public string POId { get; set; }
        public string IssueId { get; set; }
        public string QPIssue { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string DependentOn { get; set; }
        public string Legdays { get; set; }
        public string RepeatEntry { get; set; }
        public string Date { get; set; }
        public string QualityPlanDate { get; set; }
        public string Remarks { get; set; }
        public string LotNumber { get; set; }
        public string Customer { get; set; }
        public string POStatus { get; set; }
        public string QPEmployeeId { get; set; }
        public string QPEmployee { get; set; }

    }

    public class ListViewItem
    {
        public string Id { get; set; }
        public string IssueNameId { get; set; }
        public string RepeatEntry { get; set; }
        public string QualityIssueDate { get; set; }
        public string QualityIssueTime { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string IssueId { get; set; }
        public string DefineIssueId { get; set; }
        public string QGIssue { get; set; }
        public string PositionEmployee { get; set; }
        public string QGIEmployeeId { get; set; }
        public string QGIEmployee { get; set; }

    }

    public class Field1
    {
        public string Entity { get; set; }
    }
    public class Field2
    {
        public string Process { get; set; }
    }
    public class Field3
    {
        public string QGIssue { get; set; }
    }
    public class Field4
    {
        public string QGIEmployee { get; set; }
    }

    

    public class POListViewItem
    {
        public string PODate { get; set; }
        public string QPDate { get; set; }
        public string Id { get; set; }
        public string QPId { get; set; }
        public string POId { get; set; }
        public string IssueId { get; set; }
        public string QPIssue { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string DependentOn { get; set; }
        public string Legdays { get; set; }
        public string RepeatEntry { get; set; }
        public string Date { get; set; }
        public string QualityPlanDate { get; set; }
        public string Remarks { get; set; }
        public string LotNumber { get; set; }
        public string Customer { get; set; }
        public string POStatus { get; set; }
        public string QPEmployeeId { get; set; }
        public string QPEmployee { get; set; }

    }

    public class POField1
    {
        public string Entity { get; set; }
    }
    public class POField2
    {
        public string Process { get; set; }
    }
    public class POField3
    {
        public string QPIssue { get; set; }
    }
    public class POField4
    {
        public string QPEmployee { get; set; }
    }

    public class POField5
    {
        public string POId { get; set; }
    }

    public class QualityHeader
    {
        public string Id { get; set; }
        public string PlantId { get; set; }
        public string EntityId { get; set; }
        public string ProcessId { get; set; }
        public string ProductionDate { get; set; }
        public string ProductionShiftId { get; set; }
        public string ProductionOrderId { get; set; }
        public string IssueId { get; set; }
        public string PeriodId { get; set; }
        public string ProductionInchargeId { get; set; }
        public string LotNumber { get; set; }
        public string Remarks { get; set; }
        public string MasterOrderItemId { get; set; }
        public string SalesOrderId { get; set; }
        public string QualityPlanId { get; set; }
        public string PlanType { get; set; }
        public string WorkCenterId { get; set; }
        public string RepeatEntry { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }

    public class QualityChild
    {
        public string Id { get; set; }
        public string ItemId { get; set; }
        public string SNO { get; set; }
        public string ItemName { get; set; }
        public string UOMId { get; set; }
        public string UOM { get; set; }
        public string Value { get; set; }
        public string GradeId { get; set; }
        public string MaxValue { get; set; }
        public string MinValue { get; set; }
        public string Remarks { get; set; }
        public string ActionToBeTaken { get; set; }
        public string WorkCenterId { get; set; }
        public string ResponsiblePerson { get; set; }
        public string Checkpoints { get; set; }
        public string QCId { get; set; }
        public string Repeat { get; set; }
        public string IsWorkCenter { get; set; }

    }
}
