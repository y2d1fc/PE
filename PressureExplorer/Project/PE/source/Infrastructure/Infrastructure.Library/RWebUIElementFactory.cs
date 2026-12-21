using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Practices.CompositeUI.UIElements;
using Infragistics.Win.UltraWinToolbars;

namespace RWeb.Infrastructure.Library
{
    public class RWebUIElementFactory : IUIElementAdapterFactory
    {

        #region IUIElementAdapterFactory Members

        public IUIElementAdapter GetAdapter(object uiElement)
        {
            if (uiElement is ToolbarsCollection)
            {
                return new ToolBarsCollectionUIAdatper((ToolbarsCollection)uiElement);
            }
            else
            {
                throw new Exception("the uiElement type is not supported");
            }
        }

        public bool Supports(object uiElement)
        {
            if (uiElement is ToolbarsCollection)
                return true;
            else
                return false;
        }

        #endregion


        public class ToolBarsCollectionUIAdatper : IUIElementAdapter
        {

            private ToolbarsCollection toolBarsCollection;
            public ToolBarsCollectionUIAdatper( ToolbarsCollection toolBarsCollection)
            {
                this.toolBarsCollection = toolBarsCollection;
            }

            #region IUIElementAdapter Members

            public object Add(object uiElement)
            {
                if (uiElement is UltraToolbar)
                {
                    UltraToolbar toolbar = (UltraToolbar)uiElement;
                    if (!toolBarsCollection.Contains(toolbar))
                        toolBarsCollection.Add(toolbar);
                }

                return uiElement;
            }

            public void Remove(object uiElement)
            {
                if (uiElement is UltraToolbar)
                {
                    UltraToolbar toolbar = (UltraToolbar)uiElement;
                    if (toolBarsCollection.Contains(toolbar))
                        toolBarsCollection.Remove(toolbar);
                }
            }

            #endregion
        }
    }
}
