using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;
using RWeb.Diary.Interface;
using System.ComponentModel;
using Microsoft.Practices.CompositeUI;

namespace RWeb6.BO.Diary
{
	/// <summary>
	/// Represents a well diary.
	/// </summary>
	public class WellDiary : BOBaseGuid, IWellDiary, IDeleteable 
	{
        #region Constructor

        public WellDiary()
        {
        }

        #endregion

		#region Private Members

		private IWell well;
		private DateTime? eventDate;
		private DateTime? eventTime;
		private string eventDescription;
        private IWellDataFacade wellDataFacade;

		#endregion

		#region Accessors

        public IWell Well
        {
            get { return well; }
            set { well = value; }
        }

        public DateTime? EventDate
        {
            get 
            { 
                return eventDate; 
            }
            set 
            { 
                eventDate = value; 
            }
        }


        public DateTime? EventTime
        {
            get 
            { 
                return eventTime; 
            }
            set 
            {
                eventTime = value;
            }
        }

    [Browsable(true), DisplayName("Event Date / Time")]
    public DateTime? EventDateTime
    {
      get
      {
        if (eventDate == null || eventTime == null)
        {
          return null;
        }
        return new DateTime(eventDate.Value.Year, eventDate.Value.Month, eventDate.Value.Day, eventTime.Value.Hour, eventTime.Value.Minute, eventTime.Value.Second);
      }
      set
      {
        if (value == null)
        {
          eventDate = null;
          eventTime = null;
        }
        else
        {
          eventDate = value.Value.Date;
          eventTime = new DateTime(1900, 1, 1, value.Value.Hour, value.Value.Minute, value.Value.Second);
        }
      }
    }

        [Browsable(true), DisplayName("Event Description")]
        public string EventDescription
        {
            get { return eventDescription; }
            set { eventDescription = value; }
        }

		#endregion

        #region IDeleteable Members

        public void Delete()
        {
            string sessionKey = Guid.NewGuid().ToString();
            this.Delete(sessionKey);
            SessionManager.GetInstance().CloseSession(sessionKey);
        }

        public void Delete(string sessionKey)
        {
            wellDataFacade.Delete(sessionKey,this);
        }

        #endregion

        [ServiceDependency]
        public IWellDataFacade WellDataFacade
        {
            set { wellDataFacade = value; }
        }
    }
}
