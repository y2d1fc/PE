using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Windows.Forms;
using RWeb6.FW.Help;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.Controls
{
    public partial class PropertyList : UserControl
    {
        private ISelectionService designer;
        private readonly IList<ISelectionService> selectionServices = new List<ISelectionService>();

        #region Constructor

        public PropertyList()
        {
            InitializeComponent();

            if (!DesignMode)
            {
                setHelpSystem();
            }
        }

        #endregion

        [Browsable(false)]
        [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden)]
        public ISelectionService Designer
        {
            get { return designer; }
            set
            {
                designer = value;

                // hook to event
                if (designer != null)
                {
                    designer.SelectionChanged += designer_SelectionChanged;
                    propertyGrid.SelectedObject = designer.PrimarySelection;
                }
                else
                {
                    propertyGrid.SelectedObject = null;
                }
            }
        }

        public void AddSelectionService(ISelectionService s)
        {
            if (s == null)
            {
                return;
            }

            if (!selectionServices.Contains(s))
            {
                s.SelectionChanged += designer_SelectionChanged;
                selectionServices.Add(s);
            }

            propertyGrid.SelectedObject = s.PrimarySelection;
            label1.Text = (s.PrimarySelection != null) ? s.PrimarySelection.ToString() : String.Empty;
        }

        public void RemoveSelectionService(ISelectionService s)
        {
            if (selectionServices.Contains(s))
            {
                s.SelectionChanged -= designer_SelectionChanged;
                selectionServices.Remove(s);
                propertyGrid.SelectedObject = null;
                label1.Text = String.Empty;
            }
        }

        private void designer_SelectionChanged(object sender, EventArgs e)
        {
            // save the tree state of old selected obj
            if (propertyGrid.SelectedObject != null)
            {
                tableType_TreeState[propertyGrid.SelectedObject.GetType()] = getTreeState();
            }

            object primaryObject = ((ISelectionService)sender).PrimarySelection ?? sender;


            propertyGrid.SelectedObject = primaryObject;
            label1.Text = primaryObject.ToString();

            // set the tree state of property grid
            TreeState ts = (TreeState)tableType_TreeState[primaryObject.GetType()];
            if (ts != null)
                setTreeState(propertyGrid, ts);

        }

        #region Remember tree state

        private readonly Hashtable tableType_TreeState = new Hashtable();

        private static GridItem getRootGridItem(PropertyGrid pg)
        {
            GridItem root = pg.SelectedGridItem;
            while (root.GridItemType != GridItemType.Root)
            {
                root = root.Parent;
            }

            return root;
        }

        private static void setTreeState(PropertyGrid propertyGrid, TreeState treeState)
        {
            try
            {
                propertyGrid.CollapseAllGridItems();
                GridItem root = getRootGridItem(propertyGrid);
                foreach (int categoryIndex in treeState.expandedCategoryNodeIndex)
                {
                    // category node is always expandable
                    if (root.GridItems[categoryIndex].Expandable)
                        root.GridItems[categoryIndex].Expanded = true;
                }

                foreach (propertyIndex pIndex in treeState.expandedPropertyNodeIndex)
                {
                    GridItem gridItem = root.GridItems[pIndex.categoryIndex].GridItems[pIndex.propertyIndexInCategory];
                    if (gridItem.Expandable)
                        gridItem.Expanded = true;
                }
            }
            catch(Exception ex)
            {
                ErrorDialog.ShowErrorDialog(ex);
            }
        }

        private TreeState getTreeState()
        {
            TreeState ts = new TreeState();

            GridItem root = getRootGridItem(propertyGrid);
            for (int catIndex = 0; catIndex < root.GridItems.Count; catIndex++)
            {

                if (root.GridItems[catIndex].Expanded)
                    ts.expandedCategoryNodeIndex.Add(catIndex);

                for (int proIndex = 0; proIndex < root.GridItems[catIndex].GridItems.Count; proIndex++)
                {
                    if (root.GridItems[catIndex].GridItems[proIndex].Expanded)
                    {
                        propertyIndex expandedProperty = new propertyIndex();
                        expandedProperty.categoryIndex = catIndex;
                        expandedProperty.propertyIndexInCategory = proIndex;

                        ts.expandedPropertyNodeIndex.Add(expandedProperty);
                    }
                }
            }

            return ts;
        }

        private class TreeState
        {
            public readonly List<int> expandedCategoryNodeIndex = new List<int>();
            public readonly List<propertyIndex> expandedPropertyNodeIndex = new List<propertyIndex>();
        }

        private struct propertyIndex
        {
            public int categoryIndex;
            public int propertyIndexInCategory;
        }

        #endregion

        #region Context-sensitive help

        private void setHelpSystem()
        {
            Helper helper = new Helper();
            helpProvider = helper.SetHelpSystem(this);
        }

        #endregion


    }
}
