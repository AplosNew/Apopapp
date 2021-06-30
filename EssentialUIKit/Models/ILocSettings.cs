using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Models
{
   public interface ILocSettings
    {
        void OpenSettings();
        bool isGpsAvailable();
    }
}
