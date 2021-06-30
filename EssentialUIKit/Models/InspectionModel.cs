using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public partial class InspectionModel
    {
        public string Id { get; set; }

        public string Date { get; set; }

        public string Shift { get; set; } 

        public string InspectionMaster { get; set; }

        public string InspectionType { get; set; }

        public string InspectionLevel { get; set; }

        public string EmpName { get; set; }

        public string Process { get; set; }

        public string ResponsiblePerson { get; set; }

        public string Location { get; set; }

        public string Customer { get; set; }

        public string ProductionRef { get; set; }

        public string BatchRef { get; set; }

        public Int64 BatchSize { get; set; }

        public Int64 SampleSize { get; set; }

        //2nd Part
        public string Defect { get; set; }

        public string Zone { get; set; }

        public string MajorMinor { get; set; }

        public Int64 NoOfDefect { get; set; }

        public string SkillMaster { get; set; }

        public string DefectResponsiblePerson { get; set; }

        //3rd Part
        public Int64 NoOfDefectiveUnit { get; set; }

        public string Status { get; set; }

        public string Remarks { get; set; }

    }
}
