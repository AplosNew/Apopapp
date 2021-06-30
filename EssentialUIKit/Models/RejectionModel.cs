using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class RejectionModel
    {

    
        public string Id { get; set; }

        public string Date { get; set; }

        public string Shift { get; set; }

        public string EmpName { get; set; }

        public string Process { get; set; }

        public string ResponsiblePerson { get; set; }

        public string Location { get; set; }

        public string Customer { get; set; }

        public string ProductionRef { get; set; }

        //2nd part

        public string SKU { get; set; }

        public string Defect { get; set; }

        public string Grade { get; set; }

        public string NoOfPcs { get; set; }

        public string RepairablePcs { get; set; }

        public string Remarks { get; set; }

    }
}
