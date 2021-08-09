using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class ItemScanData
    {
        public string AddedBy { get; set; }
        public string Id { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string PurposeId { get; set; }
        public string Remarks { get; set; }
        public string WorkDate { get; set; }
        public string Time { get; set; }
        public string Grade { get; set; }
        public string LocMasterId { get; set; }
       public string ShiftId { get; set; }
    }

    public class ItemScanChildData
    {
        public string AddedBy { get; set; }
        public string Id { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string ProductCode { get; set; }
        public string POId { get; set; }
        public string NetWeight { get; set; }
        public string GWeight { get; set; }
        public string LotNo { get; set; }
        public string LocMasterId { get; set; }
        public string Cones { get; set; }
        public string Shade { get; set; }
        public string RefNo { get; set; }
        public string PackedBy { get; set; }
        public string Booked { get; set; }
        public string PackingId { get; set; }
        public string IsDespatch { get; set; }
    }

    public class ScanInfo
    {
        private string prodcode;
        private string po;
        private string lot;
        private string refno;
  
            public string ProductCode
            {
                get { return prodcode; }
                set { this.prodcode = value; }
            }

            public string PO
            {
                get { return po; }
                set { this.po = value; }
            }

            public string LOTNO
            {
                get { return lot; }
                set { this.lot = value; }
            }

            public string RefNo
            {
                get { return this.refno; }
                set { this.refno = value; }
            }

            public ScanInfo(string prodcode,string po,string lot,string refno)
            {
                this.ProductCode = prodcode;
                this.PO = po;
                this.LOTNO = lot;
                this.RefNo = refno;
       
            }
         
    }

    public class EmpOTInfo
    {
        private string empcode;
       
        public string EmpCode
        {
            get { return empcode; }
            set { this.empcode = value; }
        }

        private string name;

        public string Name
        {
            get { return name; }
            set { this.name = value; }
        }


        public EmpOTInfo(string empcode,string name)
        {
            this.EmpCode = empcode;
            this.Name = name;
        }

    }

}
