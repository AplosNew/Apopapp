using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
  public class FarmingModel
    {
        public string Id { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string ValidationDate { get; set; }
        public string LocationId { get; set; }
        public string Location { get; set; }
        public string ICSMaster { get; set; }
        public string FarmerName { get; set; }
        public string FarmerId { get; set; }
        public string CropPlanningName { get; set; }
        public string CropPlanningId { get; set; }
        public string CustomerId { get; set; }
        public string Customer { get; set; }
        public string IsConfirmed { get; set; }
        public string IsApproved { get; set; }
        public string IsPayment { get; set; }
        public string IsVoucher { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        
    }

  public class FarmingChildModel
    {
        public string Id { get; set; }
        public string PurchaseBookingSodaMasterId { get; set; }
        public string CropPlanningChildId { get; set; }
        public string Quantity { get; set; }
        public string Rate { get; set; }
        public string Remarks { get; set; }
        public string TargetRate { get; set; }
        public string ConfirmationQuantity { get; set; }
        public string ConfirmationRate { get; set; }
        public string ApprovedQuantity { get; set; }
        public string ApprovedRate { get; set; }
        public string PaymentQuantity { get; set; }
        public string PaymentRate { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }      
      
    }

}
