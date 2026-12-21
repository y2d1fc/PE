using RWeb6.FW.Persistence;

namespace RWeb6.Geography
{
    public class BasinFacade
    {
        private readonly CollectionLoader colLoader = new CollectionLoader();
        private readonly ObjectLoader objLoader = new ObjectLoader();
        private readonly ObjectSaver objSaver = new ObjectSaver();
        private readonly ObjectDeleter objDeleter = new ObjectDeleter();

        //move to geologyfacade
        //public static IList GetAllBasins()
        //{
        //    CollectionLoader cl = new CollectionLoader();
        //    return cl.LoadCollection(typeof(Basin), "ID");
        //}
        //public IList GetBasin(Guid dataSourceID)
        //{
        //    return colLoader.LoadCollection(typeof(Basin), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
        //        {
        //         new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("DataSourceID" , dataSourceID))
        //        },
        //        new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "BasinName") }
        //    );
        //}
        //public Basin GetBasinFormationTops(Guid dataSourceID,int basinId)
        //{
        //    Basin basin = null;

        //    ObjectLoader ol = new ObjectLoader();
        //    basin = (Basin)ol.Load(typeof(Basin), "DataSourceID", dataSourceID, "ID", basinId); ;

        //    return basin;
        //}
        //public Basin GetBasin(string strBasin)
        //{
        //    return (Basin)objLoader.Load(typeof(Basin), "BasinName", strBasin);
        //}
    }
}
