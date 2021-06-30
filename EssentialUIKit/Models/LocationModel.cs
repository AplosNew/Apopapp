using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
    public class LocationModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string locationid { get; set; }
    }
}
