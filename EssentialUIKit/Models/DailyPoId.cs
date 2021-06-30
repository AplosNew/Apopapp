using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class DailyPoId
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string PrId { get; set; }
        public string OperationId { get; set; }

    }
}
