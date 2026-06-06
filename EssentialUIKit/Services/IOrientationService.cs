using System;
using System.Collections.Generic;
using System.Text;

namespace EssentialUIKit.Services
{
    public interface IOrientationService
    {
        void SetLandscape();
        void SetPortrait();
        void AllowAllOrientations();
    }
}
