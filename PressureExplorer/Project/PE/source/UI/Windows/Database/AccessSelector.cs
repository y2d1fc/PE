using System.Windows.Forms;
using RWeb.Infrastructure.Security.RWeb6Security;

namespace RWeb6.UI.Windows.Database
{
    /// <summary>
    /// Access Database Selector
    /// </summary>
    public class AccessSelector
    {
        /// <summary>
        /// Show OpenFileDialog to select an Access Database
        /// </summary>
        /// <returns></returns>
        public static DialogResult ShowAccessSelectorDialog()
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.RestoreDirectory = true;
            ofd.Filter = "MS Access database (*.mdb) | *.MDB";
            DialogResult dr = ofd.ShowDialog();

            if (dr == DialogResult.OK)
            {
                string conString = "Provider=MSDataShape;Data Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + ofd.FileName + ";Persist Security Info=True;Jet OLEDB:Database Password=power;";
                RWeb5Setting.SetConnectionString(conString);
            }

            return dr;
        }
    }
}
