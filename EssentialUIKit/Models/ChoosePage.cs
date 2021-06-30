using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public class ChoosePage
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string Page { get; set; }
    }
    public class CustomerClass
    {
        public string Value { get; set; }
        public string Customer { get; set; }
        public string BuyerReferenceNo { get; set; }
        public string Article { get; set; }
        public string Material { get; set; }
    }
}
