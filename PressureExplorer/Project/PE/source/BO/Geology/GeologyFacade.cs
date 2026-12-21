using System;
using System.Collections;
using RWeb6.FW.Persistence;
using RWeb6.FW.Administration;
using System.Collections.Generic;

using RWeb.WellData.Interface;
//20090119: Pull DGR into PE
//using RWeb6.DailyGeologicalReport.Interface;

namespace RWeb6.BO.Geology
{
    /// <summary>
    /// Summary description for GeologyFacade.
    /// </summary>
    public class GeologyFacade
    {
        private readonly CollectionLoader colLoader = new CollectionLoader();
        private readonly ObjectLoader objLoader = new ObjectLoader();
        private readonly ObjectSaver objSaver = new ObjectSaver();
        private readonly ObjectDeleter objDeleter = new ObjectDeleter();

        #region Formation

        public IList GetFormation(string sessionKey)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Formation), "BasinID");
        }

        public IList GetFormation(string sessionKey, string strBasin)
        {

            Basin basin = GetBasin(sessionKey, strBasin);

            int intBasin = basin.ID;

            return colLoader.LoadCollection(sessionKey, typeof(Formation), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                     new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("BasinID" , intBasin))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "FormationName") }
            );
        }

        public Formation GetFormation(string sessionKey, int basinId, int formationId)
        {
            ObjectLoader ol = new ObjectLoader();
            return (Formation)ol.Load(sessionKey, typeof(Formation), "ID", formationId, "BasinID", basinId);
        }

        public Formation GetFormation(string sessionKey, string strBasin, string strFormationName)
        {
            IList collection;
            if (strBasin == "")
            {
                collection = colLoader.LoadCollection(sessionKey, typeof(Formation), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                     new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Like, new KeyValuePair<string, object>("FormationName" , strFormationName))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "FormationName") }
                );
            }
            else
            {
                Basin basin = GetBasin(sessionKey, strBasin);
                int intBasin = basin.ID;
                collection = colLoader.LoadCollection(sessionKey, typeof(Formation), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                     new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Like, new KeyValuePair<string, object>("FormationName" , strFormationName)),
                     new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("BasinID" , intBasin))
                },
                    new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "FormationName") }
                );
            }

            if (collection.Count > 0)
            {
                //Force to get the only top of collection
                return (collection[0] as Formation);
            }
            return null;

        }

        public IList GetFormation(string sessionKey, Guid dataSourceID, String basin)
        {

            return colLoader.LoadCollection(sessionKey, typeof(Formation), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                     new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("DataSourceID" , dataSourceID)),
                    new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("BasinID" , GetBasinID(sessionKey,basin)))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "FormationName") }
            );
        }

        public Formation Save(string sessionKey, Formation formation)
        {
            return (Formation)objSaver.Save(sessionKey, formation);
        }

        public void Refresh(string sessionKey, Formation formation)
        {
            objLoader.RefreshObject(sessionKey, formation);
        }

        public void Delete(string sessionKey, Formation formation)
        {
            objDeleter.DeleteObject(sessionKey, formation);
        }

        #endregion
        #region FormationTops

        public IList GetFormationTops(string sessionKey, ISideTrack sidetrack, UserSet userset)
        {
            IList formationTops = colLoader.LoadCollection(sessionKey, typeof(FormationTop), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                   new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("SideTrack.ID" ,  ((BOBaseGuid) sidetrack).ID)),
                   new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("UserSet.ID" , userset.ID))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "Sequence") }
            );


            return internalGetFormationTops(formationTops);
        }

        private IList internalGetFormationTops(IList formationTops)
        {
            int ii = 0;
            IList listFormationTops = new ArrayList();
            foreach (FormationTop ft in formationTops)
            {
                if (ft.Formation != null)
                {
                    listFormationTops.Add(formationTops[ii]);
                }
                ii++;
            }
            formationTops.Clear();
            formationTops = listFormationTops;
            return formationTops;
        }

        public FormationTop Save(string sessionKey, FormationTop formationTops)
        {
            return (FormationTop)objSaver.Save(sessionKey, formationTops);
        }

        public void Refresh(string sessionKey, FormationTop formationTops)
        {
            objLoader.RefreshObject(sessionKey, formationTops);
        }

        public void Delete(string sessionKey, FormationTop formationTops)
        {
            objDeleter.DeleteObject(sessionKey, formationTops);
        }

        public IList GetDataset(string sessionKey, Guid dataSourceID)
        {
            return colLoader.LoadCollection(sessionKey, typeof(UserSet), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("DataSourceID" , dataSourceID))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "UserSetName") }
            );
        }

        public UserSet GetDataset(string sessionKey, string strDataset)
        {
            return (UserSet)objLoader.Load(sessionKey, typeof(UserSet), "UserSetName", strDataset);
        }

        #endregion

        public Guid GetDataSourceID(string sessionKey)
        {
            AdministrationFacade adminFacade = new AdministrationFacade();
            IList colDataSource = adminFacade.GetDataSources(sessionKey);
            return ((BOBaseGuid)colDataSource[0]).ID;
        }

        public int GetFormationMaxID(string sessionKey)
        {
            const string HQL = "SELECT max(formation.ID) FROM Formation formation ";
            object obj = objLoader.ExecuteScalar(sessionKey, HQL, null, null);

            if (obj == null)
            {
                return 0;
            }
            return Int32.Parse(obj.ToString());
        }

        public int GetBasinID(string sessionKey, string strBasin)
        {
            Basin b = GetBasin(sessionKey, strBasin);
            return b.ID;
        }

        public int GetFormationID(string sessionKey, string strFormation)
        {
            Formation f = GetFormation(sessionKey, "", strFormation);
            return f.ID;
        }

        public static IList GetAllBasins(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Basin), "ID");
        }

        public IList GetBasin(string sessionKey, Guid dataSourceID)
        {
            return colLoader.LoadCollection(sessionKey, typeof(Basin), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
                {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("DataSourceID" , dataSourceID))
                },
                new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "BasinName") }
            );
        }

        public static Basin GetBasinFormationTops(string sessionKey, Guid dataSourceID, int basinId)
        {
            ObjectLoader ol = new ObjectLoader();
            return (Basin)ol.Load(sessionKey, typeof(Basin), "DataSourceID", dataSourceID, "ID", basinId);
        }

        public Basin GetBasin(string sessionKey, string strBasin)
        {
            return (Basin)objLoader.Load(sessionKey, typeof(Basin), "BasinName", strBasin);
        }
    }
}
