using System;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;


namespace RWeb6.BO.Wireline
{
	/// <summary>
	/// Summary description for WirelineOperation.
	/// </summary>
	public class WirelineOperation : BOBaseGuid
	{
		#region Private Members
		private WirelineRun wirelineRun;
		private WirelineEventCode wirelineEventCode;
		private DateTime? eventDateTimeFrom;
		private DateTime? eventTimeFrom;
		private DateTime? eventDateTo;
		private DateTime? eventTimeTo;
		private QtyElapsedTime elapsedTime;
		private string eventDesc;
		#endregion

        #region Constructor

        public WirelineOperation()
		{
			//
			// TODO: Add constructor logic here
			//
        }

        #endregion

        #region Accessors

        public WirelineRun WirelineRun
		{
			set { wirelineRun = value; }
			get { return wirelineRun; }
		}

		public WirelineEventCode WirelineEventCode
		{
			set { wirelineEventCode = value; }
			get { return wirelineEventCode; }
		}

		public DateTime? EventDateTimeFrom
		{
			set { eventDateTimeFrom = value; }
			get { return eventDateTimeFrom; }
		}

		public DateTime? EventTimeFrom
		{
			set { eventTimeFrom = value; }
			get { return eventTimeFrom; }
		}

		public DateTime? EventDateTo
		{
			set { eventDateTo = value; }
			get { return eventDateTo; }
		}

		public DateTime? EventTimeTo
		{
			set { eventTimeTo = value; }
			get { return eventTimeTo; }
		}

		public QtyElapsedTime ElapsedTime
		{
			set { elapsedTime = value; }
			get { return elapsedTime; }
		}

		public string EventDescription
		{
			set { eventDesc = value; }
			get { return eventDesc; }
		}


        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                return WirelineRun.WellID;
            }
        }
		#endregion
	}
}
