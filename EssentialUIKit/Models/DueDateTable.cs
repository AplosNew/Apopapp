using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class DueDateTable
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string Date { get; set; }

    }
    public class DeductionService
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string Service { get; set; }

    }
    public class AttdnStatusModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string Type { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string BudgetId { get; set; }

    }
}
