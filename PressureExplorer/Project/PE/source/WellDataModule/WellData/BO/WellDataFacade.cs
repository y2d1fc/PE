using System;
using System.Collections;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.BO.Contractors;
using RWeb6.FW.Persistence;
using System.Collections.Generic;
using RWeb.WellData.Interface;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.EventBroker;
using RWeb6.BO.Diary;
using RWeb.Diary.Interface;

namespace RWeb6.BO.WellData
{
    /// <summary>
    /// Represents a facade for WellData assembly.
    /// </summary>
    /// <remarks>
    /// 19 Dec 2005 : Originally created by DI
    /// 20 Dec 2005 : Modified by DI, forward all method calls to DataAccess class
    /// 21 Dec 2005 : Modified by DI, no more using DataAcces class but three separate classes
    /// </remarks>    
    [Service(typeof(IWellDataFacade))]
    public class WellDataFacade : IWellDataFacade
    {
      [EventPublication(RWeb.WellData.Interface.Constants.EventTopicNames.WellCreated, PublicationScope.Global)]
        public event EventHandler<WellEventArgs> WellCreated;
      [EventPublication(RWeb.WellData.Interface.Constants.EventTopicNames.WellDeleting, PublicationScope.Global)]
        public event EventHandler<WellEventArgs> WellDeleting;

        #region Constants

        internal const int ModuleId = 1;

        #endregion

        #region Variables

        private readonly ObjectLoader objLoader = new ObjectLoader();
        private readonly CollectionLoader colLoader = new CollectionLoader();
        private readonly CommandFactory commandFactory = new CommandFactory();
        private readonly ObjectDeleter objDeleter = new ObjectDeleter();

        #endregion

        #region CRUD operations

        #region Load
        /// <summary>
        /// Return Well object by passing it's ID.
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="id">Well ID</param>
        /// <returns>Well object</returns>
        public IWell GetDataByID(string sessionKey, Guid id)
        {
            IWell well = (IWell)objLoader.Load(sessionKey, typeof(Well), id);

            // populate cost
            return well;
        }
 
        public IProject GetProjectByID(string sessionKey, Guid id)
        {
            IProject p = (IProject)objLoader.Load(sessionKey, typeof(Project), id);

            // populate cost
            return p;
        }
        public IProject GetProjectByName(string sessionKey, string projectName)
        {
            IProject p = (IProject)objLoader.Load(sessionKey, typeof(Project), "ProjectName", projectName);

            // populate cost
            return p;
        }

        public ISideTrack GetSideTrackByID(string sessionKey, Guid id)
        {
            ISideTrack st = (ISideTrack)objLoader.Load(sessionKey, typeof(SideTrack), id);

            // populate cost
            return st;
        }

        public IWellClassification GetWellClassificationByName(string sessionKey, string name)
        {
            return (IWellClassification)objLoader.Load(sessionKey, typeof(WellClassification), "ClassName", name);
        }
        #endregion

