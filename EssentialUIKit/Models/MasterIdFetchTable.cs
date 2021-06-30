using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class MasterIdFetchTable
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string MasterId { get; set; }
    }
}
