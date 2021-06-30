using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace EssentialUIKit.Models
{
   public class FarmingCropPIdModel
    {
        [PrimaryKey, AutoIncrement]
        public Int64 Id { get; set; }
        public string sodaBookingId { get; set; }
        public string cropPlanningId { get; set; }
    }
}
