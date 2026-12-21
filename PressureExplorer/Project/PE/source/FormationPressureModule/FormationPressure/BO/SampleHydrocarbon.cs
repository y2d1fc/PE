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
    public class SampleHydrocarbon : BOBaseGuid, IFormationPressureData
    {
        private SampleType sampleTypeDropDown;
        private SampleTable sampleTable;

        private Guid sampleType;
        private string sampleNo;
        private QtyVolume volume;
        private QtyTemperature pp;
        private QtyPressure api;
        private double gor;
        private string colour;
        private string fluor;
        private double cgr;
        private string comments;


        [Description("SampleTypeDropDown"), Browsable(false)]
        [DisplayName("Sample Type DropDown")]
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
        public Guid SampleType
        {
            get { return sampleType; }
            set
            {
                sampleType = value;
                OnPropertyChanged("SampleType");
            }

        }

        //public Guid SampleType
        //{
        //    get { return sampleTypeDropDown.ID; }
        //}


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

        [Description("PP"), DisplayName("PP")]
        [UnitPreferenceConfigurable(DisplayName = "PP")]
        public QtyTemperature PP
        {
            get { return pp; }
            set
            {
                pp = value;
                OnPropertyChanged("PP");
            }
        }

        [Description("API"), DisplayName("API"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "API")]
        public QtyPressure API
        {
            get { return api; }
            set
            {
                api = value;
                OnPropertyChanged("API");
            }
        }

        [Description("GOR"), DisplayName("GOR")]
        public double GOR
        {
            get { return gor; }
            set
            {
                gor = value;
                OnPropertyChanged("GOR");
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

        [Description("CGR"), DisplayName("CGR")]
        public double CGR
        {
            get { return cgr; }
            set
            {
                cgr = value;
                OnPropertyChanged("CGR");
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

        public SampleHydrocarbon()
        {
            volume  = new QtyVolume();
            pp = new QtyTemperature();
            api = new QtyPressure();
        }
    }
}
