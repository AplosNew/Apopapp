using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class Vehicles
    {
        public string Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string PersonalOfficial { get; set; }
        public string PurposeId { get; set; }
        public string Name { get; set; }
        public string EmpSystemId { get; set; }
        public string NumberOfPassengers { get; set; }
        public string VehiclePurposeResponsiblePersonId { get; set; }
        public string Remarks { get; set; }
        public string AppliedId { get; set; }
        public string IsReject { get; set; }
        public string isCancel { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIp { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIp { get; set; }
    }

    public class VehicleChild
    {
        public string Id { get; set; }
        public string VehicleMovementRequisitionId { get; set; }
        public string FromLocationId { get; set; }
        public string ToLocationId { get; set; }
        public string WithoutPassenger { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIp { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIp { get; set; }
    }

    public class VehicleCreations
    {
        public string Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string PersonalOfficial { get; set; }
        public string PurposeId { get; set; }
        public string Purpose { get; set; }
        public string Name { get; set; }
        public string Remarks { get; set; }
        public string EmployeeName { get; set; }
        public string ResponsiblePersonCode { get; set; }
        public string NumberOfPassengers { get; set; }
        public string SelectedApprovePerson { get; set; }
        public string PurposeResponsibleId { get; set; }
    }

    public class VehicleStatus
    {
        public string Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string PersonalOfficial { get; set; }
        public string PurposeId { get; set; }
        public string Purpose { get; set; }
        public string Remarks { get; set; }
        public string EmployeeName { get; set; }
        public string ResponsiblePersonCode { get; set; }
        public string NumberOfPassengers { get; set; }
        public string RequisitionStatus { get; set; }
        public string ApprovedBy { get; set; }
        public string RejectBy { get; set; }
    }


    public class VehicleOutin
    {
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public string RequisitionBy { get; set; }
        public string Purpose { get; set; }
        public string Department { get; set; }
        public string Id { get; set; }
        public string MasterId { get; set; }
        public string TripNumber { get; set; }
        public string TripId { get; set; }
        public string AppliedId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string DriverMasterId { get; set; }
        public string DriverName { get; set; }
        public string VehicleMasterId { get; set; }
        public string VehicleNumber { get; set; }
        public string VIOId { get; set; }
        public string VehicleAllocationId { get; set; }
    }

    public class VehicleInout
    {
        public string Id { get; set; }
        public string VehicleAllocationId { get; set; }
        public string InDate { get; set; }
        public string OutDate { get; set; }
        public string InTime { get; set; }
        public string OutTime { get; set; }
        public string InReading { get; set; }
        public string OutReading { get; set; }
        public string InRemarks { get; set; }
        public string OutRemarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }


    public class Vehiclecreationdetails
    {
        public string FromLocation { get; set; }
        public string ToLocation { get; set; }
        public string RequisitionBy { get; set; }
        public string Purpose { get; set; }
        public string Department { get; set; }

    }


    public class VehicleApproveList
    {
        public string Id { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string FromTime { get; set; }
        public string ToTime { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }
}
