using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class LeaveBalanceData
    {
        private string id = null;
        public string Id
        {
            get { return id; }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChangedx();
                }
            }
        }

        private string cardtype = null;
        public string CardTypeIcon
        {
            get
            {
                return cardtype;
            }
            set
            {
                if (cardtype != value)
                {
                    cardtype = value;
                    OnPropertyChanged3();
                }
            }
        }

        private string backstart = null;

        public string BackgroundGradientStart
        {
            get { return backstart; }
            set
            {
                if (backstart != value)
                {
                    backstart = value;
                    OnPropertyChanged4();

                }
            }
        }

        private string backend = null;

        public string BackgroundGradientEnd
        {
            get
            {
                return backend;
            }
            set
            {
                if (backend != value)
                {
                    backend = value;
                    OnPropertyChanged5();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;


        #region Data
        private string applied = null;
        public string AppliedLeave
        {
            get { return applied; }
            set
            {
                if (applied != value)
                {
                    applied = value;
                    OnPropertyChangedy();
                }
            }
        }

        private string availed = null;
        public string AvailedDays
        {
            get { return availed; }
            set
            {
                if (availed != value)
                {
                    availed = value;
                    OnPropertyChanged7();
                }
            }
        }
        
        private string carryfwdopeningbalance = null;
        public string CarryForwardOpeningBalance
        {
            get { return carryfwdopeningbalance; }
            set
            {
                if (carryfwdopeningbalance != value)
                {
                    carryfwdopeningbalance = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string broughtforward = null;
        public string BroughtForward
        {
            get { return broughtforward; }
            set
            {
                if (broughtforward != value)
                {
                    broughtforward = value;
                    OnPropertyChanged8();
                }
            }
        }

        private string leaven = null;
        public string LeaveName
        {
            get { return leaven; }
            set
            {
                if (leaven != value)
                {
                    leaven = value;
                    OnPropertyChanged1();
                }
            }
        }

        private string callocate = null;
        public string CurrentYearAllocation
        {
            get { return callocate; }
            set
            {
                if (callocate != value)
                {
                    callocate = value;
                    OnPropertyChanged2();
                }
            }
        }
             
        public string LeaveDaysAllowed { get; set; }
        public string OpeningBalance { get; set; }
        public string ClosingBalance { get; set; }

        #endregion

        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string id = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(id));
        }
        protected void OnPropertyChangedy([CallerMemberName] string applied = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(applied));
        }
        protected void OnPropertyChanged6([CallerMemberName] string carryfwdopeningbalance = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(carryfwdopeningbalance));
        }
        protected void OnPropertyChanged7([CallerMemberName] string availed = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(availed));
        }

        protected void OnPropertyChanged8([CallerMemberName] string broughtforward = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(broughtforward));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
        protected void OnPropertyChanged1([CallerMemberName] string leaven = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(leaven));
        }
        protected void OnPropertyChanged2([CallerMemberName] string callocate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(callocate));
        }

    }

    public class LeaveHistory
    {
        private string fromdate = null;
        public string FromDate
        {
            get { return fromdate; }
            set
            {
                if (fromdate != value)
                {
                    fromdate = value;
                    OnPropertyChangedx();
                }
            }
        }

        private string cardtype = null;
        public string CardTypeIcon
        {
            get
            {
                return cardtype;
            }
            set
            {
                if (cardtype != value)
                {
                    cardtype = value;
                    OnPropertyChanged3();
                }
            }
        }

        private string backstart = null;

        public string BackgroundGradientStart
        {
            get { return backstart; }
            set
            {
                if (backstart != value)
                {
                    backstart = value;
                    OnPropertyChanged4();

                }
            }
        }

        private string backend = null;

        public string BackgroundGradientEnd
        {
            get
            {
                return backend;
            }
            set
            {
                if (backend != value)
                {
                    backend = value;
                    OnPropertyChanged5();
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;


        private string toDate = null;
        public string ToDate
        {
            get { return toDate; }
            set
            {
                if (toDate != value)
                {
                    toDate = value;
                    OnPropertyChangedy();
                }
            }
        }

        private string approved = null;
        public string IsApproved
        {
            get { return approved; }
            set
            {
                if (approved != value)
                {
                    approved = value;
                    OnPropertyChanged7();
                }
            }
        }

        private string reason = null;
        public string LvReason
        {
            get { return reason; }
            set
            {
                if (reason != value)
                {
                    reason = value;
                    OnPropertyChanged6();
                }
            }
        }

        private string daytype = null;
        public string LeaveDayType
        {
            get { return daytype; }
            set
            {
                if (daytype != value)
                {
                    daytype = value;
                    OnPropertyChanged8();
                }
            }
        }

        private string type = null;
        public string leaveTypeName
        {
            get { return type; }
            set
            {
                if (type != value)
                {
                    type = value;
                    OnPropertyChanged1();
                }
            }
        }
        
        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string fromdate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(fromdate));
        }
        protected void OnPropertyChangedy([CallerMemberName] string toDate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(toDate));
        }
      
        protected void OnPropertyChanged6([CallerMemberName] string reason = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(reason));
        }
        protected void OnPropertyChanged7([CallerMemberName] string approved = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(approved));
        }

        protected void OnPropertyChanged8([CallerMemberName] string daytype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(daytype));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
        protected void OnPropertyChanged1([CallerMemberName] string type = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(type));
        }
      
    }
}
