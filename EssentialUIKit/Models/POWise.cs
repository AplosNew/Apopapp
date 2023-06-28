using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class POWise
    {
        public string ProcessIndex { get; set; }
        public string EntityId { get; set; }
        public string Entity { get; set; }
        public string CustomerId { get; set; }
        public string Customer { get; set; }
        public string Article { get; set; }
        public string SONo { get; set; }
        public string PONo { get; set; }
        public string POStatusId { get; set; }
        public string POStatus { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string SOQty { get; set; }
        public string BaseProcPlanPercentage { get; set; }
        public string ActualPlanScheduleQty { get; set; }
        public string ShouldBeBaseProcessPlannedQty { get; set; }
        public string BaseProcessProduceQty { get; set; }
        public string BaseProcessRemainingQty { get; set; }
        public string Sequence { get; set; }
        public string ProcessId { get; set; }
        public string Process { get; set; }
        public string PercentQty { get; set; }
        public string ProcessPlannedQty { get; set; }
        public string ProcProdQty { get; set; }
        public string PreProcProdQty { get; set; }
        public string WIP { get; set; }
        public string ProcBalanceToProduce { get; set; }
        public string RelayProcess { get; set; }
        public string IsBaseProcess { get; set; }
        public string ProcessLegDays { get; set; }
        public string POFirstDelivery { get; set; }
        public string POLastDelivery { get; set; }
        public string BaseProcProdStartDate { get; set; }
        public string BaseProcLatestProdDate { get; set; }
        public string BaseProcPlanStartDate { get; set; }
        public string BaseProcPlanCompletionDate { get; set; }
        public string POStartDate { get; set; }
        public string POCompletionDate { get; set; }
        public string FirstProcessActualBookDate { get; set; }
        public string POFirstProdBookDate { get; set; }
        public string POLatestProdBookDate { get; set; }
        public string ShouldBeProcessStartDate { get; set; }
        public string ShouldBeProcessEndDate { get; set; }
        public string ProcessFirstBookDate { get; set; }
        public string ProcessLatestBookDate { get; set; }
        public string ProcessStartDays { get; set; }
        public string ProcessEndDays { get; set; }
        public string ProcessPlanPercent { get; set; }
        public string ProcessStatus { get; set; }
        public string FirstProcessWC { get; set; }
        public string ProcLossPercent { get; set; }
        public string ProcLossQty { get; set; }
        public string BaseProcProdPerenct { get; set; }
        public string ProcProdPercent { get; set; }
        public string EntryCheck { get; set; }
        public string ProceessProdQtyVsSOQty { get; set; }
        public string ProcessStatusRemark { get; set; }
        public string POReviewStatus { get; set; }
        public string LotNoQty { get; set; }
        public string InputRecoveryPercentage { get; set; }
        public string ActualInputPlanPercentage { get; set; }
        public string LatestProcessProdBookDays { get; set; }
        public string ProcessReviewStatus { get; set; }
        public string ProcessBalanceProd { get; set; }
    }


    public class EmpInformation
    {
        public string SystemID { get; set; } = "";
        public string EMPCode { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        public string Section { get; set; } = "";
        public string SubSection { get; set; } = "";
        public string Designation { get; set; } = "";
        public string BudgetCode { get; set; } = "";
        public string Shift { get; set; } = "";
        public string DOJ { get; set; } = "";
        public string EmpType { get; set; } = "";
    }

}
