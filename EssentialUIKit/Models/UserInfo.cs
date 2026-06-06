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

    public class AplosUser
    {

        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }

        public string AplosId { get; set; }

        public string EmpSystemId { get; set; }
        public string EmpCode { get; set; }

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


    public class Plantcontrol
    {
        public string Id { get; set; }
        public string EmployeeCode { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string InandOut { get; set; }
        public string AddedBy { get; set; }
        public DateTime AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string UpdatedFromIP { get; set; }
    }
}
