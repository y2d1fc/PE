using System;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Text;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;

namespace RWeb6.BO.Wireline
{
    public class RunViewFull : BOBaseGuid
    {
        //private Guid wrAuto;
        private string runType;
        private Guid? whAuto;
        private string run_Number;
        private double? log_From_Depth;
        private double? log_To_Depth;
        private double? repeat_From_Depth;
        private double? repeat_To_Depth;
        private string wl_Comments;
        private DateTime? run_Date;
        private string tool_String;
        private DateTime? date_Time_On_Bottom;
        private double? max_BHT;
        private double? maxBHTDepth;
        private bool? useForHorner;
        private Guid? wmAuto;
        private short? seq;
        private Guid? wirelineRunClassId;
        private Guid? wirelineRunSubClassId;

        private Guid? lwdHeader_ID;
        private Guid? well_ID;
        private Guid? hole_ID;
        private Guid? mudData_ID;
        private DateTime? serviceDate;
        private Guid? serviceCo_ID;
        private string scRunNo;
        private string toolString_Desc;
        private Guid? bitRun_ID;
        private double? maxCircBHT;
        private double? lwdCsgShoe;
        private double? lwdpipTag;
        private string engineers;
        private string lwd_Comments;
        private Guid? createdBy;
        private DateTime? dateCreated;
        private Guid? editedBy;
        private DateTime? dateEdited;
        private string witnesses;
        private ISideTrack sideTrack;


        // ============================================================
        // COMMON (Shared ID)
        // ============================================================
        //public virtual Guid WRAuto { get { return wrAuto; } set { wrAuto = value; } }
        public virtual string RunType { get { return runType; } set { runType = value; } }   // "WIRELINE" or "LWD"
        public virtual string RunNumber { get { return run_Number; } set { run_Number = value; } }
        public virtual ISideTrack SideTrack
        {
            get { return sideTrack; }
            set { sideTrack = value; }
        }

        // ============================================================
        // WIRELINE RUN FIELDS
        // ============================================================
        public virtual Guid? WHAuto { get { return whAuto; } set { whAuto = value; } }
        public virtual double? Log_From_Depth { get { return log_From_Depth; } set { log_From_Depth = value; } }
        public virtual double? Log_To_Depth { get { return log_To_Depth; } set { log_To_Depth = value; } }
        public virtual double? Repeat_From_Depth { get { return repeat_From_Depth; } set { repeat_From_Depth = value; } }
        public virtual double? Repeat_To_Depth { get { return repeat_To_Depth; } set { repeat_To_Depth = value; } }
        public virtual string WL_Comments { get { return wl_Comments; } set { wl_Comments = value; } }
        public virtual DateTime? Run_Date { get { return run_Date; } set { run_Date = value; } }
        public virtual string Tool_String { get { return tool_String; } set { tool_String = value; } }
        public virtual DateTime? Date_Time_On_Bottom { get { return date_Time_On_Bottom; } set { date_Time_On_Bottom = value; } }
        public virtual double? Max_BHT { get { return max_BHT; } set { max_BHT = value; } }
        public virtual double? MaxBHTDepth { get { return maxBHTDepth; } set { maxBHTDepth = value; } }
        public virtual bool? UseForHorner { get { return useForHorner; } set { useForHorner = value; } }
        public virtual Guid? WMAuto { get { return wmAuto; } set { wmAuto = value; } }
        public virtual short? Seq { get { return seq; } set { seq = value; } }
        public virtual Guid? WirelineRunClassId { get { return wirelineRunClassId; } set { wirelineRunClassId = value; } }
        public virtual Guid? WirelineRunSubClassId { get { return wirelineRunSubClassId; } set { wirelineRunSubClassId = value; } }

        // ============================================================
        // LWD HEADER FIELDS
        // ============================================================
        public virtual Guid? LWDHeader_ID { get { return lwdHeader_ID; } set { lwdHeader_ID = value; } }
        public virtual Guid? Well_ID { get { return well_ID; } set { well_ID = value; } }
        public virtual Guid? Hole_ID { get { return hole_ID; } set { hole_ID = value; } }
        public virtual Guid? MudData_ID { get { return mudData_ID; } set { mudData_ID = value; } }
        public virtual DateTime? ServiceDate { get { return serviceDate; } set { serviceDate = value; } }
        public virtual Guid? ServiceCo_ID { get { return serviceCo_ID; } set { serviceCo_ID = value; } }
        public virtual string SCRunNo { get { return scRunNo; } set { scRunNo = value; } }
        public virtual string ToolString_Desc { get { return toolString_Desc; } set { toolString_Desc = value; } }
        public virtual Guid? BitRun_ID { get { return bitRun_ID; } set { bitRun_ID = value; } }
        public virtual double? MaxCircBHT { get { return maxCircBHT; } set { maxCircBHT = value; } }
        public virtual double? LWDCsgShoe { get { return lwdCsgShoe; } set { lwdCsgShoe = value; } }
        public virtual double? LWDpipTag { get { return lwdpipTag; } set { lwdpipTag = value; } }
        public virtual string Engineers { get { return engineers; } set { engineers = value; } }
        public virtual string LWD_Comments { get { return lwd_Comments; } set { lwd_Comments = value; } }
        public virtual Guid? CreatedBy { get { return createdBy; } set { createdBy = value; } }
        public virtual DateTime? DateCreated { get { return dateCreated; } set { dateCreated = value; } }
        public virtual Guid? EditedBy { get { return editedBy; } set { editedBy = value; } }
        public virtual DateTime? DateEdited { get { return dateEdited; } set { dateEdited = value; } }
        public virtual string Witnesses { get { return witnesses; } set { witnesses = value; } }

        // ============================================================
        // Helper properties (optional)
        // ============================================================
        public virtual bool IsWireline { get { return runType == "WIRELINE"; } }
        public virtual bool IsLWD { get { return runType == "LWD"; } }
        
    }
}
