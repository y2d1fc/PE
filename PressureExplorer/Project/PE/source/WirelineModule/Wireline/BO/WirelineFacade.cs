using System;
using System.Collections;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Persistence;
using RWeb6.BO.WellData;
using RWeb.WellData.Interface;
using RWeb.Wireline.Interface;
using Microsoft.Practices.CompositeUI;
using RWeb6.BO.Contractors;
using System.Collections.Generic;
using log4net;

namespace RWeb6.BO.Wireline
{
    /// <summary>
    /// Represents a business facade for Wireline module.
    /// </summary>
    [Service(typeof(IWirelineFacade))]
    public class WirelineFacade : IWirelineFacade
    {
        #region Logging
        //ARS-20120103
        private static readonly ILog logger = LogManager.GetLogger(typeof(WirelineFacade));
        #endregion

        internal const int ModuleId = 4;
        private readonly ObjectLoader objLoader = new ObjectLoader();
        private readonly CommandFactory commandFactory = new CommandFactory();

        #region Get data by it's Id

        public WirelineSuite GetWirelineSuiteByID(string sessionKey, Guid id)
        {
            ObjectLoader ol = new ObjectLoader();
            WirelineSuite ws = (WirelineSuite)ol.Load(sessionKey,typeof(WirelineSuite), id);

            return ws;
        }

        public WirelineEventCode GetWirelineEventCodeByID(string sessionKey, Guid id)
        {
            WirelineEventCode wec = (WirelineEventCode)objLoader.Load(sessionKey, typeof(WirelineEventCode), id);
            return wec;
        }

        public WirelineLogCode GetWirelineLogCodeByID(string sessionKey, Guid id)
        {
            WirelineLogCode wlc = (WirelineLogCode)objLoader.Load(sessionKey, typeof(WirelineLogCode), id);
            return wlc;
        }

        public WirelineMud GetWirelineMudByID(string sessionKey, Guid id)
        {
            WirelineMud wm = (WirelineMud)objLoader.Load(sessionKey, typeof(WirelineMud), id);
            return wm;
        }

        // WirelineOperation has been merged to RWeb6.Diary.Diary class

        //public WirelineOperation GetWirelineOperationByID(Guid id)
        //{
        //    ObjectLoader ol = new ObjectLoader();
        //    WirelineOperation wo = (WirelineOperation)ol.Load(typeof(WirelineOperation), id);

        //    return wo;
        //}

        public WirelineRun GetWirelineRunByID(string sessionKey, Guid id)
        {
#if DEBUG
            logger.Info("Entering method " + "WirelineRun.GetWirelineRunByID");  //ARS-20120301
#endif
          //Need to use get because of the PressureDepthSeries.cs class calls
            WirelineRun wr = objLoader.Get<WirelineRun>(sessionKey, id);
#if DEBUG
            logger.Info("Exiting method " + "WirelineRun.GetWirelineRunByID");  //ARS-20120301
#endif
            return wr;
        }

        //YFC-20260220 Add Get LWD Run By Id
        public LWDRun GetLWDRunByID(string sessionKey, Guid id)
        {
#if DEBUG
            logger.Info("Entering method " + "LWDRun.GetLWDRunByID");  //YFC-20260220
#endif
            //Need to use get because of the PressureDepthSeries.cs class calls
            LWDRun wr = objLoader.Get<LWDRun>(sessionKey, id);
#if DEBUG
            logger.Info("Exiting method " + "LWDRun.GetLWDRunByID");  //YFC-20260220
#endif
            return wr;
        }

        public WirelineTool GetWirelineToolByID(string sessionKey, Guid id)
        {
            WirelineTool wt = (WirelineTool)objLoader.Load(sessionKey, typeof(WirelineTool), id);
            return wt;
        }


        //YFC-20260220 Add Get LWD Tool By Id
        public LWDTool GetLWDToolByID(string sessionKey, Guid id)
        {
            LWDTool wt = (LWDTool)objLoader.Load(sessionKey, typeof(LWDTool), id);
            return wt;
        }

        #endregion

        #region Get collection of objects

