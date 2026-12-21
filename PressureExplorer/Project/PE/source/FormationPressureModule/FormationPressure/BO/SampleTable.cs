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
    public class SampleTable : BOBaseGuid, IFormationPressureData
    {
        private FormationPressureData formationPressureData;
        private DateTime?  sampleDate;
        private string sampleType;
        private string sampleNumber;
        private QtyVolume chamberSize;
        private string chamberNumber;
        private QtyPressure chamberPressurePsig;
        private string comments;



        [Description("Formation Pressure Data")]
        [DisplayName("Formation Pressure Data"), Browsable(false)]
        public FormationPressureData FormationPressureData
        {
            get { return formationPressureData; }
            set
            {
                formationPressureData = value;
                OnPropertyChanged("FormationPressureData");
            }
        }

        [Description("SampleDate"), DisplayName("Sample Date"), Category("Date Time")]
        public DateTime? SampleDate
        {
            get { return sampleDate; }
            set
            {
                if (sampleDate != value)
                {
                    sampleDate = value;
                    OnPropertyChanged("SampleDate");
                }
            }
        }

        [Description("SampleType"), DisplayName("Sample Type")]
        public string SampleType
        {
            get { return sampleType; }
            set
            {
                sampleType = value;
                OnPropertyChanged("SampleType");
            }
        }

        [Description("SampleNumber"), DisplayName("Sample Number")]
        public string SampleNumber
        {
            get { return sampleNumber; }
            set
            {
                sampleNumber = value;
                OnPropertyChanged("SampleNumber");
            }
        }

        [Description("ChamberSize"), DisplayName("Chamber Size")]
        public QtyVolume ChamberSize
        {
            get { return chamberSize; }
            set
            {
                chamberSize = value;
                OnPropertyChanged("ChamberSize");
            }
        }

        [Description("ChamberNumber"), DisplayName("Chamber Number")]
        public string ChamberNumber
        {
            get { return chamberNumber; }
            set
            {
                chamberNumber = value;
                OnPropertyChanged("ChamberNumber");
            }
        }

        [Description("ChamberPressurePsig"), DisplayName("ChamberPressurePsig"), Category("Pressures")]
        public QtyPressure ChamberPressurePsig
        {
            get { return chamberPressurePsig; }
            set
            {
                chamberPressurePsig = value;
                OnPropertyChanged("ChamberPressurePsig");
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


        public SampleTable()
        {
            chamberSize = new QtyVolume();
            chamberPressurePsig = new QtyPressure();
        }
    }
}
