using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class AuthModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string AuthenticationToken { get; set; }

        public string BaseLink { get; set; }

        public string GroupId { get; set; }

        public string Company { get; set; }
        public string CompanySameSave { get; set; }
    }
}

