using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class DailyProductionWkCenter
    {
        public string WkCenterId { get; set; }
        public string WkCenterName { get; set; }

        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
    }
}
