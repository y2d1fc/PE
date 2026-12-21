using System;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Interface.Services;
using Microsoft.Practices.CompositeUI;

namespace RWeb.Infrastructure.Library.Services
{
    [Service(typeof(ISmartPartService))]
    public class SmartPartService : ISmartPartService
    {
        #region Fields

        private Object activeSmartPart = null; 

        #endregion

        #region Properties

        public Object ActiveBottomSmartPart
        {
            get { return activeSmartPart; }
            set { activeSmartPart = value; }
        }

        #endregion
    }
}