        public IList GetAllWirelineSuites(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineSuite));
        }

        public IList GetAllWirelineSuitesBySideTrack(string sessionKey, ISideTrack sideTrack)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineSuite), "SideTrack", sideTrack);
        }

        public IList GetAllLWDRunBySideTrack(string sessionKey, ISideTrack sideTrack)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(LWDRun), "SideTrack", sideTrack);
        }

        //YFC 20260422 == Add Get Wireline Run By Sidetrack
        public IList GetAllWirelineRunBySideTrack(string sessionKey, ISideTrack sideTrack)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineRun), "SideTrack", sideTrack);
        }

        public IList GetAllWirelineEventCodes(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineEventCode));
        }

        public IList GetAllWirelineLogCodes(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineLogCode));
        }

        public IList GetAllWirelineMuds(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineMud));
        }

        public IList GetAllWirelineOperations(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineOperation));
        }

        public IList GetAllWirelineRuns(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineRun));
        }

        public IList GetAllLWDRuns(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(LWDRun));
        }

        public IList GetAllWirelineRunsByWirelineSuite(string sessionKey, WirelineSuite wirelineSuite)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineRun), "WirelineSuite", wirelineSuite);
        }

        public IList GetAllWirelineToolByWirelineRun(string sessionKey, WirelineRun wirelineRun)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineTool), "WirelineRun", wirelineRun);
        }

        //YFC 20260223 == Edit LWD Tool Data
        public IList GetAllLWDToolByLWDRun(string sessionKey, LWDRun lwdRun)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(LWDTool), "LWDRun", lwdRun);
        }

        public IList GetAllWirelineTools(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(WirelineTool));
        }

        public IList GetAllWirelineRunsByWell(string sessionKey,IWell well)
        {
            IList sideTracks = new WellDataFacade().GetAllSideTracksByWellID(sessionKey, well);
            IList suites = new ArrayList();
            foreach (ISideTrack st in sideTracks)
            {
                IList data = new WirelineFacade().GetAllWirelineSuitesBySideTrack(sessionKey, st);
                foreach (WirelineSuite suite in data)
                    suites.Add(suite);
            }
            IList runs = new ArrayList();
            foreach (WirelineSuite suite in suites)
            {
                IList data = new WirelineFacade().GetAllWirelineRunsByWirelineSuite(sessionKey, suite);
                foreach (WirelineRun run in data)
                    runs.Add(run);
            }
            return runs;
        }

        public IList GetAllWirelineRunsByWellID(string sessionKey,Guid wellID)
        {
            IWell well = new WellDataFacade().GetWellByID(sessionKey, wellID);
            return GetAllWirelineRunsByWell(sessionKey, well);
        }

        public IList GetAllWirelineRunsByProject(string sessionKey,IProject project)
        {
            IList wells = new WellDataFacade().GetAllWellsByProject(sessionKey, project);

            IList sideTracks = new ArrayList();
            foreach (IWell well in wells)
            {
                IList data = new WellDataFacade().GetAllSideTracksByWellID(sessionKey, well);
                foreach (ISideTrack st in data)
                    sideTracks.Add(st);
            }

            IList suites = new ArrayList();
            foreach (ISideTrack st in sideTracks)
            {
                IList data = new WirelineFacade().GetAllWirelineSuitesBySideTrack(sessionKey, st);
                foreach (WirelineSuite suite in data)
                    suites.Add(suite);
            }
            IList runs = new ArrayList();
            foreach (WirelineSuite suite in suites)
            {
                IList data = new WirelineFacade().GetAllWirelineRunsByWirelineSuite(sessionKey, suite);
                foreach (WirelineRun run in data)
                    runs.Add(run);
            }

            return runs;
        }

        public IList GetAllWirelineRunsByProjectID(string sessionKey,Guid projectID)
        {
            IProject project = new WellDataFacade().GetProjectByID(sessionKey, projectID);
            return GetAllWirelineRunsByProject(sessionKey, project);
        }

        public IList GetAllContratorTypeLink(string sessionKey, ContractorTypeLink contractorTypeLink)
        {
            CollectionLoader colLoader = new CollectionLoader();
            return colLoader.LoadCollection(sessionKey, typeof(WirelineSuite), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
            {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("ContractorTypeLink.ID" , contractorTypeLink.ID))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "ContractorTypeLink.ID") }
            );
        }

        #endregion

        #region Save

        public WirelineSuite Save(string sessionKey,WirelineSuite wirelineSuite)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineSuite) as WirelineSuite;
        }

        public WirelineEventCode Save(string sessionKey,WirelineEventCode wirelineEventCode)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineEventCode) as WirelineEventCode;
        }

        public WirelineLogCode Save(string sessionKey, WirelineLogCode wirelineLogCode)
        {
          return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineLogCode) as WirelineLogCode;
        }

        public WirelineMud Save(string sessionKey, WirelineMud wirelineMud)
        {
          return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineMud) as WirelineMud;
        }

        public WirelineOperation Save(string sessionKey, WirelineOperation wirelineOperation)
        {
          return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineOperation) as WirelineOperation;
        }

        public WirelineRun Save(string sessionKey, WirelineRun wirelineRun)
        {
          return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineRun) as WirelineRun;
        }

        public WirelineTool Save(string sessionKey, WirelineTool wirelineTool)
        {
          return commandFactory.Execute(ActionNames.Save, this, sessionKey, wirelineTool) as WirelineTool;
        }

        //YFC20260223 == Add Method Save for LWD Tool
        public LWDTool Save(string sessionKey, LWDTool lwdTool)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, lwdTool) as LWDTool;
        }

        //YFC20260223 == Add Method Save for LWD Run
        public LWDRun Save(string sessionKey, LWDRun lwdRun)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, lwdRun) as LWDRun;
        }

        public bool HasSavePermission(string sessionKey, object obj)
        {
          return commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj);
        }

        #endregion

        #region Delete

        public void Delete(string sessionKey, WirelineSuite wirelineSuite)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineSuite);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, wirelineSuite.SideTrack as BOBase);
        }

      public void CascadeDelete(string sessionKey, WirelineSuite wirelineSuite)
      {
        commandFactory.Execute(ActionNames.CascadeDelete, this, sessionKey, wirelineSuite);

        ObjectLoader ol = new ObjectLoader();
        ol.RefreshObject(sessionKey, wirelineSuite.SideTrack as BOBase);
      }

      public void CascadeDelete(string sessionKey, WirelineRun wirelineRun)
      {
        commandFactory.Execute(ActionNames.CascadeDelete, this, sessionKey, wirelineRun);

        ObjectLoader ol = new ObjectLoader();
        ol.RefreshObject(sessionKey, wirelineRun.WirelineSuite);
      }
          
        public void Delete(string sessionKey, WirelineEventCode wirelineEventCode)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineEventCode);
        }

        public void Delete(string sessionKey, WirelineLogCode wirelineLogCode)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineLogCode);
        }

        public void Delete(string sessionKey, WirelineMud wirelineMud)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineMud);
        }

        public void Delete(string sessionKey, WirelineOperation wirelineOperation)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineOperation);
        }

        public void Delete(string sessionKey, Object obj)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, obj);

            //ObjectDeleter od = new ObjectDeleter();
            //od.DeleteObject(sessionKey, obj);
        }

        public void Delete(string sessionKey, WirelineRun wirelineRun)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineRun);

            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, wirelineRun.WirelineSuite);
        }

        public void Delete(string sessionKey, WirelineTool wirelineTool)
        {
          commandFactory.Execute(ActionNames.Delete, this, sessionKey, wirelineTool);
        }

        #endregion

        #region Refresh

        public void Refresh(string sessionKey, WirelineRun wirelineRun)
        {
            ObjectLoader ol=new ObjectLoader();
            ol.RefreshObject(sessionKey,wirelineRun);
        }

        public void Refresh(string sessionKey, WirelineSuite suite)
        {
            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey,suite);
        }

        //YFC20260219 Add Refresh Wireline Tool
        public void Refresh(string sessionKey, WirelineTool wirelineTool)
        {
            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, wirelineTool);
        }

        //YFC20260219 Add Refresh LWD Tool
        public void Refresh(string sessionKey, LWDTool lwdTool)
        {
            ObjectLoader ol = new ObjectLoader();
            ol.RefreshObject(sessionKey, lwdTool);
        }

        #endregion
    }
}
