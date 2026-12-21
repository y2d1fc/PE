using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;

namespace RWeb.FW.Help.Services
{
    public interface IHelpService
    {
        void GetHelp(Control control);
        void GetHelp(WorkItem rootWorkItem);

        void RegisterHelpFile(string moduleNumber, string helpFile);

        void ShowHelp();
        void ShowHelp(string topicEntry);

        Form SetContextSensitiveHelp(Form form, string requestedTopicName);
        Control SetContextSensitiveHelp(Control control, string requestedTopicName);
    }
}
