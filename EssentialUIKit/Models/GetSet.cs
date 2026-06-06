using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    class GetSet
    {
    }

    public class ROCode
    {
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public string ROCodes { get; set; } = "";
    }

    public class Incedent
    {
        public string Id { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string EmployeeId { get; set; }
        public string BudgetCode { get; set; }
        public string RONameId { get; set; }
        public string IncedentCategoryId { get; set; }
        public string IncedentItemTitle { get; set; }
        public string IncedentDetail { get; set; }
        public string IncedentType { get; set; }
        public string CriticalityLevel { get; set; }
        public string ActionTaken { get; set; }
        public string StoryPoints { get; set; }
        public string FollowUpApplicable { get; set; }
        public string FollowUpDays { get; set; }
        public string FollowUpById { get; set; }
        public string IssueInchargeId { get; set; }
        public string FinalStatus { get; set; }
        public string Remarks { get; set; }
        public string FileName { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }

    public class AccountBalence
    {
        public string Id { get; set; }
        public string BankMasterId { get; set; }
        public string ClosingDate { get; set; }
        public string ClosingBalence { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }
    public class GatePassCheckApprove
    {
        public string Id { get; set; }
        public string VechileNo { get; set; }
        public string ByWhomId { get; set; }
        public string MobileNo { get; set; }
        public string SecurityInChargeId { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string CheckById { get; set; }
        public string ApproveById { get; set; }
        public string UserRef { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Remark { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string ApprovedReason { get; set; }
        public string ApprovedStatus { get; set; }
        public string CheckedStatus { get; set; }
        public string CheckedReason { get; set; }
        public string IsDispatchConfirmation { get; set; }
        public string DispatchConfirmationBy { get; set; }
        public string DispatchConfirmationDate { get; set; }
        public string ByWhom { get; set; }
        public string SecurityInCharge { get; set; }
        public string ResponsiblePerson { get; set; }
        public string CheckBy { get; set; }
        public string ApproveBy { get; set; }
    }
    public class InvoiceDataEntry
    {
        public string Id { get; set; }
        public string SalesId { get; set; }
        public string Status { get; set; }
        public string ActionToBeTakenId { get; set; }
        public string Remarks { get; set; }
        public string Date { get; set; }
        public string CloseStatus { get; set; }
        public string CloseRemarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }

    }
    public class UtilityMasterGet
    {
        public string Id { get; set; }
        public string Date { get; set; }
        public string UtilityMasterId { get; set; }
        public string Reading { get; set; }
        public string Quantity { get; set; }
        public string LastReading { get; set; }
        public string LastReadingDate { get; set; }
        public string LastReadingTime { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string MultiplyingFactor { get; set; }
        public string UtilityMaster { get; set; }
        public string UoMId { get; set; }
        public string IsMobileEntry { get; set; }
        public string InputSourceId { get; set; }

    }
    public class QualityActionUpdateNew
    {
        public string SNO { get; set; }
        public string ActionTaken { get; set; }
        public string ActionById { get; set; }
        public string ParameterId { get; set; }
        public string ReasonName { get; set; }
        public string Id { get; set; }
        public string UpdatedBy { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
    }
    public class InvoiceRemarksDataInvoice
    {

        public string InvoiceRemarksId { get; set; }
        public string Status { get; set; }
        public string ActionToBeTakenId { get; set; }
        public string ActionToBeTakenByName { get; set; }
        public string CloseStatus { get; set; }
        public string AddedBy { get; set; }
        public string CloseRemarks { get; set; }
        public string Remarks { get; set; }
        public string InvoiceRemarksADDDT { get; set; }
        public string UpdatedBy { get; set; }
        public string InvoiceRemarksUPPDT { get; set; }
        public string InvoiceNo { get; set; }
        public string Customer { get; set; }
        public string ResponsiblePerson { get; set; }
        public string CustomerType { get; set; }
        public string InvoiceDate { get; set; }
        public string ShipmentDate { get; set; }
        public string DocReceivedate { get; set; }
        public string DocSubDate { get; set; }
        public string DocAccpDate { get; set; }
        public string PayAdbisNo { get; set; }
        public string PayResDate { get; set; }
        public string InvoiceAmount { get; set; }

    }

    public class InvoiceDataGetset
    {
        public string InvoiceNo { get; set; }
        public string Customer { get; set; }
        public string ResponsiblePerson { get; set; }
        public string CustomerType { get; set; }
        public string InvoiceDate { get; set; }
        public string ShipmentDate { get; set; }
        public string DocReceivedate { get; set; }
        public string DocSubDate { get; set; }
        public string DocAccpDate { get; set; }
        public string PayAdbisNo { get; set; }
        public string PayResDate { get; set; }
        public string InvoiceAmount { get; set; }

    }
    public class QualityControll
    {
        public string HeaderId { get; set; }
        public string Date { get; set; }
        public string PendingTime { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string IssueId { get; set; }
        public string Issue { get; set; }
        public string CheckedById { get; set; }
        public string CheckedBy { get; set; }
        public string PONo { get; set; }
        public string LotNumber { get; set; }
        public string Article { get; set; }
        public string POStatus { get; set; }

    }
    public class QualityControllUpdate
    {
        public string ParameterId { get; set; }
        public string Parameter { get; set; }
        public string Status { get; set; }
        public string UOM { get; set; }
        public string Value { get; set; }
        public string Max { get; set; }
        public string Min { get; set; }
        public string WorkCenter { get; set; }
        public string GradeName { get; set; }
        public string ActionToBeTakenName { get; set; }
        public string ResponsiblePerson { get; set; }
        public string Remarks { get; set; }
        public string ItemId { get; set; }
        public string AddedDate { get; set; }
        public string AddedTime { get; set; }
    }
    public class PaymentStatus
    {
        public string NoOfInvoice { get; set; }
        public string isSelected { get; set; }
        public string PartyNature { get; set; }
        public string PartyGroup { get; set; }
        public string PartyCategory { get; set; }
        public string PartySubCategory { get; set; }
        public string ResponsiblePerson { get; set; }
        public string PartyId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string CurrencyCode { get; set; }
        public string GrossSales { get; set; }
        public string Receipts { get; set; }
        public string BooksAdvance { get; set; }
        public string DebitNote { get; set; }
        public string CreditNote { get; set; }
        public string Balance { get; set; }
        public string NetBalance { get; set; }
        public string ActualBalance { get; set; }
        public string LedgerBalanceAmount { get; set; }
        public string WriteOffPendingPost { get; set; }
        public string BooksGrossSales { get; set; }
        public string BooksReceipts { get; set; }
        public string BooksBalance { get; set; }
        public string OverDueMoreThan30 { get; set; }
        public string OverDueMoreThan15 { get; set; }
        public string OverDueLessThan15 { get; set; }
        public string TodayBalance { get; set; }
        public string OneToSevenBalance { get; set; }
        public string EightToThirtyBalance { get; set; }
        public string ThirtyToSixtyBalance { get; set; }
        public string Onword60 { get; set; }
        public string IsVendor { get; set; }

    }
    public class INvoiceWiseAccount
    {
        public string PartyNature { get; set; }
        public string PartyGroup { get; set; }
        public string PartyCategory { get; set; }
        public string PartySubCategory { get; set; }
        public string ResponsiblePerson { get; set; }
        public string Entity { get; set; }
        public string PartyType { get; set; }
        public string PartyId { get; set; }
        public string PartyPlantId { get; set; }
        public string PartyCode { get; set; }
        public string PartyName { get; set; }
        public string PartyPlantName { get; set; }
        public string VoucherNo { get; set; }
        public string PostingDate { get; set; }
        public string InvoiceNo { get; set; }
        public string DocDate { get; set; }
        public string SortDocDate { get; set; }
        public string CurrencyCode { get; set; }
        public string BaseNoOfDays { get; set; }
        public string BaseOnDueDate { get; set; }
        public string ActualDueDate { get; set; }
        public string Days { get; set; }
        public string AgingInvoice { get; set; }
        public string AgingSorting { get; set; }
        public string GrossSales { get; set; }
        public string DebitNoteAmount { get; set; }
        public string TaxAmount { get; set; }
        public string TrnReceipt { get; set; }
        public string TrnBalance { get; set; }
        public string BooksGrossSales { get; set; }
        public string BooksDebitNoteAmount { get; set; }
        public string BooksTaxAmount { get; set; }
        public string BooksReceipt { get; set; }
        public string BooksBalance { get; set; }
        public string INVS { get; set; }
        public string AddRemarks { get; set; }
        public string Resp { get; set; }
        public string CustomerType { get; set; }

    }
    public class QualityActionUpdateChild
    {
        public string Id { get; set; }
        public string SNO { get; set; }
        public string ReasonId { get; set; }
        public string ActionTaken { get; set; }
        public string ActionById { get; set; }
        public string Remarks { get; set; }
        public string ParameterId { get; set; }
        public string ReasonName { get; set; }
        public string ConfirmRemarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
        public string ActionBy { get; set; }
        public string Saved { get; set; }
    }
    public class QualityConfirmssControllMaster
    {
        public string PID { get; set; }
        public string Status { get; set; }
        public string ConfirmBy { get; set; }
        public string ConfirmationRemarks { get; set; }

    }

    public class AdavnceDetailGetSet
    {
        public string Paydays { get; set; }
        public string Gross { get; set; }
        public string TotalAdvance { get; set; }
        public string MonthDeduction { get; set; }
        public string AllowedAdvance { get; set; }
    }

    public class OederControllGetSet
    {
        public string PlantId { get; set; }
        public string Plant { get; set; }
        public string MasterOrderEntityId { get; set; }
        public string MasterOrderEntity { get; set; }
        public string ProductionOrderEntityId { get; set; }
        public string ProductionOrderEntity { get; set; }
        public string Customer { get; set; }
        public string Remarks { get; set; }
        public string Buyer { get; set; }
        public string Season { get; set; }
        public string TotalPlanQty { get; set; }
        public string ProducedQty { get; set; }
        public string RemainingPlanQuantity { get; set; }
        public string BuyerDepartment { get; set; }
        public string BuyerDivision { get; set; }
        public string ResponsiblePerson { get; set; }
        public string MasterOrderNo { get; set; }
        public string MasterOrderQty { get; set; }
        public string MasterOrderCreationDate { get; set; }
        public string OrderCategory { get; set; }
        public string OrderStatus { get; set; }
        public string BuyerOrderNo { get; set; }
        public string OwnOrderNo { get; set; }
        public string LineItemId { get; set; }
        public string BuyerReferenceNo { get; set; }
        public string ProductionGrouping { get; set; }
        public string MasterOrderItemCreationDate { get; set; }
        public string Material { get; set; }
        public string Article { get; set; }
        public string ProductCategory { get; set; }
        public string Product { get; set; }
        public string ItemQty { get; set; }
        public string UOM { get; set; }
        public string ProductLibrayId { get; set; }
        public string ProductCode { get; set; }
        public string OrderRemarks { get; set; }
        public string OrderControlStatus { get; set; }
        public string CriticalityLevel { get; set; }
        public string MainRMInhouseRemarks { get; set; }
        public string MainRMInhouseStatus { get; set; }
        public string OtherRMInhouseRemarks { get; set; }
        public string OtherRMInhouseStatus { get; set; }
        public string InputRemarks { get; set; }
        public string InputStatus { get; set; }
        public string SalesOrderId { get; set; }
        public string DestinationId { get; set; }
        public string Destination { get; set; }
        public string ShipmentModeId { get; set; }
        public string ShipMode { get; set; }
        public string SalesOrderCategoryId { get; set; }
        public string SalesOrderCategory { get; set; }
        public string SalseOrderStatusId { get; set; }
        public string SalseOrderStatus { get; set; }
        public string SOQty { get; set; }
        public string CM { get; set; }
        public string Rate { get; set; }
        public string DeliveryDate { get; set; }
        public string CommitmentDate { get; set; }
        public string PlanExFactoryDate { get; set; }
        public string SOMainRawMaterialInhouseDate { get; set; }
        public string SOOtherRawMaterialInhouseDate { get; set; }
        public string SOLSD { get; set; }
        public string PONumber { get; set; }
        public string Description { get; set; }
        public string SalesOrderCreationDate { get; set; }
        public string ProductionOrderID { get; set; }
        public string ProductionStatus { get; set; }
        public string NoOfWorkStation { get; set; }
        public string Efficiency { get; set; }
        public string SPT { get; set; }
        public string PlanWorkingHoursPerDay { get; set; }
        public string FirstDayOutPut { get; set; }
        public string PlanTargetPerHour { get; set; }
        public string IncrementValue { get; set; }
        public string IncrementType { get; set; }
        public string DayToReachTheTarget { get; set; }
        public string ProductionPriority { get; set; }
        public string TargetPerHour { get; set; }
        public string TargetPerDay { get; set; }
        public string MinimumLineDays { get; set; }
        public string RequiredLineDays { get; set; }
        public string RequiredNoOfLines { get; set; }
        public string AllocatedLines { get; set; }
        public string ExplicitProductionQty { get; set; }
        public string PRLSD { get; set; }
        public string PRMainRawMaterialInhouseDate { get; set; }
        public string PROtherRawMaterialInhouseDate { get; set; }
        public string RunningOrderBlockSize { get; set; }
        public string SewingCompletionDate { get; set; }
        public string ActiveOrderLinePreference { get; set; }
        public string RunningOrderLinePreference { get; set; }
        public string PlannedLinePreference { get; set; }
        public string ProductionStartDate { get; set; }
        public string ProductionOrderCategory { get; set; }
        public string ShippedQty { get; set; }
        public string BalShipment { get; set; }
        public string CMValue { get; set; }
        public string OrderValue { get; set; }
        public string CustomerType { get; set; }
        public string OCId { get; set; }
        public string OCRemarks { get; set; }
        public string SchedulId { get; set; }
        public string Days { get; set; }
        public string POCompleteDate { get; set; }
        public string PlaneDate { get; set; }
        public string PlaneRemarks { get; set; }
        public string ShippingComment { get; set; }
        public string ShippingRemarks { get; set; }
        public string Colour { get; set; }

    }

    public class OrderControlRemarksGet
    {
        public string Id { get; set; }
        public string OrderControlId { get; set; }
        public string Remarks { get; set; }
        public string ActionToBeTakenId { get; set; }
        public string ActionToBeTaken { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

    }

    public class ShippingRemarksGet
    {
        public string Id { get; set; }
        public string SalesOrderId { get; set; }
        public string PlaneDeliveryDate { get; set; }
        public string PlaneRemarks { get; set; }
        public string ShippingComment { get; set; }
        public string ShippingRemarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

    }

    public class SocreationGet
    {
        public string SalesOrderNumber { get; set; }
        public string Rate { get; set; }
        public string MasterOrder { get; set; }
        public string Type { get; set; }
        public string ArticleId { get; set; }
        public string Article { get; set; }
        public string SoQty { get; set; }
        public string PONo { get; set; }
        public string LotNo { get; set; }
        public string Qty { get; set; }
        public string Remarks { get; set; }
        public string Save { get; set; }

    }

    public class PendingDispatchGet
    {
        public string Id { get; set; }
        public string SOId { get; set; }
        public string POId { get; set; }
        public string Remarks { get; set; }
        public string LOTNO { get; set; }
        public string Quantity { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

    }

    public class EmployeeFeedbackAttdn
    {
        public string Systemid { get; set; }
        public string Employeecode { get; set; }
        public string EmployeeName { get; set; }
        public string PhoneNo { get; set; }
        public string Daystatus { get; set; }
        public string Reason { get; set; }
        public string Remarks { get; set; }
    }
}
