using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class ButtonHiderCounter
    {
        [PrimaryKey,AutoIncrement]
        public Int64 Id { get; set; }
      
        public string CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string PlantId { get; set; }

        public string PlantName { get; set; }
    
    }
    public class EmpUtilityModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string PlantId { get; set; }

        public string PlantName { get; set; }

    }

    public class DailyAttendanceModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string CompanyId { get; set; }

        public string CompanyName { get; set; }

        public string PlantId { get; set; }

        public string PlantName { get; set; }

    }
}
