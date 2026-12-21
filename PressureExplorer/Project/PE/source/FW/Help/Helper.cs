using System;
using System.Collections;
using System.IO;
using log4net;
using System.Windows.Forms;
using System.Reflection;

namespace RWeb6.FW.Help
{
    /// <summary>
    /// Provides context-sensitive help.
    /// </summary>
    /// <remarks>
    /// 28 jan 2008 : Created by wahyu 
    ///</remarks>
    public class Helper  
    {
        #region Constants

        public static readonly string HELP_FILE = Application.StartupPath + "\\PressureExplorerHelp.chm";

        #endregion

        #region Private members

        private Hashtable mappedControls = new Hashtable();
        private HelpProvider helpProvider = new HelpProvider();

        #endregion

        #region Logging

        private static ILog logger = LogManager.GetLogger(typeof(RWeb6.FW.Help.Helper));

        #endregion

        #region Constructor

        public Helper()
        {
            helpProvider.HelpNamespace = HELP_FILE;
            readMapFile();            
        }

        #endregion

        #region Public methods

        /// <summary>
        /// Links form to its matched topic id.
        /// </summary>
        /// <param name="form"></param>
        /// <returns></returns>
        public HelpProvider SetHelpSystem(Form form)
        {            
            if (!String.IsNullOrEmpty(helpProvider.HelpNamespace))
            {
                helpProvider.SetHelpKeyword(form, getTopicId(form.GetType().FullName));
                helpProvider.SetHelpNavigator(form, HelpNavigator.TopicId);
                return helpProvider;
            }
            else
            {
                logger.Warn("Help file not found!");
                return null;
            }
        }

        /// <summary>
        /// Links control to its matched topic id.
        /// </summary>
        /// <param name="control"></param>
        /// <returns></returns>
        public HelpProvider SetHelpSystem(Control control)
        {
            if (!String.IsNullOrEmpty(helpProvider.HelpNamespace))
            {
                helpProvider.SetHelpKeyword(control, getTopicId(control.GetType().FullName));
                helpProvider.SetHelpNavigator(control, HelpNavigator.TopicId);
                return helpProvider;
            }
            else
            {
                logger.Warn("Help file not found!");
                return null;
            }
        }

        #endregion

        #region Private methods

        private void readMapFile()
        {
            try
            {
                Assembly asm = Assembly.GetExecutingAssembly();
                Stream stream = asm.GetManifestResourceStream("RWeb6.FW.Help.Resources.Map.h");
                StreamReader sr = new StreamReader(stream);
                string line, key, value;
                while (sr.Read() > 0)
                {
                    line = sr.ReadLine();
                    line = line.Replace("MAP]", "").Replace("define ", "").Replace("IDH", "RWEB6").Replace("_", ".").Replace("#", "").Replace("\t", " ");
                    key = !String.IsNullOrEmpty(line) ? line.Substring(0, line.IndexOf(" ")) : string.Empty;
                    value = !String.IsNullOrEmpty(line) ? line.Substring(line.IndexOf(" "), line.Length - line.IndexOf(" ")).Trim() : string.Empty;
                    mappedControls.Add(key, value);
                }
            }
            catch (Exception ex)
            {
                logger.Error("Error opening help map file.", ex);
            }
        }

        private string getTopicId(string fullNameType)
        {
            foreach (DictionaryEntry de in mappedControls)
            {
                // check for match key
                fullNameType = fullNameType.ToUpper();
                if ((string)de.Key == fullNameType)
                {
                    return (string)de.Value;
                }
            }
            //TODO: if no match, set it same as the parent (form)
            return "";
        }

        #endregion

    }
}
