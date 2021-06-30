using System;
using System.Collections.Generic;
using System.Text;
using Xamarin.Forms.Internals;

namespace EssentialUIKit.ViewModels
{
   
    [Preserve(AllMembers = true)]
    public class LoginViewModel : BaseViewModel
    {
        #region Fields

        private string userid;

        private bool isInvalidEmail;

        #endregion

        #region Property

        public string UserID
        {
            get
            {
                return this.userid;
            }

            set
            {
                if (this.userid == value)
                {
                    return;
                }

                this.userid = value;
                this.NotifyPropertyChanged();
            }
        }

      
        public bool IsInvalidEmail
        {
            get
            {
                return this.isInvalidEmail;
            }

            set
            {
                if (this.isInvalidEmail == value)
                {
                    return;
                }

                this.isInvalidEmail = value;
                this.NotifyPropertyChanged();
            }
        }

        #endregion
    }
}

