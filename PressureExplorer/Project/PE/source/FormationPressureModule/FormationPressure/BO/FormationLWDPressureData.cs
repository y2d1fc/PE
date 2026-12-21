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
    public class FormationLWDPressureData: BOBaseGuid, IFormationPressureData, IObjectDeletable
    {
        private FormationTop formationTop;
        private LWDRun lwdRun;
        private string comments;
        private QtyPressure fsipPsia;
        private QtyPressure isipPsia;
        private QtyMobility mobility;
        private QtyMDepth pretestMD;
        private QtyTVDepth pretestTVDSS;
        private int? pretestNumber;
        private DateTime? setTime;
        private QtyPressure initialFormationEMW;

        ////<!--SixSecSlope, AnnualPressureBefore, AnnualPressureAfter, CirculationRate, FinalTemperature, InitialDrawDownPressure, MudWeight, NumberBestTest, PretestDuration1, PretestDuration2-->
        private QtyPressure sixSecSlope;
        private QtyPressure annualPressureBefore;
        private QtyPressure annualPressureAfter;
        private QtyPressure circulationRate;
        private QtyTemperature finalTemperature;
        private QtyPressure initialDrawDownPressure;
        private QtyWeight mudWeight;
        private double numberBestTest;
        private QtyPressure pretestDuration1;
        private QtyPressure pretestDuration2;
        
        ////<!--PretestRate1, PretestRate2, PretestVol1, PretestVol2, ProbeOrientation, PumpStatus, QualityBitBestTest, RepeatDrawDownPressure1, RepeatDrawDownPressure2, RepeatFormationEMW1-->
        private QtyPressure pretestRate1;
        private QtyPressure pretestRate2;
        private QtyVolume pretestVol1;
        private QtyVolume pretestVol2;
        private QtyPressure probeOrientation;
        private string pumpStatus;
        private string qualityBitBestTest;
        private QtyPressure repeatDrawDownPressure1;
        private QtyPressure repeatDrawDownPressure2;
        private QtyPressure repeatFormationEMW1;
        
        ////<!--RepeatFormationEMW2, RepeateFormationPressure1, RepeateFormationPressure2, TestType, TestTypeRemark, TimeSinceDrilled, TotalTestTime, WellDeviation-->
        private QtyPressure repeatFormationEMW2;
        private QtyPressure repeateFormationPressure1;
        private QtyPressure repeateFormationPressure2;
        private string testType;
        private string testTypeRemark;
        private QtyPressure timeSinceDrilled;
        private QtyPressure totalTestTime;
        private QtyPressure wellDeviation;
        private string resultRemark;

        private bool sampleTaken; 
        private bool gasPoint; 
        private bool waterPoint; 
        private bool outlierPoint; 
        private bool oilPoint; 

        private IList samples;

        public FormationLWDPressureData()
        {
            fsipPsia = new QtyPressure();
            isipPsia = new QtyPressure();
            mobility = new QtyMobility();
            pretestMD = new QtyMDepth();
            pretestTVDSS = new QtyTVDepth();
            initialFormationEMW = new QtyPressure();

            sixSecSlope = new QtyPressure();
            annualPressureBefore = new QtyPressure();
            annualPressureAfter = new QtyPressure();
            circulationRate = new QtyPressure();
            finalTemperature = new QtyTemperature();
            initialDrawDownPressure = new QtyPressure();
            mudWeight = new QtyWeight();
            pretestDuration1 = new QtyPressure();
            pretestDuration2 = new QtyPressure();

            pretestRate1 = new QtyPressure();
            pretestRate2 = new QtyPressure();
            pretestVol1 = new QtyVolume();
            pretestVol2 = new QtyVolume();
            probeOrientation = new QtyPressure();
            repeatDrawDownPressure1 = new QtyPressure();
            repeatDrawDownPressure2 = new QtyPressure();
            repeatFormationEMW1 = new QtyPressure();

            repeatFormationEMW2 = new QtyPressure();
            repeateFormationPressure1 = new QtyPressure();
            repeateFormationPressure2 = new QtyPressure();
            timeSinceDrilled = new QtyPressure();
            totalTestTime = new QtyPressure();
            wellDeviation = new QtyPressure();

            samples = new ArrayList();

            pretestTVDSS.ValueChanged += pretestTVDSS_ValueChanged;
            fsipPsia.ValueChanged += fsipPsia_ValueChanged;
            isipPsia.ValueChanged += isipPsia_ValueChanged;
            mobility.ValueChanged += mobility_ValueChanged;
        }

        private void fsipPsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("FsipPsia");
        }

        private void isipPsia_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("IsipPsia");
        }

        private void mobility_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("Mobility");
        }

        private void pretestTVDSS_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            OnPropertyChanged("PretestTVDSS");
        }


        [Description("Formation")]
        [DisplayName("Formation"), Browsable(false)]
        public FormationTop FormationTop
        {
            get { return formationTop ; }
            set
            {
                formationTop = value;
                OnPropertyChanged("FormationTop");
            }
        }

        [Description("Project"), ReadOnly(true)]
        public IProject Project
        {
            get { return lwdRun.SideTrack.Well.Project; }
        }

        [Description("Well"), ReadOnly(true)]
        [Browsable(true)]
        public IWell Well
        {
            get { return lwdRun.SideTrack.Well; }
        }

        [WellIDLocator(ThrowOnGuidEmptyValue = false), Browsable(false)]
        public Guid WellID
        {
            get
            {
                return Well.ID;
            }
        }

        [Follow(), DisplayName("Run"), Description("LWD Run")]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.FormationLWDPressureData)]
        public LWDRun LWDRun
        {
            get { return lwdRun ; }
            set
            {
                lwdRun = value;
                OnPropertyChanged("LWDRun");
            }
        }

        [Description("Comments")]
        public string Comments
        {
            get { return comments; }
            set
            {
                comments = value;
                OnPropertyChanged("Comments");

            }
        }

        [Description("FSIP"), DisplayName("Final Shut in Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "FSIP")]
        public QtyPressure FsipPsia
        {
            get { return fsipPsia; }
            set
            {
                fsipPsia = value;
                OnPropertyChanged("FsipPsia");

                if (fsipPsia != null)
                    fsipPsia.ValueChanged += fsipPsia_ValueChanged;
            }
        }

        [Description("ISIP"), DisplayName("Initial Shut In Press"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "ISIP")]
        public QtyPressure IsipPsia
        {
            get { return isipPsia; }
            set
            {
                isipPsia = value;
                OnPropertyChanged("IsipPsia");

                if (isipPsia != null)
                    isipPsia.ValueChanged += isipPsia_ValueChanged;
            }
        }

        [Description("Mobility")]
        public QtyMobility Mobility
        {
            get { return mobility; }
            set
            {
                mobility = value;
                OnPropertyChanged("Mobility");
                if (mobility != null)
                {
                    mobility.ValueChanged += mobility_ValueChanged;
                }
            }
        }

        [Description("Pretest Depth"), NotifyParentProperty(true)]
        [DisplayName("Depth MD")]
        public QtyMDepth PretestMD
        {
            get { return pretestMD; }
            set
            {
                pretestMD = value;
                OnPropertyChanged("PretestMD");
            }
        }

        [Description("Pretest Depth")]
        [DisplayName("Depth TVD")]
        public QtyTVDepth PretestTVDSS
        {
            get { return pretestTVDSS; }
            set
            {
                pretestTVDSS = value;
                OnPropertyChanged("PretestTVDSS");

                if (pretestTVDSS != null)
                    pretestTVDSS.ValueChanged += pretestTVDSS_ValueChanged;
            }
        }

        [Description("Pretest Number")]
        [DisplayName("Pretest Number")]
        public int? PretestNumber
        {
            get { return pretestNumber; }
            set
            {
                pretestNumber = value;
                OnPropertyChanged("PretestNumber");
            }
        }

        [Description("Set Time"), DisplayName("Set Time"), Category("Date Time")]
        public DateTime? SetTime
        {
            get { return setTime; }
            set
            {
                if (setTime != value)
                {
                    setTime = value;
                    OnPropertyChanged("SetTime");
                }
            }
        }

        [Description("InitialFormationEMW"), DisplayName("Initial Formation EMW"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "InitialFormationEMW")]
        public QtyPressure InitialFormationEMW
        {
            get { return initialFormationEMW; }
            set
            {
                initialFormationEMW = value;
                OnPropertyChanged("InitialFormationEMW");
            }
        }




        [Description("SixSecSlope"), DisplayName("Six Sec Slope"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "SixSecSlope")]
        public QtyPressure SixSecSlope
        {
            get { return sixSecSlope; }
            set
            {
                sixSecSlope = value;
                OnPropertyChanged("SixSecSlope");
            }
        }

        [Description("AnnualPressureBefore"), DisplayName("Annual Pressure Before"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "AnnualPressureBefore")]
        public QtyPressure AnnualPressureBefore
        {
            get { return annualPressureBefore; }
            set
            {
                annualPressureBefore = value;
                OnPropertyChanged("AnnualPressureBefore");
            }
        }

        [Description("AnnualPressureAfter"), DisplayName("Annual Pressure After"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "AnnualPressureAfter")]
        public QtyPressure AnnualPressureAfter
        {
            get { return annualPressureAfter; }
            set
            {
                annualPressureAfter = value;
                OnPropertyChanged("AnnualPressureAfter");
            }
        }

        [Description("CirculationRate"), DisplayName("Circulation Rate"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "CirculationRate")]
        public QtyPressure CirculationRate
        {
            get { return circulationRate; }
            set
            {
                circulationRate = value;
                OnPropertyChanged("CirculationRate");
            }
        }

        [Description("MudWeight"), DisplayName("Mud Weight")]
        [UnitPreferenceConfigurable(DisplayName = "MudWeight")]
        public QtyWeight MudWeight
        {
            get { return mudWeight; }
            set
            {
                mudWeight = value;
                OnPropertyChanged("MudWeight");
            }
        }

        [Description("FinalTemperature"), DisplayName("Final Temperature")]
        [UnitPreferenceConfigurable(DisplayName = "FinalTemperature")]
        public QtyTemperature FinalTemperature
        {
            get { return finalTemperature; }
            set
            {
                finalTemperature = value;
                OnPropertyChanged("FinalTemperature");
            }
        }

        [Description("InitialDrawDownPressure"), DisplayName("Initial DrawDown Pressure"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "InitialDrawDownPressure")]
        public QtyPressure InitialDrawDownPressure
        {
            get { return initialDrawDownPressure; }
            set
            {
                initialDrawDownPressure = value;
                OnPropertyChanged("InitialDrawDownPressure");
            }
        }

        [Description("NumberBestTest"), DisplayName("Number Best Test")]
        public double NumberBestTest
        {
            get { return numberBestTest; }
            set
            {
                numberBestTest = value;
                OnPropertyChanged("NumberBestTest");
            }
        }

        [Description("PretestDuration1"), DisplayName("Pretest Duration 1"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "PretestDuration1")]
        public QtyPressure PretestDuration1
        {
            get { return pretestDuration1; }
            set
            {
                pretestDuration1 = value;
                OnPropertyChanged("PretestDuration1");
            }
        }

        [Description("PretestDuration2"), DisplayName("Pretest Duration 2"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "PretestDuration2")]
        public QtyPressure PretestDuration2
        {
            get { return pretestDuration2; }
            set
            {
                pretestDuration2 = value;
                OnPropertyChanged("InitialFormationEMW");
            }
        }





        [Description("PretestRate1"), DisplayName("Pretest Rate 1"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "PretestRate1")]
        public QtyPressure PretestRate1
        {
            get { return pretestRate1; }
            set
            {
                pretestRate1 = value;
                OnPropertyChanged("PretestRate1");
            }
        }

        [Description("PretestRate2"), DisplayName("Pretest Rate 2"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "PretestRate2")]
        public QtyPressure PretestRate2
        {
            get { return pretestRate2; }
            set
            {
                pretestRate2 = value;
                OnPropertyChanged("PretestRate2");
            }
        }

        [Description("PretestVol1"), DisplayName("Pretest Vol 1")]
        [UnitPreferenceConfigurable(DisplayName = "PretestVol1")]
        public QtyVolume PretestVol1
        {
            get { return pretestVol1; }
            set
            {
                pretestVol1 = value;
                OnPropertyChanged("PretestVol1");
            }
        }

        [Description("PretestVol2"), DisplayName("Pretest Vol 2")]
        [UnitPreferenceConfigurable(DisplayName = "PretestVol2")]
        public QtyVolume PretestVol2
        {
            get { return pretestVol2; }
            set
            {
                pretestVol2 = value;
                OnPropertyChanged("PretestVol2");
            }
        }

        [Description("ProbeOrientation"), DisplayName("Probe Orientation"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "ProbeOrientation")]
        public QtyPressure ProbeOrientation
        {
            get { return probeOrientation; }
            set
            {
                probeOrientation = value;
                OnPropertyChanged("ProbeOrientation");
            }
        }

        [Description("PumpStatus"), DisplayName("Pump Status")]
        public string PumpStatus
        {
            get { return pumpStatus; }
            set
            {
                pumpStatus = value;
                OnPropertyChanged("PumpStatus");
            }
        }

        [Description("QualityBitBestTest"), DisplayName("Quality Bit Best Test")]
        public string QualityBitBestTest
        {
            get { return qualityBitBestTest; }
            set
            {
                qualityBitBestTest = value;
                OnPropertyChanged("QualityBitBestTest");
            }
        }

        [Description("RepeatDrawDownPressure1"), DisplayName("Repeat Draw Down Pressure1"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeatDrawDownPressure1")]
        public QtyPressure RepeatDrawDownPressure1
        {
            get { return repeatDrawDownPressure1; }
            set
            {
                repeatDrawDownPressure1 = value;
                OnPropertyChanged("RepeatDrawDownPressure1");
            }
        }

        [Description("RepeatDrawDownPressure2"), DisplayName("Repeat Draw Down Pressure 2"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeatDrawDownPressure2")]
        public QtyPressure RepeatDrawDownPressure2
        {
            get { return repeatDrawDownPressure2; }
            set
            {
                repeatDrawDownPressure2 = value;
                OnPropertyChanged("RepeatDrawDownPressure2");
            }
        }

        [Description("RepeatFormationEMW1"), DisplayName("Repeat Formation EMW 1"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeatFormationEMW1")]
        public QtyPressure RepeatFormationEMW1
        {
            get { return repeatFormationEMW1; }
            set
            {
                repeatFormationEMW1 = value;
                OnPropertyChanged("RepeatFormationEMW1");
            }
        }




        [Description("RepeatFormationEMW2"), DisplayName("Repeat Formation EMW 2"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeatFormationEMW2")]
        public QtyPressure RepeatFormationEMW2
        {
            get { return repeatFormationEMW2; }
            set
            {
                repeatFormationEMW2 = value;
                OnPropertyChanged("RepeatFormationEMW2");
            }
        }

        [Description("RepeateFormationPressure1"), DisplayName("Repeat Formation Pressure 1"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeateFormationPressure1")]
        public QtyPressure RepeateFormationPressure1
        {
            get { return repeateFormationPressure1; }
            set
            {
                repeateFormationPressure1 = value;
                OnPropertyChanged("RepeateFormationPressure1");
            }
        }

        [Description("RepeateFormationPressure2"), DisplayName("Repeat Formation Pressure 2"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "RepeateFormationPressure2")]
        public QtyPressure RepeateFormationPressure2
        {
            get { return repeateFormationPressure2; }
            set
            {
                repeateFormationPressure2 = value;
                OnPropertyChanged("RepeateFormationPressure2");
            }
        }

        [Description("TestType"), DisplayName("Test Type")]
        public string TestType
        {
            get { return testType; }
            set
            {
                testType = value;
                OnPropertyChanged("TestType");
            }
        }
        
        [Description("TestTypeRemark"), DisplayName("Test Type Remark")]
        public string TestTypeRemark
        {
            get { return testTypeRemark; }
            set
            {
                testTypeRemark = value;
                OnPropertyChanged("TestTypeRemark");
            }
        }

        [Description("ResultRemark"), DisplayName("Result Remark")]
        public string ResultRemark
        {
            get { return resultRemark; }
            set
            {
                resultRemark = value;
                OnPropertyChanged("ResultRemark");
            }
        }

        [Description("TimeSinceDrilled"), DisplayName("Time Since Drilled"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "TimeSinceDrilled")]
        public QtyPressure TimeSinceDrilled
        {
            get { return timeSinceDrilled; }
            set
            {
                timeSinceDrilled = value;
                OnPropertyChanged("TimeSinceDrilled");
            }
        }

        [Description("TotalTestTime"), DisplayName("Total Test Time"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "TotalTestTime")]
        public QtyPressure TotalTestTime
        {
            get { return totalTestTime; }
            set
            {
                totalTestTime = value;
                OnPropertyChanged("TotalTestTime");
            }
        }

        [Description("WellDeviation"), DisplayName("Well Deviation"), Category("Pressures")]
        [UnitPreferenceConfigurable(DisplayName = "WellDeviation")]
        public QtyPressure WellDeviation
        {
            get { return wellDeviation; }
            set
            {
                wellDeviation = value;
                OnPropertyChanged("WellDeviation");
            }
        }

        [Description("Sample Taken"), DisplayName("Sample Taken")]
        public bool SampleTaken
        {
            get { return sampleTaken; }
            set
            {
                sampleTaken = value;
                OnPropertyChanged("SampleTaken");
            }
        }

        [Description("Gas Point"), DisplayName("Gas Point")]
        public bool GasPoint
        {
            get { return gasPoint; }
            set
            {
                gasPoint = value;
                OnPropertyChanged("GasPoint");
            }
        }

        [Description("Water Point"), DisplayName("Water Point")]
        public bool WaterPoint
        {
            get { return waterPoint; }
            set
            {
                waterPoint = value;
                OnPropertyChanged("WaterPoint");
            }
        }

        [Description("Outlier Point"), DisplayName("Outlier Point")]
        public bool OutlierPoint
        {
            get { return outlierPoint; }
            set
            {
                outlierPoint = value;
                OnPropertyChanged("OutlierPoint");
                
            }
        }

        [Description("Oil Point"), DisplayName("Oil Point")]
        public bool OilPoint
        {
            get { return oilPoint; }
            set
            {
                oilPoint = value;
                OnPropertyChanged("OilPoint");

            }
        }

        [Browsable(false)]
        public IList Samples
        {
            get { return samples; }
            set { samples = value; }
        }

        public override string ToString()
        {
            return "Pretest Data#" + PretestNumber;
        }

        #region IObjectDeletable Members

        public bool CanBeDeleted()
        {
            return samples.Count == 0;
        }

        public void CascadeDelete(string sessionKey)
        {
            ObjectDeleter od = new ObjectDeleter();
            foreach (FormationPressureSample fps in samples)
            {
                od.CascadeDelete(sessionKey, fps);
            }
        }

        #endregion

    }
}
