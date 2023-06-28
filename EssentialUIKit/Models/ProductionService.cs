using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class ProductionService
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string EntityId { get; set; }

        public string ProcessId { get; set; }

        public string ShiftId { get; set; }
        public bool toogle { get; set; }
    }

    public class ProcessServiceParameterSave
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string SandardName { get; set; }
        public string Production100 { get; set; }
        public string Efficiency { get; set; }
        public string Speed { get; set; }
        public string ProductionShouldBe { get; set; }
        public string TPI { get; set; }
        public string NoOfSpindle { get; set; }
        public string MachineHank { get; set; }
        public string Wrapping { get; set; }
        public string ProductionActual { get; set; }
        public string DetentionInMin { get; set; }
        public string ActualEfficiency { get; set; }
        public string Utilization { get; set; }
        public string AllottedManpower { get; set; }
        public string ProdCapacityPerManpower { get; set; }
        public string WorkingHours { get; set; }
    }

    public class ProcessServiceParameter
    {
        public string Id { get; set; }
        public string ProductionServiceId { get; set; }
        public string StandardName { get; set; }
        public string Production100 { get; set; }
        public string Efficiency { get; set; }
        public string Speed { get; set; }
        public string ProductionShouldBe { get; set; }
        public string TPI { get; set; }
        public string NoOfSpindle { get; set; }
        public string MachineHank { get; set; }
        public string Wrapping { get; set; }
        public string ProductionActual { get; set; }
        public string DetentionInMin { get; set; }
        public string ActualEfficiency { get; set; }
        public string Utilization { get; set; }
        public string AllottedManpower { get; set; }
        public string ProdCapacityPerManpower { get; set; }
        public string WorkingHours { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }
}
