using System;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.Collections;


namespace RWeb6.BO.FormationPressure
{
	/// <summary>
    /// Summary description for FormationPressureSample.
	/// </summary>
	public class FormationPressureSample : BOBaseGuid
	{
		#region Private Members
		private FormationPressureData formationPressureData;
		private DateTime? sampleDate;
		private string sampleType;
		private string sampleNumber;
		private QtyVolume chamberSize;
		private string chamberNumber;
		private QtyPressure chamberPressurepsig;
		private string comments;

        private IList fluidSamples = new ArrayList();
        private IList gasSamples = new ArrayList();
        private IList hydrocarbonSamples = new ArrayList();

		#endregion

	    #region Accessors
		public FormationPressureData FormationPressureData
		{
			set { formationPressureData = value; }
			get { return formationPressureData; }
		}

		public DateTime? SampleDate
		{
			set { sampleDate = value; }
			get { return sampleDate; }
		}

		public string SampleType
		{
			set { sampleType = value; }
			get { return sampleType; }
		}

		public string SampleNumber
		{
			set { sampleNumber = value; }
			get { return sampleNumber; }
		}

		public QtyVolume ChamberSize
		{
			set { chamberSize = value; }
			get { return chamberSize; }
		}

		public string ChamberNumber
		{
			set { chamberNumber = value; }
			get { return chamberNumber; }
		}

		public QtyPressure ChamberPressurePsig
		{
			set { chamberPressurepsig = value; }
			get { return chamberPressurepsig; }
		}

		public string Comments
		{
			set { comments = value; }
			get { return comments; }
		}

        public IList FluidSamples
        {
            get { return fluidSamples; }
            set { fluidSamples = value; }
        }

        public IList GasSamples
        {
            get { return gasSamples; }
            set { gasSamples = value; }
        }

        public IList HydrocarbonSamples
        {
            get { return hydrocarbonSamples; }
            set { hydrocarbonSamples = value; }
        }
		#endregion
	}
}
