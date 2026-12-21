using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace RWeb.FW.Help.Constants
{
    internal class HelpFileNames
    {
        public static readonly string HELP_FOLDER = "Help";
        //public static readonly string ICON_FOLDER = "Icon";
        public static readonly string MAIN_HELP_FILE = Application.StartupPath + "\\" + HELP_FOLDER + "\\RWeb6Help.chm";
        public static readonly string HELP_CONFIG_FILE = Application.StartupPath + "\\HelpFiles.config";
        //public static readonly string PATH_FOR_LOAD_PE = Application.StartupPath + "\\" + ICON_FOLDER + "\\PE_Icon.ico";
        //public static readonly string PATH_FOR_LOAD_RWEB5 = Application.StartupPath + "\\" + ICON_FOLDER + "\\Pressure_Icon.ico";
        public const string MAP_FILE = "TestRWEB6Help.FW.Help.Resources.Map.h";
    }
}
