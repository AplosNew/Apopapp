using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EssentialUIKit.Models
{
   public class UserInfo
   {

    [PrimaryKey,AutoIncrement]
    public Int64 Id { get; set; }

    public string UserId { get; set; }

    public string Password { get; set; }

    public string IsSysAdmin { get; set; }

    }

    public class EmpUserInfo
    {

        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string UserId { get; set; }

        public string Password { get; set; }

        public string IsSysAdmin { get; set; }

    }

    public class DailyAttndUserInfo
    {

        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string UserId { get; set; }

        public string Password { get; set; }

        public string IsSysAdmin { get; set; }

    }
}
