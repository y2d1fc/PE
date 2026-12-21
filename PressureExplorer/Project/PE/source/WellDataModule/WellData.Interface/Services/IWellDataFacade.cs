using System;
using System.Collections;

namespace RWeb.WellData.Interface
{
    public interface IWellDataFacade
    {
        IProject NewProject { get; }
        IWell NewWell { get; }
        ISideTrack NewSideTrack { get; }

        bool IsWellUnsaved(string sessionKey, IWell well);
        IList GetAllProjects(string sessionKey);
        IList GetAllWells(string sessionKey);
        IList GetWellClassificationListByType(string sessionKey, WellClassificationType type);
        IList GetAllWellElevations(string sessionKey);
        IList GetAllSideTracksByWellID(string sessionKey, IWell well);
        ISideTrack GetSideTrackByID(string sessionKey, Guid guid);
        void Refresh(string sessionKey, IWell well);
        IWell Save(string sessionKey, IWell well);
        IWellClassification GetWellClassificationByName(string sessionKey, string classificationName);
       void CascadeDelete(string sessionKey, IWell well);
        ISideTrack Save(string sessionKey, ISideTrack sideTrack);
        void Delete(string sessionKey, ISideTrack sideTrack);
        ISideTrack GetMainSideTrack(string sessionKey, IWell well);
        IWell GetWellByID(string sessionKey, Guid id);
        void Delete(string sessionKey, object diary);
        IList GetAllDiaryByWell(string sessionKey, IWell well);
        object Save(string sessionKey, object diary);
    }
}
