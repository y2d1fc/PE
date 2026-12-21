using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using RWeb.Infrastructure.Interface;
using RWeb.Infrastructure.Module.Constants;
using RWeb6.FW.Persistence;
using RWeb.Infrastructure.Security.Authentication.Interface;
using RWeb.Infrastructure.Security.RWeb6Security;

namespace RWeb6.FW.Templates
{
    public class TemplateFacade
    {
        private readonly CommandFactory commandFactory = new CommandFactory();

        #region persistence

        public static Template GetTemplate(string sessionKey, Guid id)
        {
            return new ObjectLoader().Load(sessionKey, typeof(Template), id) as Template;
        }

        public static TemplateFolder GetFolder(string sessionKey, Guid id)
        {
            return new ObjectLoader().Load(sessionKey, typeof(TemplateFolder), id) as TemplateFolder;
        }

        public void Delete(string sessionKey, Template template)
        {
            TemplateFolder tf = template.TemplateFolder;
            delete(sessionKey, template);
            if (tf.Templates.Contains(template))
                tf.Templates.Remove(template);
        }

        public void Delete(string sessionKey, TemplateFolder templateFolder)
        {

            for (int i = templateFolder.Templates.Count - 1; i >= 0; i--)
                Delete(sessionKey, (Template)templateFolder.Templates[i]);
            for (int i = templateFolder.SubFolders.Count - 1; i >= 0; i--)
                Delete(sessionKey, (TemplateFolder)templateFolder.SubFolders[i]);

            delete(sessionKey, templateFolder);
            templateFolder.ParentFolder.SubFolders.Remove(templateFolder);
        }

        public static void Save(string sessionKey, Template template)
        {
            template.ModifiedDate = DateTime.Now;
            new ObjectSaver().Save(sessionKey, template);
        }

        public static void Save(string sessionKey, TemplateFolder templateFolder)
        {
            new ObjectSaver().Save(sessionKey, templateFolder);
        }

        public static TemplateFolder GetSharedTemplatesFolder(string sessionKey)
        {
            return getTopFolder(sessionKey, RootFolders.SHARED_TEMPLATES);
        }

        public static TemplateFolder GetNewTemplatesFolder(string sessionKey)
        {
            return getTopFolder(sessionKey, RootFolders.NEW_TEMPLATES);
        }

        public static TemplateFolder GetUserTemplatesFoler(string sessionKey)
        {
            TemplateFolder userFolder = getTopFolder(sessionKey, RootFolders.USER_TEMPLATE);

            // create  folder for the user if it's the first time he try to get it
            if (userFolder == null)
            {
                userFolder = new TemplateFolder();
                userFolder.Name = RootFolders.USER_TEMPLATE;
                userFolder.ParentFolder = null;
                userFolder.IsInternalUse = true;
                userFolder.IsPrivateFolder = true;
                userFolder.SubFolders = new ArrayList();
                userFolder.Templates = new ArrayList();

                //RWeb5User user = Principal.CurrentPrincipal.Identity as RWeb5User;
                userFolder.User = userFolder.ID;

                Save(sessionKey, userFolder);
            }

            return userFolder;
        }

        #endregion

        #region private methods

        private static TemplateFolder getTopFolder(string sessionKey, string folderName)
        {
            ObjectLoader ol = new ObjectLoader();

            TemplateFolder folder = (TemplateFolder)ol.Load(sessionKey, typeof(TemplateFolder), "IsInternalUse", true, "Name", folderName);

            //TODO: create and save the folder if it is not exist
            if (folder == null)
            {
                TemplateFolder tf = new TemplateFolder();
                tf.Name = folderName;
                tf.ParentFolder = null;
                tf.SubFolders = new List<TemplateFolder>();
                tf.IsPrivateFolder = true;
                tf.IsInternalUse = true;
                //tf.User
            }

            return folder;
        }

        private void delete(String sessionKey, object obj)
        {
            commandFactory.Execute(ActionNames.Delete, this, sessionKey, obj);
        }

        #endregion

        #region about virtual path

        public static string BuildPath(TemplateFolder folder)
        {
            StringBuilder builder = new StringBuilder();

            while (folder.ParentFolder != null)
            {
                if (folder.IsPrivateFolder)
                    builder.Insert(0, folder.Name + @":\");
                else
                    builder.Insert(0, folder.Name + "\\");

                folder = folder.ParentFolder;
            }

            return builder.ToString();
        }

        public static string BuildPath(Template template)
        {
            return BuildPath(template.TemplateFolder) + string.Format("{0}.{1}", template.Name, template.BaseType);
        }

        public static bool IsTemplateFile(string path)
        {
            string extension = System.IO.Path.GetExtension(path);
            return !string.IsNullOrEmpty(extension);
        }

        #endregion

        public static Template CreateNewTemplate()
        {
            Template t = new Template();
            t.CreatedDate = DateTime.Now;
            t.CreatedByUser = ((RWeb5User)Principal.CurrentPrincipal.Identity).ID;
            t.IsInternalUse = false;
            t.IsPrivateTemplate = false;
            return t;
        }

        internal static class RootFolders
        {
            public static string SHARED_TEMPLATES = "Shared Templates";
            public static string NEW_TEMPLATES = "New Templates";
            public static string USER_TEMPLATE
            {
                get { return Principal.CurrentPrincipal.Identity.Name; }
            }
        }
    }
}
