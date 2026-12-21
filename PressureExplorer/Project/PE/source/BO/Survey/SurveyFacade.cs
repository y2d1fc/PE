using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;
using RWeb6.FW.Persistence;
using RWeb6.BO.WellData;
using RWeb.WellData.Interface;

namespace RWeb6.BO.Survey
{
  /// <summary>
  /// Represents a business facade for Survey module.
  /// </summary>
  /// <history>
  ///     [fani]  12/06/2007  Modified
  /// </history>
  public class SurveyFacade
  {

      private readonly ObjectLoader objLoader = new ObjectLoader();
      private readonly CollectionLoader colLoader = new CollectionLoader();
      private readonly ObjectSaver objSaver = new ObjectSaver();
      private readonly ObjectDeleter objDeleter = new ObjectDeleter();

    #region Constructor

    public SurveyFacade()
    {
    }

    #endregion

    #region Public methods

    /// <summary>
    /// Get Survey header information
    /// </summary>
    /// <param name="surveyId">ID of <see cref="Survey"/> object</param>
    /// <returns><see cref="Survey"/></returns>
    public Survey GetSurvey(string sessionKey, Guid surveyId)
    {
      ObjectLoader ol = new ObjectLoader();
      Survey survey = ol.Get<Survey>(sessionKey, surveyId);

      return survey;
    }

    /// <summary>
    /// Get Survey Data information
    /// </summary>
    /// <param name="surveyDataId">ID of <see cref="SurveyData"/> object</param>
    /// <returns><see cref="SurveyData"/></returns>
    public SurveyData GetSurveyData(string sessionKey, Guid surveyDataId)
    {
      ObjectLoader ol = new ObjectLoader();
      SurveyData surveyData = ol.Get<SurveyData>(sessionKey, surveyDataId);

      return surveyData;
    }

    /// <summary>
    /// Get Survey Type information
    /// </summary>
    /// <param name="surveyTypeId">ID of <see cref="SurveyType"/> object</param>
    /// <returns><see cref="SurveyType"/></returns>
    public SurveyType GetSurveyType(string sessionKey, Guid surveyTypeId)
    {
      ObjectLoader ol = new ObjectLoader();
      return ol.Get<SurveyType>(sessionKey, surveyTypeId);
    }

    /// <summary>
    /// Get Survey Type information
    /// </summary>
    /// <param name="surveyTypeName">Survey Type name</param>
    /// <returns><see cref="SurveyType"/></returns>
    public SurveyType GetSurveyType(string sessionKey, string surveyTypeName)
    {
      ObjectLoader ol = new ObjectLoader();
      return ol.Load(sessionKey, typeof(SurveyType), "Name", surveyTypeName) as SurveyType;
    }

    /// <summary>
    /// Get list of surveys by Well
    /// </summary>
    /// <param name="well"><see cref="Well"/> object</param>
    /// <returns><see cref="IList"/></returns>
    public IList GetSurveysByWell(string sessionKey, IWell well)
    {
      IList surveyList = new ArrayList();
      CollectionLoader cl = new CollectionLoader();

      surveyList = cl.LoadCollection(sessionKey, typeof(Survey), "Well", well);

      return surveyList;
    }

    /// <summary>
    /// Get list of surveys by Side Track
    /// </summary>
    /// <param name="sideTrack"><see cref="SideTrack"/> object</param>
    /// <returns><see cref="IList"/></returns>
    public IList GetSurveysBySideTrack(string sessionKey, ISideTrack sideTrack)
    {
      IList surveyList = new ArrayList();
      CollectionLoader cl = new CollectionLoader();

      surveyList = cl.LoadCollection(sessionKey, typeof(Survey), "SideTrack", sideTrack);

      return surveyList;
    }

    public IList GetSurveyData(string sessionKey, Survey Survey)
    {
      IList surveyList = new ArrayList();
      CollectionLoader cl = new CollectionLoader();

      surveyList = cl.LoadCollection(sessionKey, typeof(SurveyData), "Survey", Survey);

      return surveyList;
    }

    public IList GetSurveysBySideTrack(string sessionKey, ISideTrack sideTrack, QtyMDepth fromDepth, QtyMDepth toDepth, bool? definitiveSurvey)
    {
      CollectionLoader cl = new CollectionLoader();
      string HQL;
      ArrayList propertyNames = new ArrayList();
      ArrayList propertyValues = new ArrayList();

      propertyNames.Add("Well");
      propertyValues.Add(sideTrack.Well);

      propertyNames.Add("SideTrack");
      propertyValues.Add(sideTrack);

      HQL = "SELECT SurveyData FROM Survey AS Survey INNER JOIN Survey.SurveyDataList AS SurveyData " +
        "WHERE Survey.SideTrack.Well = :Well " +
        "AND Survey.SideTrack = :SideTrack ";
      if (definitiveSurvey != null)
      {
        HQL = HQL + "AND Survey.IsDefinitive = :DefinitiveSurvey ";

        propertyNames.Add("DefinitiveSurvey");
        //BUG on current version NHibernate for Access DB.
        //On MS Access Yes/No column: 0 = Yes and -1 = No
        //On SQL Server bit column: 1 = Yes and 0 = No
        //Current NHibernate version cannot convert the value properly for MS Access database, 
        //however if we invert our boolean value, it seems solving the problem.
        propertyValues.Add(!definitiveSurvey);
      }
      if ((fromDepth != null) | (toDepth != null))
      {
        HQL = HQL + "AND SurveyData.SurveyDepth >= :FromDepth AND SurveyData.SurveyDepth <= :ToDepth ";

        propertyNames.Add("FromDepth");
        propertyValues.Add(fromDepth.SIValue);

        propertyNames.Add("ToDepth");
        propertyValues.Add(toDepth.SIValue);
      }
      HQL = HQL + "ORDER BY SurveyData.SurveyDepth ";

      return cl.LoadCollection(sessionKey, HQL, (string[])propertyNames.ToArray(typeof(string)), propertyValues.ToArray());             
    }

