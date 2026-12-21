using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using log4net;

namespace RWeb6.UI.Windows.Base
{
    public partial class ErrorDialog : Form
    {
        Exception exception;
        public ErrorDialog(Exception exception)
        {
            InitializeComponent();
            pictureBox1.Image = SystemIcons.Error.ToBitmap();

            this.exception = exception;
            label2.Text = exception.GetType().Name + ": " + exception.Message;
            txtStackTrace.Text = exception.StackTrace;

            if (exception.InnerException == null)
                btnInnerExc.Enabled = false;
        }

        public static void ShowErrorDialog(Exception exception, ILog logger)
        {
            logger.Error(exception);
            ShowErrorDialog(exception);
        }

        public static void ShowErrorDialog(Exception exception)
        {
#if DEBUG
            using (ErrorDialog dialog = new ErrorDialog(exception))
            {
                dialog.ShowDialog();
            }
#else
            MessageBox.Show(exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
#endif
        }

        private void btnInnerExc_Click(object sender, EventArgs e)
        {
            ShowErrorDialog(exception.InnerException);
        }
    }
}