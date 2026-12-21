using System;
using System.Collections;
using System.ComponentModel;
using RWeb6.FW.Units;
using RWeb6.BO.Geology;
using RWeb6.BO.Wireline;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using RWeb.WellData.Interface;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb.FormationPressure.Interface;
using RWeb.Infrastructure.Module;

namespace RWeb6.BO.FormationPressure
{
    [UnitPreferenceConfigurable]
    public class SampleGas : BOBaseGuid, IFormationPressureData
    {
        private SampleType sampleTypeDropDown;
        private SampleTable sampleTable;

        private Guid sampleType;
        private string sampleNo;
        private QtyVolume volume;
        private QtyDensity density;
        private QtyVolumePerVolume c1;
        private QtyVolumePerVolume c2;
        private QtyVolumePerVolume c3;
        private QtyVolumePerVolume ic4;
        private QtyVolumePerVolume nc4;
        private QtyVolumePerVolume ic5;
        private QtyVolumePerVolume nc5;
        private QtyVolumePerVolume c6;
        private QtyVolumePerVolume co2;
        private QtyVolumePerVolume h2s;
        private string comments;

        [Description("SampleType"), Browsable(false)]
        [DisplayName("Sample Type")]
        public SampleType SampleTypeDropDown
        {
            get { return sampleTypeDropDown; }
            set
            {
                sampleTypeDropDown = value;
                OnPropertyChanged("SampleTypeDropDown");
                //OnPropertyChanged("SampleType");
            }
        }

        [Description("SampleTable")]
        [DisplayName("Sample Table"), Browsable(false)]
        public SampleTable SampleTable
        {
            get { return sampleTable; }
            set
            {
                sampleTable = value;
                OnPropertyChanged("SampleTable");
            }
        }

        //public Guid SampleType
        //{
        //    get { return sampleTypeDropDown.ID; }
        //}

        ////[WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid SampleType
        {
            get { return sampleType; }
            set
            {
                sampleType = value;
                OnPropertyChanged("SampleType");
            }

        }

        [Description("SampleNo"), DisplayName("SampleNo")]
        public string SampleNo
        {
            get { return sampleNo; }
            set
            {
                sampleNo = value;
                OnPropertyChanged("SampleNo");
            }
        }

        [Description("Volume"), DisplayName("Volume")]
        public QtyVolume Volume
        {
            get { return volume; }
            set
            {
                volume = value;
                OnPropertyChanged("Volume");
            }
        }

        [Description("Density"), DisplayName("Density")]
        public QtyDensity Density
        {
            get { return density; }
            set
            {
                if (density != null)
                {
                    density = value;
                    OnPropertyChanged("Density");
                }
                
            }
        }

        [Description("C1"), DisplayName("C1")]
        public QtyVolumePerVolume C1
        {
            get { return c1; }
            set
            {
                c1 = value;
                OnPropertyChanged("C1");
            }
        }

        [Description("C2"), DisplayName("C2")]
        public QtyVolumePerVolume C2
        {
            get { return c2; }
            set
            {
                c2 = value;
                OnPropertyChanged("C2");
            }
        }

        [Description("C3"), DisplayName("C3")]
        public QtyVolumePerVolume C3
        {
            get { return c3; }
            set
            {
                c3 = value;
                OnPropertyChanged("C3");
            }
        }

        [Description("iC4"), DisplayName("iC4")]
        public QtyVolumePerVolume iC4
        {
            get { return ic4; }
            set
            {
                ic4 = value;
                OnPropertyChanged("iC4");
            }
        }

        [Description("nC4"), DisplayName("nC4")]
        public QtyVolumePerVolume nC4
        {
            get { return nc4; }
            set
            {
                nc4 = value;
                OnPropertyChanged("nC4");
            }
        }

        [Description("iC5"), DisplayName("iC5")]
        public QtyVolumePerVolume iC5
        {
            get { return ic5; }
            set
            {
                ic5 = value;
                OnPropertyChanged("iC5");
            }
        }

        [Description("nC5"), DisplayName("nC5")]
        public QtyVolumePerVolume nC5
        {
            get { return nc5; }
            set
            {
                nc5 = value;
                OnPropertyChanged("nC5");
            }
        }

        [Description("C6"), DisplayName("C6")]
        public QtyVolumePerVolume C6
        {
            get { return c6; }
            set
            {
                c6 = value;
                OnPropertyChanged("C6");
            }
        }

        [Description("CO2"), DisplayName("CO2")]
        public QtyVolumePerVolume CO2
        {
            get { return co2; }
            set
            {
                co2 = value;
                OnPropertyChanged("CO2");
            }
        }

        [Description("H2S"), DisplayName("H2S")]
        public QtyVolumePerVolume H2S
        {
            get { return h2s; }
            set
            {
                h2s = value;
                OnPropertyChanged("H2S");
            }
        }

        [Description("Comments"), DisplayName("Comments")]
        public string Comments
        {
            get { return comments; }
            set
            {
                comments = value;
                OnPropertyChanged("Comments");
            }
        }

        public SampleGas()
        {
            volume = new QtyVolume();
            density = new QtyDensity();
            c1 = new QtyVolumePerVolume();
            c2 = new QtyVolumePerVolume();
            c3 = new QtyVolumePerVolume();
            ic4 = new QtyVolumePerVolume();
            nc4 = new QtyVolumePerVolume();
            ic5 = new QtyVolumePerVolume();
            nc5 = new QtyVolumePerVolume();
            c6 = new QtyVolumePerVolume(); 
            co2 = new QtyVolumePerVolume();
            h2s = new QtyVolumePerVolume();
        }

    }
}
