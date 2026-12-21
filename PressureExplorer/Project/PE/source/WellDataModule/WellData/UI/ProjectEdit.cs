using System.Windows.Forms;

namespace RWeb6.UI.Windows.WellData
{
    public partial class ProjectEdit : Form
    {
        public ProjectEdit(ProjectEditUserControl pe)
        {
            InitializeComponent();
            Controls.Add(pe);
        }
    }
}