using System;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb6.FW.AttributeHandler;
using System.ComponentModel;


namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Represents a wireline mud.
	/// </summary>
	public class WirelineMud : BOBaseGuid
	{
		#region Private members

		private WirelineSuite wirelineSuite;
		private DateTime? mudCheckedDate;
		private string mudType;
		private string mudName;
		private QtyMudViscosity mudViscosity;
		private QtyMassPerVolume mudWeight;
		private QtyMudViscosity mudFluidLoss;
		private double mudPH;
		private QtyViscosity mudPlasticViscosity;
		private double mudYieldPoint; // TODO: QtyWhat??
		private QtyPercentage mudSolidPercentage;
		private QtyPercentage mudKClPercentage;
		private QtyPPM mudSalinity;
		private QtyMassPerVolume mudChlorides;
		private QtyPercentage mudNaClEquivalent;
		private QtyPercentage mudBaritePercentage;
		private string estimatedRmf;
		private QtyVoltage electricalStability;
		private string esterWaterRatio;
		private QtyMassPerVolume waterPhaseSalinity;
		private QtyMassPerVolume waterPhaseCaCl2;
		private string tracerName;
		private QtyMassPerVolume tracerValue;
		private QtyDensity hotMudWeight;
		private string sampleOrigin;
		private DateTime? circulationStopped;
		private QtyElapsedTime circulationTime;
		private QtyResistivity mudResistivity;
		private QtyResistivity mudFiltrateResistivity;
		private QtyResistivity mudCakeResistivity;
		private QtyTemperature mudTemperature;
		private QtyTemperature mudFiltrateTemperature;
		private QtyTemperature mudCakeTemperature;
		private string comments;

		#endregion

		#region Constructor

		public WirelineMud()
		{
			mudViscosity = new QtyMudViscosity();
			mudWeight = new QtyMassPerVolume();
			mudFluidLoss = new QtyMudViscosity();
			mudPlasticViscosity = new QtyViscosity();
			mudSolidPercentage = new QtyPercentage();
			mudKClPercentage = new QtyPercentage();
			mudSalinity = new QtyPPM();
			mudChlorides = new QtyMassPerVolume();
			mudNaClEquivalent = new QtyPercentage();
			mudBaritePercentage = new QtyPercentage();
			electricalStability = new QtyVoltage();
			waterPhaseSalinity = new QtyMassPerVolume();
			waterPhaseCaCl2 = new QtyMassPerVolume();
			tracerValue = new QtyMassPerVolume();
			hotMudWeight = new QtyDensity();
			circulationTime = new QtyElapsedTime();
			mudResistivity = new QtyResistivity();
			mudCakeResistivity = new QtyResistivity();
			mudTemperature = new QtyTemperature();
			mudFiltrateTemperature = new QtyTemperature();
			mudCakeTemperature = new QtyTemperature();
		}

		#endregion

		#region Accessors

		public WirelineSuite WirelineSuite
		{
			get { return wirelineSuite; }
			set { wirelineSuite = value; }
		}
		public DateTime? MudCheckedDate
		{
			get { return mudCheckedDate; }
			set { mudCheckedDate = value; }
		}
		public string MudType
		{
			get { return mudType; }
			set { mudType = value; }
		}

        [Primary(),DisplayName("Mud Name")]
		public string MudName
		{
			get { return mudName; }
			set { mudName = value; }
		}
		public QtyMudViscosity MudViscosity
		{
			get { return mudViscosity; }
			set { mudViscosity = value; }
		}
		public QtyMassPerVolume MudWeight
		{
			get { return mudWeight; }
			set { mudWeight = value; }
		}
		public QtyMudViscosity MudFluidLoss
		{
			get { return mudFluidLoss; }
			set { mudFluidLoss = value; }
		}
		public double MudPH
		{
			get { return mudPH; }
			set { mudPH = value; }
		}
		public QtyViscosity MudPlasticViscosity
		{
			get { return mudPlasticViscosity; }
			set { mudPlasticViscosity = value; }
		}
		public double MudYieldPoint
		{
			get { return mudYieldPoint; }
			set { mudYieldPoint = value; }
		}
		public QtyPercentage MudSolidPercentage
		{
			get { return mudSolidPercentage; }
			set { mudSolidPercentage = value; }
		}
		public QtyPercentage MudKClPercentage
		{
			get { return mudKClPercentage; }
			set { mudKClPercentage = value; }
		}
		public QtyPPM MudSalinity
		{
			get { return mudSalinity; }
			set { mudSalinity = value; }
		}
		public QtyMassPerVolume MudChlorides
		{
			get { return mudChlorides; }
			set { mudChlorides = value; }
		}
		public QtyPercentage MudNaClEquivalent
		{
			get { return mudNaClEquivalent; }
			set { mudNaClEquivalent = value; }
		}				
		public QtyPercentage MudBaritePercentage
		{
			get { return mudBaritePercentage; }
			set { mudBaritePercentage = value; }
		}		
		public string EstimatedRmf
		{
			get { return estimatedRmf; }
			set { estimatedRmf = value; }
		}		
		public QtyVoltage ElectricalStability
		{
			get { return electricalStability; }
			set { electricalStability = value; }
		}		
		public string EsterWaterRatio
		{
			get { return esterWaterRatio; }
			set { esterWaterRatio = value; }
		}		
		public QtyMassPerVolume WaterPhaseSalinity
		{
			get { return waterPhaseSalinity; }
			set { waterPhaseSalinity = value; }
		}		
		public QtyMassPerVolume WaterPhaseCaCl2
		{
			get { return waterPhaseCaCl2; }
			set { waterPhaseCaCl2 = value; }
		}		
		public string TracerName
		{
			get { return tracerName; }
			set { tracerName = value; }
		}		
		public QtyMassPerVolume TracerValue
		{
			get { return tracerValue; }
			set { tracerValue = value; }
		}		
		public QtyDensity HotMudWeight
		{
			get { return hotMudWeight; }
			set { hotMudWeight = value; }
		}		
		public string SampleOrigin
		{
			get { return sampleOrigin; }
			set { sampleOrigin = value; }
		}		
		public DateTime? CirculationStopped
		{
			get { return circulationStopped; }
			set { circulationStopped = value; }
		}		
		public QtyElapsedTime CirculationTime
		{
			get { return circulationTime; }
			set { circulationTime = value; }
		}		
		public QtyResistivity MudResistivity
		{
			get { return mudResistivity; }
			set { mudResistivity = value; }
		}		
		public QtyResistivity MudFiltrateResistivity
		{
			get { return mudFiltrateResistivity; }
			set { mudFiltrateResistivity = value; }
		}		
		public QtyResistivity MudCakeResistivity
		{
			get { return mudCakeResistivity; }
			set { mudCakeResistivity = value; }
		}		
		public QtyTemperature MudTemperature
		{
			get { return mudTemperature; }
			set { mudTemperature = value; }
		}		
		public QtyTemperature MudFiltrateTemperature
		{
			get { return mudFiltrateTemperature; }
			set { mudFiltrateTemperature = value; }
		}		
		public QtyTemperature MudCakeTemperature
		{
			get { return mudCakeTemperature; }
			set { mudCakeTemperature = value; }
		}		
		public string Comments
		{
			get { return comments; }
			set { comments = value; }
		}


        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                return WirelineSuite.WellID;
            }
        }
		#endregion

		public override string ToString()
		{
			return mudName;
		}

	}
}
