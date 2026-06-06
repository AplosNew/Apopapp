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
        public string ReturnNetWeight { get; set; }


    }

    #region Aman Sales Return
    public class ItemScanChildSalesReturn
    {
        public string AddedBy { get; set; }
        public string Id { get; set; }
        public DateTime AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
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
        public string IsDespatch { get; set; }
        public string PackingId { get; set; }
        public string SalesReturnId { get; set; }
        public string ReturnNetWeight { get; set; }
    }


    public class ScanInfoSalesReturn
    {
        private string prodcode;
        private string po;
        private string lot;
        private string refno;
        private string netweight;
        private string groundweight;
        private string packetby;
        private string update;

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

        public string NetWeight
        {
            get { return this.netweight; }
            set { this.netweight = value; }
        }
        public string GroundWeight
        {
            get { return this.groundweight; }
            set { this.groundweight = value; }
        }
        public string PacketBy
        {
            get { return this.packetby; }
            set { this.packetby = value; }
        }
        public string Update
        {
            get { return this.update; }
            set { this.update = "OK"; }
        }

        public ScanInfoSalesReturn(string prodcode, string po, string lot, string refno, string netweight, string groundweight, string packetby, string update)
        {
            this.ProductCode = prodcode;
            this.PO = po;
            this.LOTNO = lot;
            this.RefNo = refno;
            this.NetWeight = netweight;
            this.GroundWeight = groundweight;
            this.PacketBy = packetby;
            this.Update = update;

        }

    }


    public class SalesAdditionalinfo
    {
        private string Id;
        private string SalesId;
        private string AdditionalInfoId;
        private string Remarks;
        private string Value;
        private string LineItemId;
        private string InventoryReceiveId;
        private string PartyId;
        private string SalesOrderId;

        public string ID
        {
            get { return Id; }
            set { this.Id = value; }
        }

        public string SalesID
        {
            get { return SalesId; }
            set { this.SalesId = value; }
        }

        public string AdditionalInfoID
        {
            get { return AdditionalInfoId; }
            set { this.AdditionalInfoId = value; }
        }

        public string RemarkS
        {
            get { return this.Remarks; }
            set { this.Remarks = value; }
        }

        public string ValuE
        {
            get { return this.Value; }
            set { this.Value = value; }
        }
        public string LineItemID
        {
            get { return this.LineItemId; }
            set { this.LineItemId = value; }
        }
        public string InventoryReceiveID
        {
            get { return this.InventoryReceiveId; }
            set { this.InventoryReceiveId = value; }
        }
        public string PartyID
        {
            get { return this.PartyId; }
            set { this.PartyId = value; }
        }
        public string SalesOrderID
        {
            get { return this.SalesOrderId; }
            set { this.SalesOrderId = value; }
        }

        public SalesAdditionalinfo(string Id, string SalesId, string AdditionalInfoId, string Value, string Remarks, string LineItemId, string InventoryReceiveId, string PartyId, string SalesOrderId)
        {
            this.ID = Id;
            this.SalesID = SalesId;
            this.AdditionalInfoID = AdditionalInfoId;
            this.ValuE = Value;
            this.RemarkS = Remarks;
            this.LineItemID = LineItemId;
            this.InventoryReceiveID = InventoryReceiveId;
            this.PartyID = PartyId;
            this.SalesOrderID = SalesOrderId;

        }

    }
    #endregion Aman Sales Return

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


    public class BarcodeInfo
    {
        private int count;
        private string code;
        private string po;
        private string lot;
        private string stylecode;
        private string size;
        private string price;
        private string mmyy;

        public int Count
        {
            get { return count; }
            set { this.count = value; }
        }

        public string Code
        {
            get { return code; }
            set { this.code = value; }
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

        public string StyleCode
        {
            get { return this.stylecode; }
            set { this.stylecode = value; }
        }
        public string Size
        {
            get { return this.size; }
            set { this.size = value; }
        }
        public string Price
        {
            get { return this.price; }
            set { this.price = value; }
        }
        public string MMYY
        {
            get { return this.mmyy; }
            set { this.mmyy = value; }
        }
        public BarcodeInfo(int count, string code, string po, string lot, string stylecode, string size, string price , string mmyy)
        {
            this.Count = count;
            this.Code = code;
            this.PO = po;
            this.LOTNO = lot;
            this.StyleCode = stylecode;
            this.Size = size;
            this.Price = price;
            this.MMYY = mmyy;

        }

    }

    // Barcode scan
    public class Barcode
    {
        private string field1;
        private string field2;
        private string field3;
        private string field4;
        private string field5;
        private string field6;
        private string field7;
        private string field8;
        private string field9;
        private string field10;

        public string Field1
        {
            get { return field1; }
            set { this.field1 = value; }
        }

        public string Field2
        {
            get { return field2; }
            set { this.field2 = value; }
        }

        public string Field3
        {
            get { return field3; }
            set { this.field3 = value; }
        }

        public string Field4
        {
            get { return field4; }
            set { this.field4 = value; }
        }

        public string Field5
        {
            get { return field5; }
            set { this.field5 = value; }
        }

        public string Field6
        {
            get { return field6; }
            set { this.field6 = value; }
        }

        public string Field7
        {
            get { return field7; }
            set { this.field7 = value; }
        }

        public string Field8
        {
            get { return field8; }
            set { this.field8 = value; }
        }

        public string Field9
        {
            get { return field9; }
            set { this.field9 = value; }
        }

        public string Field10
        {
            get { return field10; }
            set { this.field10 = value; }
        }

        public Barcode(string field1, string field2, string field3, string field4, string field5, string field6, string field7, string field8, string field9, string field10)
        {
            this.Field1 = field1;
            this.Field2 = field2;
            this.Field3 = field3;
            this.Field4 = field4;
            this.Field5 = field5;
            this.Field6 = field6;
            this.Field7 = field7;
            this.Field8 = field8;
            this.Field9 = field9;
            this.Field10 = field10;

        }

    }

    // Barcode Data
    public class BarcodeScan
    {
        public string Id { get; set; }
        public string LocMasterId { get; set; }
        public string SubLocation { get; set; }
        public string ProductCode { get; set; }
        public string POId { get; set; }
        public string LotNo { get; set; }
        public string RefNo { get; set; }
        public string Cones { get; set; }
        public string NetWeight { get; set; }
        public string GWeight { get; set; }
        public string PackedBy { get; set; }
        public string Shade { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
    }

    public class PacketScanData
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public string StyleCode { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public string LotNo { get; set; }
        public string PO { get; set; }
        public string MMYY { get; set; }
        public string Price { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
    }


    public class EmpOTHour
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

        private string othour;

        public string OTHour
        {
            get { return othour; }
            set { this.othour = value; }
        }


        public EmpOTHour(string empcode, string name, string othour)
        {
            this.EmpCode = empcode;
            this.Name = name;
            this.OTHour = othour;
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

        
        public EmpOTInfo(string empcode,string name )
        {
            this.EmpCode = empcode;
            this.Name = name;
        }



        public class ProcessService
        {
            internal object toogle;

            public string Id { get; set; }
            public string ProductionDate { get; set; }
            public string Entity { get; set; }
            public string EntityID { get; set; }
            public string Process { get; set; }
            public string ProcessID { get; set; }
            public string shift { get; set; }
            public string ShiftID { get; set; }
            public string ResponsiblePerson { get; set; }
            public string ResponsiblePersonID { get; set; }
            public string AddedBy { get; set; }
            public DateTime AddedDate { get; set; }
            public string AddedFromIP { get; set; }
            public string UpdatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }
        }

        public class ProcessServiceTest
        {
            public string Id { get; set; }
            public string ProductionDate { get; set; }
            public string EntityID { get; set; }
            public string ProcessID { get; set; }
            public string ShiftID { get; set; }
            public string ResponsiblePerson { get; set; }
            public string AddedBy { get; set; }
            public DateTime AddedDate { get; set; }
            public string AddedFromIP { get; set; }
            public string UpdatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }
            public string UpdatedFromIP { get; set; }
        }

        public class PODetail
        {
            public string POId { get; set; }
            public string StandardName { get; set; }
            public string BookingLevel { get; set; }
        }

        public class ProcessServiceChild
        {
            public string Id { get; set; }
            public string ProductionServiceId { get; set; }
            public string WorkcenterMasterId { get; set; }
            public string PO { get; set; }
            public string Value { get; set; }
            public string Remarks { get; set; }
            public string Detention1 { get; set; }
            public string Detention1Time { get; set; }
            public string Detention2 { get; set; }
            public string Detention2Time { get; set; }
            public string Detention3 { get; set; }
            public string Detention3Time { get; set; }
            public string Detention4 { get; set; }
            public string Detention4Time { get; set; }
            public string AddedBy { get; set; }
            public DateTime AddedDate { get; set; }
            public string AddedFromIP { get; set; }
            public string UpdatedBy { get; set; }
            public DateTime? UpdatedDate { get; set; }
            public string UpdatedFromIP { get; set; }
        }
    }

}
