using System;
using System.Collections;
using System.Windows.Forms;
using Infragistics.Win;
using RWeb.Infrastructure.Security.RWeb6Security;
using RWeb6.BO.Wireline;
using RWeb6.BO.FormationPressure;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.PressureExplorer
{
    public partial class SaveDialog : FormDialogOKCancel
    {
      private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
       
        #region Private members

        //Note: dont modified the view passed in OpenSaveDialog...
        //it might be only the model of a new View (if we choose option "save as....")
        private readonly BO.FormationPressure.GraphView.View view;
        private IList viewList;

        private string sessionKey;

        #endregion

        #region Constructor

        private SaveDialog(BO.FormationPressure.GraphView.View view)
        {
            InitializeComponent();
            this.view = view;
            setListViewProperties();
        }

        #endregion

        #region Public methods

        public static DialogResult ShowSave(string sessionKey, BO.FormationPressure.GraphView.View view, IWin32Window owner)
        {
            using (SaveDialog osd = new SaveDialog(view))
            {
                osd.sessionKey = sessionKey;
                DialogResult result = osd.ShowDialog(owner);

                if (result == DialogResult.OK)
                {
                    view.Description = osd.Description;
                    view.Definitive = osd.Definitive;
                    view.WirelineRun = osd.SelectedWirelineRun;

                    FormationPressureFacade facade = new FormationPressureFacade();

                    try
                    {

                        facade.Save(sessionKey, view);
                    }
                    catch (RWeb5AuthorizationException ex)
                    {
                        log.Warn(ex.Message);
                        MessageBox.Show(ex.Message, "Security Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

                return result;
            }
        }

        //ARS-Task38
        //param added: user
        //so the new view will be saved as current user's view
        public static DialogResult ShowSaveAs(string sessionKey, BO.FormationPressure.GraphView.View view, IWin32Window owner, out BO.FormationPressure.GraphView.View newSavedView, System.Security.Principal.IIdentity user)
        {
            using (SaveDialog osd = new SaveDialog(view))
            {
                osd.sessionKey = sessionKey;
                DialogResult result = osd.ShowDialog(owner);

                if (result == DialogResult.OK)
                {
                    FormationPressureFacade facade = new FormationPressureFacade();

                    newSavedView = facade.SaveAs(sessionKey, view, osd.Description, osd.Definitive, osd.SelectedWirelineRun, user);
                }
                else
                    newSavedView = null;

                return result;
            }
        }

        public static DialogResult ShowSaveAs(string sessionKey, BO.FormationPressure.GraphView.View view, IWin32Window owner, out BO.FormationPressure.GraphView.View newSavedView)
        {
            return ShowSaveAs(sessionKey, view, owner, out newSavedView, null);
        }

        #endregion

        #region public properties

        private WirelineRun selectedWirelineRun;
        public WirelineRun SelectedWirelineRun
        {
            get { return selectedWirelineRun; }
        }

        private bool definitive;
        public bool Definitive
        {
            get { return definitive; }
        }

        private string description;
        public string Description
        {
            get { return description; }
        }

        #endregion

        #region Private methods

        private void populateWirelineRunList()
        {
            foreach (WirelineRun wr in view.WirelineRuns)
            {
                //cboRuns.Items.Add(wr);
                cboRuns.Items.Add(new ValueListItem(wr, wr.GetFullyQualifiedWirelineRunName()));
                cboRuns.ResumeLayout(true);
            }
            btnOK.Enabled = cboRuns.Items.Count > 0 ? true : false;

            if (view.WirelineRun != null)
            {
                //cboRuns.SelectedItem = view.WirelineRun;
                //to list selected run in ultraComboEditor:           
                foreach (ValueListItem vli in cboRuns.Items)
                {
                    Guid listItemID = ((WirelineRun) vli.DataValue).ID;
                    if (listItemID == view.WirelineRun.ID) 
                    {
                        cboRuns.SelectedItem = vli;
                        break;
                    }
                }
            }
            else
            {
                if (cboRuns.Items.Count > 0)
                {
                    cboRuns.SelectedIndex = 0;
                }
            }
        }

        private void populateViewList()
        {
            if (viewList == null)
            {
                FormationPressureFacade f = new FormationPressureFacade();
                viewList = f.GetViewList(sessionKey);
            }

            lvwViews.Items.Clear();
            if(cboRuns.SelectedItem != null)
            {
                Guid selectedRunID = ((WirelineRun) cboRuns.SelectedItem.DataValue).ID;
                foreach (BO.FormationPressure.GraphView.View v in viewList)
                {
                    //ARS-Task48
                    //add validation about view that have no run
                    if (v.WirelineRun != null && v.WirelineRun.ID == selectedRunID)
                    //if (v.WirelineRun.ID == selectedRunID)
                    {
                        ListViewItem item = lvwViews.Items.Add(v.Description);
                        item.SubItems.Add((v.Definitive == true ? "Yes" : "")); // (v.Definitive.ToString());
                        item.SubItems.Add(v.User.Name);
                        item.SubItems.Add(string.Format("{0:dd-MMM-yyyy hh:mm tt}", v.Created));
                        item.SubItems.Add(string.Format("{0:dd-MMM-yyyy hh:mm tt}", v.Modified));
                    }
                }
            }
        }

        private void setListViewProperties()
        {
            lvwViews.Columns[0].Width = 185;
            lvwViews.Columns[1].Width = 60;
            lvwViews.Columns[2].Width = 100;
            lvwViews.Columns[3].Width = 125;
            lvwViews.Columns[4].Width = 125;
            lvwViews.Columns[3].TextAlign = HorizontalAlignment.Right;
            lvwViews.Columns[4].TextAlign = HorizontalAlignment.Right;
        }

        #endregion

        #region Form event handlers

        private void OpenSaveDialog_Load(object sender, EventArgs e)
        {
            populateViewList();
            cboView.Text = view.Description;
            populateWirelineRunList();
            populateViewList();
        }

        #endregion

        #region Controls event handlers

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(cboView.Text.Trim()))
            {
                MessageBox.Show("Please enter pressure view name.");
                cboView.Focus();
                return;
            }

            selectedWirelineRun = (WirelineRun)cboRuns.SelectedItem.DataValue;
            description = cboView.Text;
            definitive = chkDefinitive.Checked;
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void cboRuns_ValueChanged(object sender, EventArgs e)
        {
            populateViewList();
        }

        #endregion
    }
}