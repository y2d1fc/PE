using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using RWeb6.UI.Windows.Base;

namespace RWeb6.UI.Windows.PressureExplorer
{
    public partial class OptionsDialog : FormDialogOKCancelApply
    {
        public OptionsDialog()
        {
            InitializeComponent();
        }

        public new static void Show()
        {
            OptionsDialog dialog = new OptionsDialog();
            dialog.ShowDialog();
        }

        public new static void Show(IWin32Window owner)
        {
            OptionsDialog dialog = new OptionsDialog();
            dialog.ShowDialog(owner);
        }
    }
}