using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EssentialUIKit.Models
{
   public class MyAppUserInfo
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string UserId { get; set; }

        public string PIN { get; set; }
       

    }
}
