using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class Qty
    {
        public string EmployeeId { get; set; }
        public string Qnty { get; set; }
        public string Particulars { get; set; }
        public string Chargeable { get; set; }
        
    }
    public class Reading
    {
        public string EmployeeId { get; set; }
        public string From { get; set; }
        public string Name { get; set; }
        public string To { get; set; }
        public string Particulars { get; set; }
        public string Chargeable { get; set; }
        public string Qty { get; set; }

    }
    public class Value
    {
        public string Particulars { get; set; }
        public string Chargeable { get; set; }
        public string EmployeeId { get; set; }
        public string Amount { get; set; }
        public string BillOtherRef { get; set; }

    }
}
