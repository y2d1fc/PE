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
    public class SampleWaterFiltrateMud_Data : BOBaseGuid, IFormationPressureData
    {
        private SampleType sampleTypeDropDown;
        private SampleTable sampleTable;

        private Guid sampleType;
        private string sampleNo;
        private QtyVolume volume;
        private QtyDensityLiquid density;
        private string colour;
        private string fluor;
        private QtyPressure no3;
        private double ph;
        private QtyPressure cl;
        private QtyPressure k;
        private string tracer;
        private QtyVoltage rw;
        private QtyTemperature rwTemp;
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

        //[WellIDLocator(ThrowOnGuidEmptyValue = false)]
        //public Guid SampleType
        //{
        //    get { return sampleTypeDropDown.ID; }
        //}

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
        public QtyDensityLiquid Density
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

        [Description("Colour"), DisplayName("Colour")]
        public string Colour
        {
            get { return colour; }
            set
            {
                colour = value;
                OnPropertyChanged("Colour");
            }
        }

        [Description("Fluor"), DisplayName("Fluor")]
        public string Fluor
        {
            get { return fluor; }
            set
            {
                fluor = value;
                OnPropertyChanged("Fluor");
            }
        }

        [Description("NO3"), DisplayName("NO3")]
        public QtyPressure NO3
        {
            get { return no3; }
            set
            {
                no3 = value;
                OnPropertyChanged("NO3");
            }
        }

        [Description("PH"), DisplayName("PH")]
        public double PH
        {
            get { return ph; }
            set
            {
                ph = value;
                OnPropertyChanged("PH");
            }
        }

        [Description("CL"), DisplayName("CL")]
        public QtyPressure CL
        {
            get { return cl; }
            set
            {
                cl = value;
                OnPropertyChanged("CL");
            }
        }

        [Description("K"), DisplayName("K")]
        public QtyPressure K
        {
            get { return k; }
            set
            {
                k = value;
                OnPropertyChanged("K");
            }
        }

        [Description("Tracer"), DisplayName("Tracer")]
        public string Tracer
        {
            get { return tracer; }
            set
            {
                tracer = value;
                OnPropertyChanged("Tracer");
            }
        }


        [Description("RW"), DisplayName("RW")]
        public QtyVoltage RW
        {
            get { return rw; }
            set
            {
                rw = value;
                OnPropertyChanged("RW");
            }
        }

        [Description("RWTemp"), DisplayName("RWTemp")]
        public QtyTemperature RWTemp
        {
            get { return rwTemp; }
            set
            {
                rwTemp = value;
                OnPropertyChanged("RWTemp");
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

        public SampleWaterFiltrateMud_Data()
        {
            volume = new QtyVolume();
            density = new QtyDensityLiquid();
            no3 = new QtyPressure();
            cl = new QtyPressure();
            k = new QtyPressure();
            rw = new QtyVoltage();
            rwTemp = new QtyTemperature();

        }

    }
}
