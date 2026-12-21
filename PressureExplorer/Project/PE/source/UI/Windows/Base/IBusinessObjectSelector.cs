using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Persistence;

namespace RWeb6.UI.Windows.Base
{
    public interface IBusinessObjectSelector
    {
        BOBase SelectedObject { get; }
        void Init();
    }
}
