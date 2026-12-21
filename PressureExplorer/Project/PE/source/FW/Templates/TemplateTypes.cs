using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

namespace RWeb6.FW.Templates
{
    public static class TemplateTypes
    {

        private static Dictionary<string, List<string>> knownTemplateTypes;

        static  TemplateTypes()
        {
            knownTemplateTypes = new Dictionary<string, List<string>>();

            // known template sub types for 'QueryTemplate' Record type in RWeb5
            knownTemplateTypes.Add("QueryTemplate", new List<string>());
            knownTemplateTypes["QueryTemplate"].Add("Bit Data");
            knownTemplateTypes["QueryTemplate"].Add("Core Data");
            knownTemplateTypes["QueryTemplate"].Add("LWD Data");
            knownTemplateTypes["QueryTemplate"].Add("Discussions");
            knownTemplateTypes["QueryTemplate"].Add("Lessons Learnt");
            knownTemplateTypes["QueryTemplate"].Add("Cuttings Data");
            knownTemplateTypes["QueryTemplate"].Add("Wireline Data");
            knownTemplateTypes["QueryTemplate"].Add("Morning Reports");
            knownTemplateTypes["QueryTemplate"].Add("Survey Data");
            knownTemplateTypes["QueryTemplate"].Add("Well Data");
            knownTemplateTypes["QueryTemplate"].Add("Mud Log Data");
            knownTemplateTypes["QueryTemplate"].Add("Platform Data");
            knownTemplateTypes["QueryTemplate"].Add("People Data");

        }

        /// <summary>
        /// Get a collection of template types
        /// </summary>
        public static Dictionary<string, List<string>> KnownTemplateTypes
        {
            get { return TemplateTypes.knownTemplateTypes; }
        }
    }
}
