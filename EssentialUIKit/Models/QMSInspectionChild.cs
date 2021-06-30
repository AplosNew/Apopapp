using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class QMSInspectionChild
    {
        public string Id { get; set; }
        public string QMSInspectionId { get; set; }
        public string QMSDefectMasterId { get; set; }
        public string QMSDefectZoneId { get; set; }
        public string MajorMinor { get; set; }
        public string SkillId { get; set; }
        public string DefectResponsiblePersonId { get; set; }
        public string NoOfDefect { get; set; }

        public string AddedBy { get; set; }
        
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }


    }
}
