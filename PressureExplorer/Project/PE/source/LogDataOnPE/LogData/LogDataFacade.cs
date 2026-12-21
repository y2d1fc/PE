using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Units;
using RWeb6.BO.WellData;
using RWeb6.FW.Persistence;
using RWeb.WellData.Interface;

namespace RWeb6.BO.LogData
{

    /// <summary>
    /// Represents a business facade for LogData module.
    /// </summary>
    public class LogDataFacade
    {
        private readonly CommandFactory commandFactory = new CommandFactory();
        /// <summary>
        /// Load Curve object for given hole and intervals.
        /// </summary>
        /// <param name="hole"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static IList LoadCurves(string sessionKey,ISideTrack hole, QtyTVDepth start, QtyTVDepth end)
        {
            CollectionLoader cl = new CollectionLoader();
            IList curves = cl.LoadCollection(sessionKey,typeof(Curve), "TopDepth", "BottomDepth", start, end, "SideTrack", hole);

            return curves;
        }

        public static IList LoadAllCurves(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection<Curve>(sessionKey);
        }

        public static IList LoadCurves(string sessionKey, ISideTrack hole)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection<Curve>(sessionKey, "SideTrack", hole);
        }

        public static IList LoadCurves(string sessionKey,ISideTrack hole, List<string> curveTypes)
        {
            ArrayList types = new ArrayList();
            foreach (string curveTypeName in curveTypes)
                types.Add(GetCurveType(sessionKey,curveTypeName));

            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection<Curve>(sessionKey,"Type", types, "SideTrack", hole);
        }

        public static void SaveCurves(string sessionKey,Curve[] curves)
        {
            CollectionSaver cs = new CollectionSaver();
            cs.Save(sessionKey,new ArrayList(curves));
        }

        public static CurveType GetCurveType(string sessionKey,string typeName)
        {
            ObjectLoader ol = new ObjectLoader();
            return ol.Load(sessionKey,typeof(CurveType), "Name", typeName) as CurveType;
        }

        internal static UnitCategory GetUnitCategory(string sessionKey)
        {
            ObjectLoader ol = new ObjectLoader();
            return ol.Load(sessionKey,typeof(UnitCategory), 242) as UnitCategory;
        }

        // Remark: the number of CurveTypes are limited? so we can make a CurveType look up table and remove this methods??
        public static void CreateCurveTypeIfNotExist(string sessionKey,string typeName, string description)
        {
            CurveType ct = GetCurveType(sessionKey,typeName);
            if (ct == null)
            {
                ct = new CurveType();
                ct.Name = typeName;
                ct.Type = "Unknown";
                ct.UnitType = GetUnitCategory(sessionKey);
                ct.Description = description;
                new ObjectSaver().Save(sessionKey,ct);
            }
        }

        public IList GetCurveList(string sessionKey)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Curve), "Name");
        }

        public IList GetCurveList(string sessionKey, ISideTrack sidetrack)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Curve), "SideTrack", sidetrack);
        }

        //public IList getCurveListByHoleId(string sessionKey, Type objectType, Guid holeId)
        //{
        //    CollectionLoader cl = new CollectionLoader();
        //    return cl.getCurveListByHoleId(sessionKey, objectType, holeId);
        //}

        public IList GetCurveListByID(string sessionKey, Guid id)
        {
            CollectionLoader cl = new CollectionLoader();
            return cl.LoadCollection(sessionKey, typeof(Curve), "CurveID", id);
        }

        public void Delete(string sessionKey, Curve curve)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, curve);
        }

        public void Save(string sessionKey, Curve curve)
        {
            new ObjectSaver().Save(sessionKey, curve);
        }
    }
}
