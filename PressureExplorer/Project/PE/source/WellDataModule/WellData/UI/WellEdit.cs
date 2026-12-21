using System.Windows.Forms;

namespace RWeb6.UI.Windows.WellData
{
    public partial class WellEdit : Form
    {
        public WellEdit(WellEditUserControl we)
        {
            InitializeComponent();
            Controls.Add(we);
        }
    }
}