    /// <summary>
    /// Get available survey types, sort by name
    /// </summary>
    /// <returns><see cref="IList"/></returns>
    public IList GetSurveyTypes(string sessionKey)
    {
      IList surveyTypeList = new ArrayList();
      CollectionLoader cl = new CollectionLoader();

      surveyTypeList = cl.LoadCollection(sessionKey, typeof(SurveyType), "Name");

      return surveyTypeList;
    }

    /// <summary>
    /// Save Survey
    /// </summary>
    /// <param name="survey"></param>
    /// <returns></returns>
    public Survey SaveSurvey(string sessionKey, Survey survey)
    {
      ObjectSaver os = new ObjectSaver();
      return (Survey)os.Save(sessionKey, survey);
    }

    /// <summary>
    /// Sava collection of survey data
    /// </summary>
    /// <param name="surveyDataList"></param>
    /// <param name="survey">Survey header</param>
    /// <returns></returns>
    public IList SaveSurveyData(string sessionKey, IList surveyDataList, Survey survey)
    {
      CollectionSaver cs = new CollectionSaver();
      IList objList = cs.Save(sessionKey, surveyDataList);

      ObjectLoader ol = new ObjectLoader();
      ol.RefreshObject(sessionKey, survey);

      return objList;
    }

    /// <summary>
    /// Save survey data
    /// </summary>
    /// <param name="surveyData"></param>
    /// <param name="survey">Survey header</param>
    /// <returns></returns>
    public SurveyData SaveSurveyData(string sessionKey,SurveyData surveyData, Survey survey)
    {
      ObjectSaver os = new ObjectSaver();
      SurveyData objSurveyData = os.Save(sessionKey, surveyData) as SurveyData;

      ObjectLoader ol = new ObjectLoader();
      ol.RefreshObject(sessionKey, survey);

      return objSurveyData;
    }

    /// <summary>
    /// Save survey type
    /// </summary>
    /// <param name="surveyType"></param>
    /// <returns></returns>
    public SurveyType SaveSurveyType(string sessionKey, SurveyType surveyType)
    {
      ObjectSaver os = new ObjectSaver();
      return os.Save(sessionKey, surveyType) as SurveyType;
    }

    /// <summary>
    /// Delete 
    /// </summary>
    /// <typeparam name="T">The class of the object to be deleted</typeparam>
    /// <param name="entity">the object to be deleted</param>
    public void Delete<T>(string sessionKey, T entity) where T : BOBaseGuid
    {
      ObjectDeleter od = new ObjectDeleter();
      od.DeleteObject(sessionKey, entity);
    }


    /// <summary>
    /// Calculate TVD for given hole and MD.
    /// </summary>
    public QtyTVDepth CalculateTVD(string sessionKey, ISideTrack hole, QtyMDepth md)
    {
      Survey s = GetDefinitiveSurvey(sessionKey, hole);
      return s.Interpolate(md);
    }

    /// <summary>
    /// Return definitive survey for given hole.
    /// </summary>
    /// <param name="hole"></param>
    /// <returns></returns>
    public Survey GetDefinitiveSurvey(string sessionKey, ISideTrack hole)
    {
      try
      {
        ObjectLoader ol = new ObjectLoader();
        Survey s = (Survey)ol.Load(sessionKey, typeof(Survey), "SideTrack.ID", (hole as BOBaseGuid).ID, "IsDefinitive", "true");
        return s;
      }
      catch (PersistenceException ex)
      {
        throw new RWeb6Exception("Definitive survey cannot be found.", ex);
      }
    }

    /// <summary>
    /// Return definitive survey for given hole and unit system.
    /// </summary>
    /// <param name="hole"></param>
    /// <param name="us"></param>
    /// <returns></returns>
    public Survey GetDefinitiveSurvey(string sessionKey, ISideTrack hole, RWeb.Infrastructure.Interface.UnitSystem us)
    {
      Survey s = GetDefinitiveSurvey(sessionKey, hole);
      UnitSetter unitSetter = new UnitSetter(us);
      unitSetter.SetUnits(s);
      return s;
    }

    #endregion

    #region Well Target

    public IList GetWellTarget(string sessionKey, ISideTrack sidetrack)
    {
        return colLoader.LoadCollection(sessionKey, typeof(WellTarget), new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>[] 
            {
                 new KeyValuePair<CollectionLoader.Operator, KeyValuePair<string, object>>(CollectionLoader.Operator.Equals, new KeyValuePair<string, object>("SideTrack.ID" , (sidetrack as BOBaseGuid).ID))},
             new KeyValuePair<CollectionLoader.SortOrder, string>[] { new KeyValuePair<CollectionLoader.SortOrder, string>(CollectionLoader.SortOrder.Ascending, "Target_Name") }
        );
    }

    public WellTarget Save(string sessionKey, WellTarget wellTarget)
    {
        return (WellTarget)objSaver.Save(sessionKey, wellTarget);
    }

    public void Refresh(string sessionKey, WellTarget wellTarget)
    {
        objLoader.RefreshObject(sessionKey, wellTarget);
    }

    public void Delete(string sessionKey, WellTarget wellTarget)
    {
        objDeleter.DeleteObject(sessionKey, wellTarget);
    }
    #endregion
  }
}
