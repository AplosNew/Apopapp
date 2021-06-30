using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public interface Isqlite
    {
        SQLiteConnection GetConnection();
    }
}
