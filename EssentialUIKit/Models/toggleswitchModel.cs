using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class toggleswitchModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string count { get; set; }

    }
}
