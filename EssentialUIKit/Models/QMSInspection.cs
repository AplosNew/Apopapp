using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace EssentialUIKit.Models
{
   public class QMSInspection
    {
        private string id = null;
        public string Id
        {
            get
            {
                return id;
            }
            set
            {
                if (id != value)
                {
                    id = value;
                    OnPropertyChanged6();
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

        public string InspectionMasterId { get; set; }

        public string InspectionTypeId { get; set; }

        public string InspectionLevelId { get; set; }

        public string EmployeeId { get; set; }

        public string EmpName { get; set; }

        public string ProcessId { get; set; }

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

        public string LocationId { get; set; }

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
                backend = value;
                OnPropertyChanged5();
            }
        }
        
        public string ResponsiblePersonId { get; set; }

        public string ResponsiblePerson { get; set; }

        public string ProductionReferenceId { get; set; }

        public string BatchReferenceNo { get; set; }

        public string BatchSize { get; set; }

        public string SampleSize { get; set; }

        public string NoOfDefectiveUnit { get; set; }

        public string StatusId { get; set; }

        public string Remarks { get; set; }

        public string Date { get; set; }

        public string ShiftMasterId { get; set; }

        private string shift = null;
        public string Shift
        {
            get
            {
                return shift;
            }
            set
            {
                if (shift != value)
                {
                    shift = value;
                    OnPropertyChanged1();
                }
            }
        }

        public string EmployeeStatus { get; set; }

        public string EmpIStatus { get; set; }

        public string Customer { get; set; }

        public string AddedBy { get; set; }

        public string AddedDate { get; set; }

        public string AddedFromIP { get; set; }

        public string UpdatedBy { get; set; }

        public string UpdatedDate { get; set; }

        public string UpdatedFromIP { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string process = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(process));
        }

        protected void OnPropertyChanged1([CallerMemberName] string shift = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(shift));
        }

        protected void OnPropertyChanged2([CallerMemberName] string producnrefid = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(producnrefid));
        }

        protected void OnPropertyChanged3([CallerMemberName] string cardtype = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(cardtype));
        }

        protected void OnPropertyChanged4([CallerMemberName] string backstart = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backstart));
        }

        protected void OnPropertyChanged5([CallerMemberName] string backend = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(backend));
        }

        protected void OnPropertyChanged6([CallerMemberName] string id = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(id));
        }

    }
}
