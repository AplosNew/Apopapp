using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class EntityModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string entityid { get; set; }
        public string ProductionDate { get; set; }
        public string EntName { get; set; }
        public string ShiftId { get; set; }
        public string Shiftname { get; set; }
        public string ProcessId { get; set; }
        public string ProcessName { get; set; }
        
    }
}
