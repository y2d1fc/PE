using System;
using System.ComponentModel;
using FW.Persistence.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb6.FW.AttributeHandler;

namespace RWeb6.BO.Geology
{

    [TypeConverter(typeof(FormationTopConverter)), Serializable]
    public class FormationTop : BOBaseGuid, IDeleteable
	{
		#region Private members

		private ISideTrack sideTrack;
		private UserSet userSet;
        private Basin basin;

		private int sequence;
        
 		private string formationAge;
		private QtyElapsedTime twt;
		private string seismicEvent;
		private Formation formation;
		private QtyMDepth depthPrognosisMD;
		private QtyTVDepth depthPrognosisTVD;
		private QtyMDepth actualPrognosisMD;
		private QtyTVDepth actualPrognosisTVD;
		private QtyTVDepth thicknessTVT;
		private QtyMDepth thicknessMD;
		private string picksBasedOn;
		private string comments;
		private double showFormationLabel;
		private double showDepthLine;
        private int formationID;
        private int basinID;
        private static GeologyFacade facade = null;
        //private static BasinFacade bFacade = null;
        

		#endregion

		#region Constructor

		public FormationTop()
		{
			twt = new QtyElapsedTime();
			depthPrognosisMD = new QtyMDepth();
			depthPrognosisTVD = new QtyTVDepth();
			actualPrognosisMD = new QtyMDepth();
			actualPrognosisTVD = new QtyTVDepth();
			thicknessTVT = new QtyTVDepth();
			thicknessMD = new QtyMDepth();
		}

		#endregion

		#region Accessors

        [Follow()]
        [DisplayName("SideTrack"), Browsable(true)]
		public ISideTrack SideTrack
		{
			get { return sideTrack; }
			set { sideTrack = value; }
		}
		public UserSet UserSet
		{
			get { return userSet; }
			set { userSet = value; }
		}
		public int Sequence
		{
			get { return sequence; }
			set { sequence = value; }
		}

        
		public string FormationAge
		{
			get { return formationAge; }
			set { formationAge = value; }
		}		
		public QtyElapsedTime TWT
		{
			get { return twt; }
			set { twt = value; }
		}
		public string SeismicEvent
		{
			get { return seismicEvent; }
			set { seismicEvent = value; }
		}

        public int FormationID
        {
            get { return formationID; }
            set { formationID = value; }
        }
        public int BasinID
        {
            get { return basinID; }
            set { basinID = value; }
        }

        [Follow(),DisplayName("Formation Name"), Browsable(true)]
		public Formation Formation
		{
			get 
            {
                if (facade == null)
                    facade = new GeologyFacade();

                if (formation == null)
                {
                    string _sessionkey = Guid.NewGuid().ToString();
                    formation = facade.GetFormation(_sessionkey, basinID, formationID);
                    SessionManager.GetInstance().CloseSession(_sessionkey);
                }
                return formation;
            }
			set 
            {
                formation = value;       
                formationID = value.ID;
                basinID = value.BasinID;
            }
		}

        [Follow(),DisplayName("Basin"), Browsable(true)]
        public Basin Basin
        {
            get 
            {
                //TODO: check init?
                string _sessionkey = Guid.NewGuid().ToString();
                Guid dataSourceID = facade.GetDataSourceID(_sessionkey);
                if (facade == null)
                    facade = new GeologyFacade();
                if (basin == null)
                {
                    basin = GeologyFacade.GetBasinFormationTops(_sessionkey, dataSourceID, basinID);
                }
                SessionManager.GetInstance().CloseSession(_sessionkey);
                return basin;
            }
            set 
            { 
                basin = value;
                basinID = value.ID;

            }
           
        }

        [DisplayName("Prognosed Depth MDRT"), Category("Prognosed Depth"), Browsable(true)]
		public QtyMDepth DepthPrognosisMD
		{
			get 
            { 
                return depthPrognosisMD; 
            }
			set 
            { 
                depthPrognosisMD = value; 
            }
		}

        [DisplayName("Prognosed Depth TVDRT"), Category("Prognosed Depth"), Browsable(true)]
		public QtyTVDepth DepthPrognosisTVD
		{
			get { return depthPrognosisTVD; }
			set { depthPrognosisTVD = value; }
		}

        [DisplayName("Actual Depth MDRT"), Category("Actual Depth"), Browsable(true)]
		public QtyMDepth ActualPrognosisMD
		{
			get { return actualPrognosisMD; }
			set { actualPrognosisMD = value; }
		}

        [DisplayName("Actual Depth TVDRT"), Category("Actual Depth"), Browsable(true)]
		public QtyTVDepth ActualPrognosisTVD
		{
			get { return actualPrognosisTVD; }
			set { actualPrognosisTVD = value; }
		}

        [DisplayName("Thickness TVT"), Category("Thickness"), Browsable(true)]
		public QtyTVDepth ThicknessTVT
		{
			get { return thicknessTVT; }
			set { thicknessTVT = value; }
		}

        [DisplayName("Thickness MD"), Category("Thickness"), Browsable(true)]
		public QtyMDepth ThicknessMD
		{
			get { return thicknessMD; }
			set { thicknessMD = value; }
		}

        [DisplayName("Picks Based On"), Browsable(true)]
		public string PicksBasedOn
		{
			get { return picksBasedOn; }
			set { picksBasedOn = value; }
		}

        [DisplayName("Comments"), Browsable(true)]
		public string Comments
		{
			get { return comments; }
			set { comments = value; }
		}

        
        //[DisplayName("Show Formation Label"), Browsable(true)]
        [Browsable(false)]
		public double ShowFormationLabel
		{
			get { return showFormationLabel; }
			set { showFormationLabel = value; }
		}

        [DisplayName("Show Formation Label"), Browsable(true)]
        public bool ShowFormationLabelOnGrid
        {
            get 
            {
                return showFormationLabel != 0;
            }
            set {
                showFormationLabel = value ? 1 : 0;
            }
        }

        
        //[DisplayName("Show Depth Line"), Browsable(true)]
        [Browsable(false)]
		public double ShowDepthLine
		{
			get { return showDepthLine; }
			set { showDepthLine = value; }
		}

        [DisplayName("Show Depth Line"), Browsable(true)]
        public bool ShowDepthLineOnGrid
        {
            get
            {
                return showDepthLine != 0;
            }
            set {
                showDepthLine = value ? 1 : 0;
            }
        }

		#endregion

        public override string ToString()
        {
            //string basinName = basin == null ? "N/A" : basin.BasinName;
            string formationName = Formation == null ? "N/A" : Formation.FormationName;
            //return basinName + " - " + formationName;
            return formationName;
        }

        #region IDeleteable Members

        public void Delete()
        {
            string sessionKey = Guid.NewGuid().ToString();
            this.Delete(sessionKey);
            SessionManager.GetInstance().CloseSession(sessionKey);
        }

        public void Delete(string sessionKey)
        {
            try
            {
                GeologyFacade pf = new GeologyFacade();
                pf.Delete(sessionKey, this);
            }
            catch (Exception)
            {
                throw new Exception("Object couldn't be deleted.");
            }
        }

        #endregion
    }
}
