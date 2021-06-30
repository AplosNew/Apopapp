using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace EssentialUIKit.Models
{
    public class GetFarmModel
    {
        public string Id { get; set; }
        public string Location { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Text { get; set; }

        // For Get Screen of Farming

        public string CPCId { get; set; }
        public string BackgroundGradientStart
        {
            get { return backstart; }
            set
            {
                if (backstart != value)
                {
                    backstart = value;
                    OnPropertyChanged8();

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
        private string crop = null;
        public string Crop
        {
            get { return crop; }
            set
            {
                if (crop != value)
                {
                    crop = value;
                    OnPropertyChanged1();

                }
            }
        }

        private string croptype = null;
        public string CropType
        {
            get { return croptype; }
            set
            {
                if (croptype != value)
                {
                    croptype = value;
                    OnPropertyChanged2();

                }
            }
        }

        public string Trate { get; set; }
        private string targetrate = null;
        public string TargetRate
        {
            get { return targetrate; }
            set
            {
                if (targetrate != value)
                {
                    targetrate = value;
                    OnPropertyChanged4();

                }
            }
        }
        private string balancepurchase = null;
        public string BalancePurchase
        {
            get { return balancepurchase; }
            set
            {
                if (balancepurchase != value)
                {
                    balancepurchase = value;
                    OnPropertyChanged6();

                }
            }
        }
        private string balancebook = null;
        public string BalanceBook
        {
            get { return balancebook; }
            set
            {
                if (balancebook != value)
                {
                    balancebook = value;
                    OnPropertyChanged7();

                }
            }
        }

  

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged1([CallerMemberName] string crop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(crop));
        }
        protected void OnPropertyChanged2([CallerMemberName] string croptype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(croptype));
        }
        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
        protected void OnPropertyChanged4([CallerMemberName] string targetrate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(targetrate));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChanged6([CallerMemberName] string balancepurchase = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(balancepurchase));
        }
        protected void OnPropertyChanged7([CallerMemberName] string balancebook = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(balancebook));
        }
        protected void OnPropertyChanged8([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }
    }
}
