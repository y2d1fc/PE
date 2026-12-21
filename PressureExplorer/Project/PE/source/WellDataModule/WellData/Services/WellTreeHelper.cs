using System;
using RWeb.WellData.Interface;
using Microsoft.Practices.CompositeUI;

namespace RWeb.WellData.Services
{
    [Service(typeof(IWellTreeHelper))]
    public class WellTreeHelper : IWellTreeHelper
    {

        #region Private Fields

        Guid activeProject;
        Guid activeSidetrack;
        Guid activeWell;

        #endregion

        #region IWellDataService Members

        public Guid ActiveProject
        {
            get { return activeProject; }
            set { activeProject = value; }
        }

        public Guid ActiveSidetrack
        {
            get { return activeSidetrack; }
            set { activeSidetrack = value; }
        }

        public Guid ActiveWell
        {
            get { return activeWell; }
            set { activeWell = value; }
        }

        #endregion


      //TODO: Why commented? Not useful anymore?
        //#region CAB Event Subscriptions

        //[EventSubscription(EventTopicNames.ProjectSelected, ThreadOption.UserInterface)]
        //public void OnWellSelected(object sender, WellEventArgs eventArgs)
        //{
        //    activeWell = (eventArgs.Well as BOBaseGuid).ID;
        //    activeSidetrack = (eventArgs.Well as Well).GetMainSideTrack().ID;
        //}

        //[EventSubscription(EventTopicNames.WellSelected, ThreadOption.UserInterface)]
        //public void OnWellSelected(object sender, WellEventArgs eventArgs)
        //{
        //    activeWell = (eventArgs.Well as BOBaseGuid).ID;
        //    activeSidetrack = (eventArgs.Well as Well).GetMainSideTrack().ID;
        //}

        //[EventSubscription(EventTopicNames.SidetrackSelected, ThreadOption.UserInterface)]
        //public void OnSidetrackSelected(object sender, WellEventArgs eventArgs)
        //{
        //    activeSidetrack = (eventArgs.SideTrack as BOBaseGuid).ID;
        //    activeWell = ((new WellDataFacade().GetSideTrackByID(activeSidetrack) as SideTrack).Well as Well).ID;
        //}

        //#endregion
    }
}
