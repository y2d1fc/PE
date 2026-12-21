using System;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb6.FW.Units;
using RWeb.Diary.Interface;
using System.ComponentModel;
using RWeb.Wireline.Interface;

namespace RWeb6.BO.WellData
{
	/// <summary>
	/// Represents a diary.
	/// </summary>
	public class WellDiary : BOBaseGuid, IWellDiary
    {
        #region Private Fields

        private IWell well;
        private DateTime? eventDate;
        private DateTime? eventTime;
        private string eventDescription;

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


    }
}
