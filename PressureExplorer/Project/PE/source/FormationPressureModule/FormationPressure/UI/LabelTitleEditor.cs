using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.FormationPressure
{
    public partial class LabelTitleEditor : UserControl
    {
        public LabelTitleEditor()
        {
            InitializeComponent();
        }

        private void chkUseAttributes_CheckedChanged(object sender, EventArgs e)
        {
            txtText.Enabled = !chkUseAttributes.Checked;
            gboAttributes.Enabled = chkUseAttributes.Checked;
       }

        #region Properties
        internal string Header
        {
            get { return gboOptions.Text; }
            set { gboOptions.Text = value; }
        }

        internal string TitleText
        {
            get { return txtText.Text; }
            set { txtText.Text = value; }
        }

        internal bool UseAttributes
        {
            get { return chkUseAttributes.Checked; }
            set { chkUseAttributes.Checked = value; }
        }

        internal bool AddWell
        {
            get { return chkWell.Checked; }
            set { chkWell.Checked = value; }
        }

        internal bool AddSuite
        {
            get { return chkSuite.Checked; }
            set { chkSuite.Checked = value; }
        }

        internal bool AddView
        {
            get { return chkView.Checked; }
            set { chkView.Checked = value; }
        }

        internal bool AddAuthor
        {
            get { return chkAuthor.Checked; }
            set { chkAuthor.Checked = value; }
        }

        internal bool AddCreated
        {
            get { return chkCreated.Checked; }
            set { chkCreated.Checked = value; }
        }

        internal bool AddModified
        {
            get { return chkModified.Checked; }
            set { chkModified.Checked = value; }
        }
        #endregion
    }
}
