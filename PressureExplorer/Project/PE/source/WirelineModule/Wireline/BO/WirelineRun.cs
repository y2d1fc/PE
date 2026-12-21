using System;
using System.Collections;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb.Wireline.Interface;
using RWeb.Infrastructure.Module;
using System.Collections.Generic;

namespace RWeb6.BO.Wireline
{
    /// <summary>
    /// Represents a wireline run.
    /// </summary>
    public class WirelineRun : BOBaseGuid, IWirelineRun, IObjectDeletable
    {
        #region Fields

        private WirelineSuite wirelineSuite;
        private string runNumber;
        private QtyMDepth logFromDepth;
        private QtyMDepth logToDepth;
        private QtyMDepth repeatFromDepth;
        private QtyMDepth repeatToDepth;
        private string comments;
        private DateTime? runDate;
        private string toolString;
        private DateTime? dateTimeOnBottom;
        private QtyTemperature maxBHT;
        private QtyMDepth maxBHTDepth;
        private bool isForHorner;
        private WirelineMud wirelineMud;
        private short sequence;
        private IList wirelineTool;
        private string runType;
        
        #endregion

        #region Constructors

        public WirelineRun()
        {
            logFromDepth = new QtyMDepth();
            logToDepth = new QtyMDepth();
            repeatFromDepth = new QtyMDepth();
            repeatToDepth = new QtyMDepth();
            maxBHT = new QtyTemperature();
            maxBHTDepth = new QtyMDepth();
        }

        public WirelineRun(WirelineSuite suite)
            : this()
        {
            wirelineSuite = suite;
        }

        #endregion

        #region Accessors

        [Browsable(false)]
        public IList WirelineTool
        {
            get { return wirelineTool; }
            set { wirelineTool = value; }
        }

        //[Follow()]
        public WirelineTool GetWirelineTool
        {
            get
            {
                if (wirelineTool == null)
                {
                    return null;
                }
                return (WirelineTool)wirelineTool[0];
            }
        }

        //[Follow()]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.WirelineRun)]
        public WirelineSuite WirelineSuite
        {
            get { return wirelineSuite; }
            set { wirelineSuite = value; }
        }

        //YFC 20260428 == Add Class LWDRun
        private LWDRun lwdRun;
        public LWDRun LWDRun
        {
            get { return lwdRun; }
            set { lwdRun = value; }
        }

        //private Guid vHoleId;
        //public Guid  VHoleId
        //{
        //    get { return vHoleId; }
        //    set { vHoleId = value; }
        //}

        [Primary(), DisplayName("Run Number"), Reference(FacadeType = typeof(WirelineFacade),MethodName = "GetAllWirelineRuns")]
        public string RunNumber
        {
            get { return runNumber; }
            set 
            { 
                runNumber = StringTruncate(value, 10); 
            }
        }

        [DisplayName("Log From Depth")]
        public QtyMDepth LogFromDepth
        {
            get { return logFromDepth; }
            set { logFromDepth = value; }
        }

        [DisplayName("Log To Depth")]
        public QtyMDepth LogToDepth
        {
            get { return logToDepth; }
            set { logToDepth = value; }
        }

        [DisplayName("Repeat From Depth")]
        public QtyMDepth RepeatFromDepth
        {
            get { return repeatFromDepth; }
            set { repeatFromDepth = value; }
        }

        [DisplayName("Repeat To Depth")]
        public QtyMDepth RepeatToDepth
        {
            get { return repeatToDepth; }
            set { repeatToDepth = value; }
        }

        [DisplayName("Comments")]
        public string Comments
        {
            get { return comments; }
            set { comments = value; }
        }

        [DisplayName("Run Date")]
        public DateTime? RunDate
        {
            get { return runDate; }
            set { runDate = value; }
        }

        [DisplayName("Tool String")]
        public string ToolString
        {
            get { return toolString; }
            set 
            { 
                toolString = StringTruncate(value, 75); 
            }
        }

        [DisplayName("Date Time on Bottom")]
        public DateTime? DateTimeOnBottom
        {
            get { return dateTimeOnBottom; }
            set { dateTimeOnBottom = value; }
        }

        [DisplayName("Max BHT")]
        public QtyTemperature MaxBHT
        {
            get { return maxBHT; }
            set { maxBHT = value; }
        }

        [DisplayName("Max BHT Depth")]
        public QtyMDepth MaxBHTDepth
        {
            get { return maxBHTDepth; }
            set { maxBHTDepth = value; }
        }

        [DisplayName("Is For Horner")]
        public bool IsForHorner
        {
            get { return isForHorner; }
            set { isForHorner = value; }
        }

        //[Follow()]
        public WirelineMud WirelineMud
        {
            get { return wirelineMud; }
            set { wirelineMud = value; }
        }

        [DisplayName("Sequence")]
        public short Sequence
        {
            get { return sequence; }
            set { sequence = value; }
        }

        [DisplayName("Run Type")]
        public string RunType
        {
            get { return runType; }
            set
            {
                runType = value;
            }
        }

        [WellIDLocator(ThrowOnGuidEmptyValue = false)]
        public Guid WellID
        {
            get
            {
                if (wirelineSuite == null)
                    return LWDRun.WellID;
                else
                    return WirelineSuite.WellID;
            }
        }
        #endregion

        #region Methods

        public override string ToString()
        {
            return runNumber;
        }

        public string GetFullyQualifiedWirelineRunName()
        {
            if (wirelineSuite == null)
            {
                string sideTrack = this.LWDRun.SideTrack.ToString();
                string well = this.LWDRun.SideTrack.Well.ToString();
                string project = this.LWDRun.SideTrack.Well.Project.ToString();
                return project + " " + well + " Run: " + this.ToString();
            }
            else
            {
                string suite = this.WirelineSuite.ToString();
                string sideTrack = this.WirelineSuite.SideTrack.ToString();
                string well = this.WirelineSuite.SideTrack.Well.ToString();
                string project = this.WirelineSuite.SideTrack.Well.Project.ToString();
                return project + " " + well + " Suite: " + suite + " Run: " + this.ToString();
            }
            
        }

        #endregion


        #region IObjectDeletable Members

        public bool CanBeDeleted()
        {
          return wirelineTool.Count == 0;
        }

        public void CascadeDelete(string sessionKey)
        {
          ObjectDeleter od = new ObjectDeleter();
          foreach (WirelineTool wt in wirelineTool)
          {
            od.CascadeDelete(sessionKey, wt);
          }
        }

        #endregion
      }
}
