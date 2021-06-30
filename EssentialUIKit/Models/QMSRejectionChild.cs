using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class QMSRejectionChild
    {
        public string Id { get; set; }
        public string QMSRejectionMasterId { get; set; }
        public string StockKeepingUnitId { get; set; }
        public string QMSDefectMasterId { get; set; }
        public string GradeMasterId { get; set; }

        public string NoOfPics { get; set; }
        public string RepairablePics { get; set; }


        public string AddedBy { get; set; }
        
        public string AddedDate { get; set; }
        
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }

    }
}
