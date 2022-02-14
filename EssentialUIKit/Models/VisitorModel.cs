using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{    
    public class VisitorModel
    {
        #region Fixed Fields
        public string AddedBy { get; set; }
        public DateTime AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedFromIP { get; set; }
        #endregion

        #region Other Fields
        public string param { get; set; }
        public string Id { get; set; }
        public string CardNo { get; set; }
        public string Purpose { get; set; }
        public string Remarks { get; set; }
        public string ExpectedDate { get; set; }
        public string ExpectedTime { get; set; }
        public string InDate { get; set; }
        public string InTime { get; set; }
        public string OutDate { get; set; }
        public string OutTime { get; set; }
        public string VisitorType { get; set; }
        public string VisitorCategory { get; set; }
        public string VisitorName { get; set; }
        public string MobileNo { get; set; }
        public string ToMeet { get; set; }
        public decimal NoOfPerson { get; set; }
        public string InDone { get; set; }
        public string OutDone { get; set; }

        #endregion
    }

}