        #region GetCollection
        /// <summary>
        /// Return all well projects exist in database.
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <returns>Collection of well projects</returns>
        public IList GetAllProjects(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Project), "ProjectName");
        }
        public IList GetAllWells(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Well), "WellName");
        }

        public IWell GetWellByID(string sessionKey, Guid id)
        {
            IWell w = (IWell)objLoader.Load(sessionKey, typeof(Well), id);

            // populate cost
            return w;
        }

        public IList GetAllWellsByProject(string sessionKey, IProject project)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Well), "Project", project);
        }

        public IList GetAllWellsByProjectID(string sessionKey, Guid projectID)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Well), "Project.ID", projectID);
        }

        public IList GetAllDiaryByWell(string sessionKey, IWell well)
        {
            return colLoader.LoadCollection(sessionKey, typeof(WellDiary), "Well", well);
        }

        public IList GetAllSideTracks(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(SideTrack));
        }

        public IList GetAllSideTracksByWellID(string sessionKey, IWell well)
        {
            return colLoader.LoadCollection(sessionKey, typeof(SideTrack), "Well", well);
        }

        public ISideTrack GetMainSideTrack(string sessionKey, IWell well)
        {
            IList cols = colLoader.LoadCollection(sessionKey,
                                typeof(ISideTrack),
                                new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                                    {
                                        new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("Well.ID" , ((BOBaseGuid) well).ID)), 
                                        new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("WellType" , "Main"))},
                                         new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Descending, "WellType") 
                                    });
            if (cols == null || cols.Count < 1)
            {
                return null;
            }
            return cols[0] as SideTrack;
        }

        public IList GetAllWellElevations(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(WellElevation));
        }

        public IWellElevation GetWellElevationByName(string sessionKey, string name)
        {
            return (IWellElevation)objLoader.Load(sessionKey, typeof(WellElevation), "ElevationType", name);
        }

        public IList GetWellClassificationListByType(string sessionKey, WellClassificationType type)
        {
            return colLoader.LoadCollection(sessionKey, typeof(WellClassification), "ClassType", (Object)type.ToString());
        }
        public IList GetWellTypes(string sessionKey)
        {
            IList items = colLoader.LoadCollection(sessionKey, typeof(WellClassification), "ClassType", (Object)"H");
            if (items == null || items.Count < 1)
            {
                return new ArrayList();
            }

            IList list = new ArrayList();
            foreach (WellClassification wc in items)
            {
                list.Add(wc.ClassName);
            }
            return list;
        }

        public IList GetParentHoles(string sessionKey, IWell well)
        {
            IList items = colLoader.LoadCollection(sessionKey, typeof(SideTrack), "Well", well);
            if (items == null || items.Count < 1)
            {
                return new ArrayList();
            }

            IList list = new ArrayList();
            foreach (SideTrack st in items)
            {
                list.Add(st.WellType);
            }
            return list;
        }
        #endregion

        #region Save
        /// <summary>
        /// Persist an instance of Project object.
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="project">Project object to be persisted</param>
        /// <returns>Persisted Project object</returns>
        public Project Save(string sessionKey, Project project)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, project) as Project;
        }
        
        /// <summary>
        /// Persist an instance of Well object.
        /// </summary>
        /// <param name="sessionKey"></param>
        /// <param name="well">Well object to be persisted</param>
        /// <returns>Persisted Well object</returns>
        public IWell Save(string sessionKey, IWell well)
        {
          bool isNewWell = false;

          if (well.ID == Guid.Empty)
          {
            isNewWell = true;
          }

          if (isNewWell)
          {
            well = commandFactory.Execute(ActionNames.AddNewWell, this, sessionKey, well) as IWell;
          }
          else
          {
            well = (IWell)commandFactory.Execute(ActionNames.Save, this, sessionKey, well);
          }
          return well;

        }
       
        public ISideTrack Save(string sessionKey, ISideTrack sideTrack)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, sideTrack) as ISideTrack;
        }

        public IWellDiary Save(string sessionKey, IWellDiary diary)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, diary) as IWellDiary;
        }
        public object Save(string sessionKey, object diary)
        {
            return commandFactory.Execute(ActionNames.Save, this, sessionKey, diary);
        }
        #endregion

        #region Delete

        public void Delete(string sessionKey, ISideTrack sideTrack)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, sideTrack);
            objLoader.RefreshObject(sessionKey,((SideTrack) sideTrack).Well as BOBase);
        }

      public void CascadeDelete(string sessionKey, IWell well)
      {
        WellEventArgs e = new WellEventArgs();
        e.WellID = well.ID;

        commandFactory.Execute(ActionNames.CascadeDelete, this, sessionKey, well);
        objLoader.RefreshObject(sessionKey, ((Well)well).Project as BOBase);
      }
      
        public void Delete(string sessionKey, IProject project)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, project);
        }

        #endregion

        #region Refresh
        public void Refresh(string sessionKey,IWell well)
        {
            if (objLoader.Get<Well>(sessionKey, well.ID) != null)
            {
                objLoader.RefreshObject(sessionKey,well as BOBase);
            }
        }

        public void Refresh(string sessionKey,IProject project)
        {
            if (objLoader.Get<Project>(sessionKey, project.ID) != null)     
            {
                objLoader.RefreshObject(sessionKey,project as BOBase);
            }
        }
        #endregion
        
        public bool IsWellUnsaved(string sessionKey,IWell well)
        {
            ObjectLoader ol = new ObjectLoader();
            return ol.Get<Well>(sessionKey, well.ID) == null;
        }

        #endregion
    
        #region IWellDataFacade Members

        public IWell NewWell
        {
            get { return new Well(); }
        }

        public IProject NewProject
        {
            get { return new Project(); }
        }

        public ISideTrack NewSideTrack
        {
            get { return new SideTrack(); }
        }

        public IWellDiary NewWellDiary
        {
            get { return new WellDiary(); }
        }

        public void Delete(string sessionKey,object diary)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, diary);
        }

        #endregion

        #region Event Handlers

        public virtual void OnWellCreated(WellEventArgs eventArgs)
        {
          if (WellCreated != null)
          {
            WellCreated(this, eventArgs);
          }
        }

        public virtual void OnWellDeleting(WellEventArgs eventArgs)
        {
          if (WellDeleting != null)
          {
            WellDeleting(this, eventArgs);
          }
        }

        #endregion

        #region GeometryType

        public IList GetGeometryType(string sessionKey)
        {
            IList geometryType = colLoader.LoadCollection(sessionKey, typeof(GeometryTypes), "GeometryDescr");

            geometryType.RemoveAt(1);
            geometryType.RemoveAt(3);
            geometryType.RemoveAt(4);
            return geometryType;
        }

        public GeometryTypes GetGeometryType(string sessionKey,int geometryCode)
        {
            return (GeometryTypes)objLoader.Load(sessionKey,typeof(GeometryTypes), "GeometryTypeCode", geometryCode);
        }

        public GeometryTypes GetGeometryType(string sessionKey,string geometryCode)
        {
            GeometryTypes currentGeometry = (GeometryTypes)objLoader.Load(sessionKey,typeof(GeometryTypes), "GeometryDescr", geometryCode);
            return currentGeometry;

        }
        #endregion

        public IList GetAllContratorTypeLink(string sessionKey, ContractorTypeLink contractorTypeLink)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Well), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
            {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("ContractorTypeLink.ID" , contractorTypeLink.ID))},
                 new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "ContractorTypeLink.ID") }
            );
        }

        public bool HasSavePermission(string sessionKey, object obj)
        {
            return commandFactory.CanExecute(ActionNames.Save, this, sessionKey, obj);
        }
    }
}

