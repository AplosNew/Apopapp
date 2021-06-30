using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class OrderData
    {
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string Id { get; set; }
        public string ControlTypeId { get; set; }
        public string SalesOrderId { get; set; }
        public string ProductionOrderId { get; set; }
        public string CriticalityLevel { get; set; }
        public string Status { get; set; }

    }

   public class OrderRemarks
    {
        public string Id { get; set; }
        public string OrderControlId { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }

    }
    
   public class OrderControlStatus
    {
        public string Id { get; set; }
        public string ControlType { get; set; }
        public string Form { get; set; }

    }
}
