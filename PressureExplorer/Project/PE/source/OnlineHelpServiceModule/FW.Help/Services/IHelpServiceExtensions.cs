using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;

namespace RWeb.FW.Help.Services
{
    public interface IHelpServiceExtensions
    {
        string TopicName { get; }
    }
}
