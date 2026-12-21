using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows.Forms;
using Microsoft.Practices.CompositeUI;
using Microsoft.Practices.CompositeUI.Services;
using Microsoft.Practices.CompositeUI.Configuration;
using Microsoft.Practices.CompositeUI.Collections;
using Microsoft.Practices.CompositeUI.SmartParts;
using RWeb.FW.Help.Constants;
using RWeb.FW.Help.Views;
using Microsoft.Practices.ObjectBuilder;
using System.Reflection;
using System.Xml;
using Microsoft.Practices.CompositeUI.EventBroker;

namespace RWeb.FW.Help.Services
{
    [Service(typeof(IHelpService))]
    public class Helper : IHelpService
    {
        #region Event Publications

        [EventPublication(EventTopicNames.OnlineHelpSet, PublicationScope.Global)]
        public event EventHandler<OnlineHelpEventArgs> OnlineHelpSet;

        #endregion

        #region Const & Variables

        public static WorkItem RootWorkItem = null;
        private const string AppSettingsSectionName = "appSettings";
        private static SortedList helpFiles = new SortedList();
        private string requestingControl = string.Empty;
        private static Hashtable topics = new Hashtable();
        private static Helper helperInstance = null;

        private static readonly string HELP_FOLDER = Application.StartupPath + "\\Help\\";
        private const string HELP_INFO_FILE_EXTENSION = ".xml";
        private const string HELP_INFO_XML_FILE = @"Help\HelpInfo.xml";
        private const string HELP_INFO_ELEMENT = "HelpInfo";
        private const string MODULE_NUMBER_ELEMENT = "ModuleNumber";
        private const string HELP_FILE_ELEMENT = "HelpFile";
        private const string CONTROL_ELEMENT = "Control";
        private const string TOPIC_ELEMENT = "Topic";
        private const string CONTROL_ELEMENT_NAME_ATTRIBUTE = "Name";
           

        #endregion

        #region Accessors

        public static Helper HelperInstance
        {
            get
            {
                if (helperInstance == null)
                {
                    helperInstance = new Helper();
                }

                return helperInstance;
            }
        }

        public static SortedList HelpFiles
        {
            get { return helpFiles; }
        }

        #endregion

        #region IHelpService Members

        public void RegisterHelpFile(string moduleNumber, string helpFile)
        {
            AddHelpFile(moduleNumber, helpFile);
        }

        public void ShowHelp()
        {
            System.Diagnostics.Process.Start(HelpFileNames.MAIN_HELP_FILE);
            
            //ARS-Task2-Remarked
            //Viewer.Current.Visible = true;
            //Viewer.Current.Activate();
        }

        public void ShowHelp(string topicEntry)
        {
            if (topicEntry == string.Empty)
            {
                ShowHelp();
                return;
            }
            Viewer.Current.TopicEntry = topicEntry;
            Viewer.Current.OpenTopicEntry(topicEntry);
            ShowHelp();
        }

        public Form SetContextSensitiveHelp(Form form, string requestedTopicName)
        {
            if (!topics.ContainsKey(form.Name))
            {
                topics.Add(form.Name, requestedTopicName);
                this.requestingControl = form.Name;
                form.KeyPreview = true;
                form.HelpRequested += new HelpEventHandler(formOrControl_HelpRequested);
            } 
            return form;
        }

        public Control SetContextSensitiveHelp(Control control, string requestedTopicName)
        {
            if (!topics.ContainsKey(control.Name))
            {
                topics.Add(control.Name, requestedTopicName);
                this.requestingControl = control.Name;
                control.HelpRequested += new HelpEventHandler(formOrControl_HelpRequested);
            }
            return control;
        }

        void formOrControl_HelpRequested(object sender, HelpEventArgs hlpevent)
        {
            try
            { 
                string controlName = (sender as Control).Name;
                string topic = getTopic(controlName);
                ShowHelp(topic);
            }
            catch (Exception ex)
            {
                // TODO: wahyu --> Change to log!!
                MessageBox.Show(ex.Message);
            }
        }

        public void GetHelp(WorkItem rootWorkItem)
        {          
            Helper.HelperInstance.SetHelp(rootWorkItem, null);
        }

