using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using RWeb.Diary.Interface;
using RWeb6.FW.Persistence;
using Microsoft.Practices.CompositeUI;
using RWeb6.BO.Diary;
using RWeb.WellData.Interface;

namespace RWeb6.BO.Diary
{
    [Service(typeof(IDiaryFacade))]    
    public class DiaryFacade : IDiaryFacade 
    {
        #region Private Variables

        ObjectLoader ol = new ObjectLoader();
        CollectionLoader cl = new CollectionLoader();

        #endregion

        #region Get data by its ID

        public IDiary GetDiaryByID(Guid id)
        {
            return (IDiary)ol.Load(typeof(Diary), id); ;
        }

        public IList GetAllDiaryByWellID(IWell well)
        {
            return cl.LoadCollection(typeof(Diary), "Well", well);
        }

        #endregion
    }
}
