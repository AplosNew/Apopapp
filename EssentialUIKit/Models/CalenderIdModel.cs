using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class CalenderIdModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string CalId { get; set; }

        public string EmpPlantId { get; set; }
    }
}