        public void GetHelp(Control mainView)
        {
            OnlineHelpEventArgs e = new OnlineHelpEventArgs();
            e.control = mainView;
            OnOnlineHelpSet(e);
        }

        #endregion

        #region Private static methods

        private static void AddHelpFile(string moduleNumber, string helpFile)
        {
            if (!helpFiles.Contains(moduleNumber.ToString()))
            {
                helpFiles.Add(moduleNumber.ToString(), helpFile.ToString());
            }
        }

        #endregion

        #region Private Methods

        private void addTopic(string controlName, string topicName)
        {
            if (!topics.Contains(controlName))
            {
                topics.Add(controlName, topicName);
            }
        }

        private string getTopic(string controlName)
        {
            if (topics.Contains(controlName))
            {
                return topics[controlName].ToString();
            }
            return string.Empty;
        }

        private string getModuleName(string assemblyname)
        {
            assemblyname = assemblyname.Substring(0, assemblyname.Length - 4);
            string result = "";
            string[] temp = assemblyname.Split(new char[] { '.' });

            foreach (string i in temp)
            {
                result = result + i;
            }
            return result;
        }

        private object getSmartPart(WorkItem rootWorkItem, Type type)
        {
            ManagedObjectCollection<WorkItem> workItems = rootWorkItem.WorkItems;
            foreach (KeyValuePair<string, WorkItem> item in workItems)
            {
                ManagedObjectCollection<IWorkspace> workSpaces = item.Value.Workspaces;
                foreach (KeyValuePair<string, IWorkspace> ws in workSpaces)
                {
                    ReadOnlyCollection<object> smartParts = ws.Value.SmartParts;
                    foreach (object smartPart in smartParts)
                    {
                        //string info = "Type = " + type.FullName + "\nWorkspace = (Key: " + ws.Key.ToString() + " - Value: " + ws.Value.ToString() 
                        //    + ") \nSmart Part = " + smartPart.ToString();

                        if (smartPart.GetType() == type)
                        {
                            //MessageBox.Show(info);
                            return smartPart;
                        }
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Each module must call the GetHelp(control) to run this method. 
        /// This method is required to run by each module to merge the help file and set context-sensitive help.
        /// </summary>
        /// <param name="rootWorkItem"></param>
        private void SetHelp(WorkItem rootWorkItem, Control mainView)
        {

            string moduleNumber = string.Empty;
            string helpFile = string.Empty;
            string controlName = string.Empty;
            string topicName = string.Empty;
            Control control = null;
            PropertyInfo propertyInfo = null;

            IModuleInfo[] modules = moduleEnumerator.EnumerateModules();
            foreach (ModuleInfo i in modules)
            {
                string module = getModuleName(i.AssemblyFile.ToString());
                
                //System.Reflection.Assembly asm = System.Reflection.Assembly.LoadFrom(Application.StartupPath + "\\" + i.AssemblyFile.ToString());
                
                //ARS-Help
                System.Reflection.Assembly asm = System.Reflection.Assembly.LoadFrom(Application.StartupPath + "\\" + i.AssemblyFile.Substring(0, i.AssemblyFile.IndexOf(",")) + ".DLL");
                //System.Reflection.Assembly asm = System.Reflection.Assembly.LoadFrom(i.AssemblyFile.Substring(0, i.AssemblyFile.IndexOf(",")) + ".DLL");                                
                
                Type[] types = asm.GetTypes();
                foreach (Type type in types)
                {
                    if (type.GetInterface(typeof(IRWeb6HelpService).ToString()) != null)
                    {
                        control = getSmartPart(rootWorkItem, type) as Control;
                        if (control == null && mainView != null && type == mainView.GetType()) control = mainView;

                        foreach (FileInfo fi in new DirectoryInfo(HELP_FOLDER).GetFiles())
                        {
                            if (fi.Extension.ToUpper() == HELP_INFO_FILE_EXTENSION.ToUpper())
                            {
                                using (XmlReader reader = XmlReader.Create(fi.FullName))
                                {
                                    reader.Read();

                                    if (reader.Name == HELP_INFO_ELEMENT)
                                    {
                                        while (reader.Read())
                                        {
                                            if (reader.IsStartElement())
                                            {
                                                switch (reader.Name)
                                                {
                                                    case MODULE_NUMBER_ELEMENT:
                                                        moduleNumber = reader.ReadElementContentAsString();
                                                        break;
                                                    case HELP_FILE_ELEMENT:
                                                        helpFile = reader.ReadElementContentAsString();
                                                        if (moduleNumber != string.Empty && helpFile != string.Empty)
                                                        {
                                                            string chmFile = HELP_FOLDER.ToString() + helpFile;
                                                            RegisterHelpFile(moduleNumber, chmFile);
                                                        }
                                                        break;
                                                    case CONTROL_ELEMENT:
                                                        if (reader.GetAttribute(CONTROL_ELEMENT_NAME_ATTRIBUTE) != null)
                                                        {
                                                            controlName = reader.GetAttribute(CONTROL_ELEMENT_NAME_ATTRIBUTE).ToString();
                                                            
                                                            propertyInfo = type.GetProperty(controlName);

                                                            reader.Read();
                                                            if (reader.IsStartElement())
                                                            {
                                                                switch (reader.Name)
                                                                {
                                                                    case TOPIC_ELEMENT:
                                                                        topicName = reader.ReadElementContentAsString();
                                                                        if (propertyInfo != null && control != null)
                                                                        {
                                                                            SetContextSensitiveHelp(propertyInfo.GetValue(control, null) as Control, topicName);
                                                                        }
                                                                        else if (propertyInfo == null && control != null)
                                                                        {
                                                                            SetContextSensitiveHelp(control, topicName);
                                                                        }
                                                                        break;
                                                                }
                                                            }
                                                        }
                                                        break;

                                                } // switch (reader.Name)
                                            }

                                        }
                                    } // if reader.Name == HELP_INFO_ELEMENT

                                }
                            }
                        }
                    }
                }
            }

        }

        #endregion

        #region Service Dependencies

        private static IModuleEnumerator moduleEnumerator;

        [ServiceDependency]
        public static IModuleEnumerator ModuleEnumerator
        {
            set { moduleEnumerator = value; }
        }

        #endregion

        #region Event Handlers

        protected virtual void OnOnlineHelpSet(OnlineHelpEventArgs eventArgs)
        {
            if (OnlineHelpSet != null)
            {
                OnlineHelpSet(this, eventArgs);
                SetHelp(RootWorkItem, eventArgs.control);
            }
        }

        #endregion

        #region Event Subscriptions

        [EventSubscription(EventTopicNames.RootWorkItemSet, ThreadOption.UserInterface)]
        public void OnRootWorkItemSet(object sender, EventArgs eventArgs)
        {//TODO: Add your code here

        }

        #endregion

        #region Commented Out

        //private static ExeConfigurationFileMap fileMap;
        //private static Configuration config;

        //private static void getConfig()
        //{
        //    fileMap = new ExeConfigurationFileMap();
        //    //fileMap.ExeConfigFilename = System.Windows.Forms.Application.StartupPath + "\\HelpFiles.Config";
        //    fileMap.ExeConfigFilename = HelpFileNames.HELP_CONFIG_FILE;
        //    config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
        //}

        //private static void AddHelpFile(string moduleNumber, string helpFile)
        //{
        // Using config file
        //getConfig();
        //if (config.AppSettings.Settings[moduleNumber] != null)
        //{
        //    config.AppSettings.Settings[moduleNumber].Value = helpFile;
        //}
        //else
        //{
        //    config.AppSettings.Settings.Add(moduleNumber, helpFile);
        //}

        //config.Save(ConfigurationSaveMode.Modified);
        //ConfigurationManager.RefreshSection(AppSettingsSectionName);         
        //}

        //internal static string[] ReadHelpFileConfig()
        //{
        //    getConfig();
        //    string[] keys = config.AppSettings.Settings.AllKeys;
        //    string[] values = null;
        //    Array.Sort(keys);

        //    for (int i = 0; i < keys.Length; i++)
        //    {
        //        //MessageBox.Show(config.AppSettings.Settings[keys[i]].Value.ToString().ToUpper());
        //        keys[i] = Application.StartupPath + "\\" + config.AppSettings.Settings[keys[i]].Value.ToString();
        //    }

        //    return keys;

        //    // Test

        //    //new Viewer().Show();

        //}

        #endregion

    }
}
