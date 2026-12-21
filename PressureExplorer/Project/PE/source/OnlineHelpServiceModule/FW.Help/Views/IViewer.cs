using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.FW.Help.Views
{
    public interface IViewer
    {
        void OpenHelpFile(string helpFile);
        void MergeHelpFiles(string[] helpFiles);
    }
}
