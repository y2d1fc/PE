using System;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb6.FW.Units;
using RWeb.Diary.Interface;
using System.ComponentModel;
using RWeb.Wireline.Interface;

namespace RWeb6.BO.Diary
{
	/// <summary>
	/// Represents a diary.
	/// </summary>
	public class Diary : BOBaseGuid, IDiary
    {
        #region Private Fields

        private IWell well;
        private DateTime? eventDate;
        private DateTime? eventTime;
        private string eventDescription;

        private IWirelineRun wirelineRun;
        private IWirelineEventCode wirelineEventCode;
        private DateTime? eventDateTimeFrom;
        private DateTime? eventTimeFrom;
        private DateTime? eventDateTo;
        private DateTime? eventTimeTo;
        private QtyElapsedTime elapsedTime;
        private string eventDesc;

        #endregion

        #region IWellDiary Members

        public IWell Well
        {
            get { return well; }
            set { well = value; }
        }

        [Browsable(true), DisplayName("Date")]
        public DateTime? EventDate
        {
            get { return eventDate; }
            set { eventDate = value; }
        }

        [Browsable(true), DisplayName("Event Time")]
        public DateTime? EventTime
        {
            get { return eventTime; }
            set { eventTime = value; }
        }

        [Browsable(true), DisplayName("Event Description")]
        public string EventDescription
        {
            get { return eventDescription; }
            set {eventDescription = value; }
        }

        #endregion

        #region IWirelineOperation Members

        public IWirelineRun WirelineRun
        {
            get { return wirelineRun; }
            set { wirelineRun = value; }
        }

        [Browsable(false), DisplayName("Event Code")]
        public IWirelineEventCode WirelineEventCode
        {
            get { return wirelineEventCode; }
            set { wirelineEventCode = value; }
        }

        [Browsable(true), DisplayName("Date From")]
        public DateTime? EventDateTimeFrom
        {
            get { return eventDateTimeFrom; }
            set { eventDateTimeFrom = value; }
        }

        [Browsable(true), DisplayName("Time From")]
        public DateTime? EventTimeFrom
        {
            get { return eventTimeFrom; }
            set { eventTimeFrom = value; }
        }

        [Browsable(true), DisplayName("Date To")]
        public DateTime? EventDateTo
        {
            get { return eventDateTo; }
            set { eventDateTo = value; }
        }

        [Browsable(true), DisplayName("Time To")]
        public DateTime? EventTimeTo
        {
            set { eventTimeTo = value; }
            get { return eventTimeTo; }
        }

        //public QtyElapsedTime ElapsedTime
        //{
        //    set { elapsedTime = value; }
        //    get { return elapsedTime; }
        //}

        [Browsable(true), DisplayName("Event Desc")]
        public string EventDesc
        {
            set { eventDesc = value; }
            get { return eventDesc; }
        }

        #endregion
    }
}
