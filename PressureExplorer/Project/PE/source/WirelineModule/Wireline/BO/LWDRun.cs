using System;
using System.Collections;
using RWeb.Infrastructure.Security.Authorization.Interface;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;
using RWeb.Wireline.Interface;
using RWeb.Infrastructure.Module;
using RWeb.WellData.Interface;
using System.Collections.Generic;

namespace RWeb6.BO.Wireline
{
    public class LWDRun : BOBaseGuid, ILWDRun
    {
        #region Private members
        private ISideTrack sideTrack;
        //private LWDMud lwdMud;
        private DateTime? serviceDate;
        private int? runNo;
        private string scRunNo;
        private string toolStringDesc;
        private string engineers;
        private string comments;
        private string witnesses;
        private QtyLength maxCircBHT;
        private QtyLength lwdCsgShoe;
        private QtyLength lwdpipTag;
        private IList lwdTool;
        private Guid wellID;
        
        #endregion
        
        #region Constructors

        public LWDRun()
        {
            maxCircBHT = new QtyLength();
            lwdCsgShoe = new QtyLength();
            lwdpipTag = new QtyLength();
        }

        public LWDRun(ISideTrack sideTrack)
            : this()
        {
          this.sideTrack = sideTrack;
        }

        #endregion

        #region Accessors



        [Browsable(false)]
        public IList LWDTool
        {
            get { return lwdTool; }
            set { lwdTool = value; }
        }

        //[Follow()]
        public LWDTool GetLWDTool
        {
            get
            {
                if (lwdTool == null)
                {
                    return null;
                }
                return (LWDTool)lwdTool[0];
            }
        }

        [Follow()]
        [Bridge(RWeb.Infrastructure.Interface.Constants.BridgeNames.LWDRun)]
        public ISideTrack SideTrack
        {
            get { return sideTrack; }
            set { sideTrack = value; }
        }

        [DisplayName("WellID")]
        public Guid WellID
        {
            get { return wellID; }
            set { wellID = value; }
        }

        //[DisplayName("MUD DATA")]
        //public LWDMud LWDMud
        //{
        //    get { return lwdMud; }
        //    set { lwdMud = value; }
        //}

        
        [Primary(), DisplayName("RunNo"), Reference(FacadeType = typeof(WirelineFacade), MethodName = "GetAllLWDRuns")]
        public int? RunNo
        {
            get { return runNo ; }
            set
            {
                runNo = value;
            }
        }

        [DisplayName("ServiceDate")]
        public DateTime? ServiceDate
        {
            get { return serviceDate; }
            set { serviceDate = (value.HasValue) ? value.Value.Date : value; }
        }

        
        [DisplayName("SCRunNo")]
        public string SCRunNo
        {
            get { return scRunNo; }
            set { scRunNo = value; }
        }

        [DisplayName("ToolStringDesc")]
        public string ToolStringDesc
        {
            get { return toolStringDesc; }
            set { toolStringDesc = value; }
        }

        [DisplayName("Engineers")]
        public string Engineers
        {
            get { return engineers; }
            set { engineers = value; }
        }

        [DisplayName("Comments")]
        public string Comments
        {
            get { return comments; }
            set { comments = value; }
        }

        [DisplayName("Witnesses")]
        public string Witnesses
        {
            get { return witnesses; }
            set { witnesses = value; }
        }

        [DisplayName("MaxCircBHT")]
        public QtyLength MaxCircBHT
        {
            get { return maxCircBHT; }
            set { maxCircBHT = value; }
        }

        [DisplayName("LWDCsgShoe")]
        public QtyLength LWDCsgShoe
        {
            get { return lwdCsgShoe; }
            set { lwdCsgShoe = value; }
        }

        [DisplayName("LWDpipTag")]
        public QtyLength LWDpipTag
        {
            get { return lwdpipTag; }
            set { lwdpipTag = value; }
        }

        

        //[WellIDLocator(ThrowOnGuidEmptyValue = false)]
        //public Guid WellID
        //{
        //    get
        //    {
        //        return sideTrack.Well.ID;
        //    }
        //}

        
        #endregion

        #region Methods

        //public override string ToString()
        //{
        //    return runNo.ToString();
        //}

        //public string GetFullyQualifiedWirelineRunName()
        //{
        //    string sideTrack = this.SideTrack.ToString();
        //    string well = this.SideTrack.Well.ToString();
        //    string project = this.SideTrack.Well.Project.ToString();
        //    return project + " " + well + " Suite: 0 Run: " + this.ToString();
        //}

        #endregion

        
    }
}
