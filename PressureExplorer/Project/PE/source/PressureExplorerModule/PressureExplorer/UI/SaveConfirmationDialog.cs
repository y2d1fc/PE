using System;
using System.Drawing;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.PressureExplorer
{
    public partial class SaveConfirmationDialog : FormDialogOKCancel
    {
        private const string MESSAGE = "Do you want to save the changes you made in the View \"{0}\" ?";
        private static SaveConfirmationDialog instance;

        #region Constructor
        private SaveConfirmationDialog()
        {
            InitializeComponent();
            pbQuestion.Image = SystemIcons.Question.ToBitmap();
        }
        #endregion

        #region Event Handler
        private void btnDiscard_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Ignore;
        }
        #endregion

        #region Static Method
        public static DialogResult ShowDialog(string description)
        {
            if (instance == null)
            {
                instance = new SaveConfirmationDialog();
            }

            instance.lblMessage.Text = string.Format(MESSAGE, description);

            return instance.ShowDialog();
        }
		
		        public static DialogResult ShowDialog(string description, bool allowCancel)
        {
            if (instance == null)
            {
                instance = new SaveConfirmationDialog();
            }

            instance.btnCancel.Enabled = allowCancel;
            instance.lblMessage.Text = string.Format(MESSAGE, description);

            return instance.ShowDialog();
        }
        #endregion
    }
}
