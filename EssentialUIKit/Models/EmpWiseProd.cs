using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace EssentialUIKit.Models
{
    public class EmpWiseProd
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

        public string OperationVariationId { get; set; }
        private string opv = null;
        public string Operation
        {
            get { return opv; }
            set
            {
                if (opv != value)
                {
                    opv = value;
                    OnPropertyChanged4();

                }
            }
        }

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

        public event PropertyChangedEventHandler PropertyChanged;

        private string prodndate = null;
        public string ProductionDate
        {
            get { return prodndate; }
            set
            {
                if (prodndate != value)
                {
                    prodndate = value;
                    OnPropertyChanged6();
                }
            }
        }
        private string qty = null;
        public string Quantity
        {
            get { return qty; }
            set
            {
                if (qty != value)
                {
                    qty = value;
                    OnPropertyChanged7();
                }

            }
        }
        public string ProductionBookingPeriodId { get; set; }
        public string Grade { get; set; }
        public string ResponsiblePersonId { get; set; }
        public string Remarks { get; set; }
        public string AddedBy { get; set; }
        public string AddedDate { get; set; }
        public string AddedFromIP { get; set; }
        public string PlantId { get; set; }
        public string EmployeeInformationSystemID { get; set; }
        public string EntityId { get; set; }
        private string shift = null;
        public string Entity
        {
            get;set;
        }
        public string RefNo { get; set; }
        public string WorkStationDailyID { get; set; }
        public string FLAG { get; set; }
        private string process = null;
        public string Process
        {
            get
            {
                return process;
            }
            set
            {
                if (process != value)
                {
                    process = value;
                    OnPropertyChanged();
                }
            }
        }

        public string ProcessId { get; set; }
        public string SalesOrderMasterID { get; set; }
        public string ProductionOrderId { get; set; }
        public string POId { get; set; }
        public string MaterialMasterId { get; set; }
        public string MaterialMasterArticleId { get; set; }
        public string WorkCenterMasterId { get; set; }
        private string workcenter = null;
        public string WorkCenter
        {
            get
            {

                return workcenter;
            }
            set
            {
                if (workcenter != value)
                {
                    workcenter = value;
                    OnPropertyChanged2();
                };
            }
        }
        public string ProductionShift
        {
            get { return shift; }
            set
            {
                if (shift != value)
                {
                    shift = value;
                    OnPropertyChanged1();
                };
            }
        }
        public string ShiftId { get; set; }
       
        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }
        protected void OnPropertyChanged([CallerMemberName] string process = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(process));
        }
        protected void OnPropertyChanged1([CallerMemberName] string shift = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(shift));
        }
        protected void OnPropertyChanged2([CallerMemberName] string workcenter = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(workcenter));
        }
        protected void OnPropertyChanged4([CallerMemberName] string opv = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(opv));
        }
        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }
        protected void OnPropertyChangedx([CallerMemberName] string id = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(id));
        }

        protected void OnPropertyChanged6([CallerMemberName] string prodndate = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prodndate));
        }
        protected void OnPropertyChanged7([CallerMemberName] string qty = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(qty));
        }
        protected void OnPropertyChanged8([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }

    }
}
