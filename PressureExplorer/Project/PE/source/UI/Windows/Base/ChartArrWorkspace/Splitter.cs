using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    public class Splitter : System.Windows.Forms.Splitter
    {
        private int mouseDownPosition;
        private int offset;

        public int Offset
        {
            get { return offset; }
            set { offset = value; }
        }
        protected override void OnMouseDown(System.Windows.Forms.MouseEventArgs e)
        {
            mouseDownPosition = Control.MousePosition.X;
            base.OnMouseDown(e);
        }

        protected override void OnSplitterMoved(System.Windows.Forms.SplitterEventArgs sevent)
        {
            Offset = Control.MousePosition.X - mouseDownPosition;
            base.OnSplitterMoved(sevent);
        }
    }
}
