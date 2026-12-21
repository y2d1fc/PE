using System;

namespace RWeb6.UI.Windows.Chart.ChartTools
{
    public class ChartToolNotFoundException : Exception
    {
        private string toolName;
        public ChartToolNotFoundException(string toolName)
        {
            this.toolName = toolName;
        }

        public override string Message
        {
            get
            {
                return "the tool with the name " + toolName + " is not found";
            }
        }
    }
}
