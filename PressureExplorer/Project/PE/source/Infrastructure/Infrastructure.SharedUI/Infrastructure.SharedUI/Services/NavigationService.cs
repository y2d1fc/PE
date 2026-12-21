using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.SharedUI.Interface.Services;
using Microsoft.Practices.CompositeUI;
using RWeb.Infrastructure.SharedUI.Interface;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Interface.Constants;
using System.Windows.Forms;
using Infragistics.Practices.CompositeUI.WinForms;
using Microsoft.Practices.ObjectBuilder;
using Infragistics.Win.UltraWinExplorerBar;
using System.Drawing;

namespace RWeb.Infrastructure.SharedUI.Services
{
    [Service(typeof(INavigationService))]
    public class NavigationService : INavigationService
    {
        #region Fields

        private IDictionary<string, INavigationSmartPart> smartParts = new Dictionary<string, INavigationSmartPart>();
        private WorkItem rootWorkItem = null;
        private UltraExplorerBarWorkspace leftWorkspace = null;
        #endregion

        #region Properties

        public WorkItem RootWorkItem
        {
            get { return rootWorkItem; }
            set { rootWorkItem = value; }
        }

        #endregion

        #region Constructor

        [InjectionConstructor]
        public NavigationService()
        {
            
        }

        #endregion

        #region Methods

        /// <summary>
        /// Create and show smartpart into Left workspace
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="title"></param>
        public T Register<T>(string title, Bitmap image) where T : UserControl, INavigationSmartPart
        {
            if (rootWorkItem == null)
            {
                throw new RWeb6Exception("RootWorkItem is empty");
            }

            if (leftWorkspace == null)
            {
                leftWorkspace = (UltraExplorerBarWorkspace)rootWorkItem.Workspaces[WorkspaceNames.LeftWorkspace];
                //if (image != null)
                //{
                //    leftWorkspace.Groups[""].Settings.AppearancesSmall.Appearance.Image = image;
                //}
                leftWorkspace.ActiveGroupChanged += new Infragistics.Win.UltraWinExplorerBar.ActiveGroupChangedEventHandler(leftWorkspace_ActiveGroupChanged);
            }

            if (smartParts.ContainsKey(title))
            {
                throw new RWeb6Exception("Left smartpart with name: " + title + " is already exist");
            }            
            
            UltraExplorerBarSmartPartInfo info = new UltraExplorerBarSmartPartInfo();
            info.Title = title;
            info.Image = image;

            //Show to workspace
            T view = rootWorkItem.SmartParts.AddNew<T>();
            leftWorkspace.Show(view, info);

            //Cache the smartpart
            smartParts[title] = view;

            return view;
        }

        private void leftWorkspace_ActiveGroupChanged(object sender, Infragistics.Win.UltraWinExplorerBar.GroupEventArgs e)
        {
            if (e.Group == null)
            {
                return;
            }

            if (!smartParts.ContainsKey(e.Group.Text))
            {
                throw new RWeb6Exception("Cannot find smart part with name: " + e.Group.Text);
            }
            
            smartParts[e.Group.Text].Activate();                  
        }

        public void Show(string title)
        { 
            if (!smartParts.ContainsKey(title))
            {
                throw new RWeb6Exception("Cannot find smart part with name: " + title);
            }

            leftWorkspace.Show(smartParts[title]);
            //smartParts[title].Activate(); 
        }

        #endregion
    }
}
