using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasDocument
    {
        private LasVersionSection version;
        private List<LasSection> sections;
        private LasWellSection well;

        #region properties

        public LasVersionSection Version
        {
            get { return version; }
            set { version = value; }
        }

        public LasWellSection Well
        {
            get { return well; }
            set { well = value; }
        }
        public List<LasSection> Sections
        {
            get { return sections; }
            set { sections = value; }
        } 
        #endregion

        public void Initialize(string lasFile)
        {
            TokenReader reader = new TokenReader(lasFile);
            Initialize(reader);
            reader.Close();
        }

        public void Initialize(TokenReader reader)
        {
            // version and well section must appare as the first and second section
            version = new LasVersionSection(this);
            version.Initialize(reader.GetSection());
            well = new LasWellSection(this);
            well.Initialize(reader.GetSection());

            sections = new List<LasSection>();
            sections.Add(version);
            sections.Add(well);


            string[] secData = reader.GetSection();
            while (secData != null)
            {
                LasSection sec = getNewSectionByTitle(secData[0]);

                //for now, ignore all unrecognized section
                if (sec != null)
                {

                    sec.Initialize(secData);
                    sections.Add(sec);
                }
                secData = reader.GetSection();
            }

        }

        private LasSection getNewSectionByTitle(string sectionTitle)
        {
            //remove "~"
            string title = sectionTitle.Remove(0,1);

            if (title.StartsWith("version", StringComparison.CurrentCultureIgnoreCase))
                return new LasVersionSection(this);
            else if (title.StartsWith("well", StringComparison.CurrentCultureIgnoreCase))
                return new LasWellSection(this);
            else if (title.StartsWith("curve", StringComparison.CurrentCultureIgnoreCase))
                return new LasCurveColumnDefinitionSection(this);
            else if (title.StartsWith("a", StringComparison.CurrentCultureIgnoreCase))
                return new LasCurveDataSection(this);
            else
                return null;  //unrecognised section

        }

        public void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            foreach (LasSection section in sections)
            {
                section.ReadToLasDocumentObject(visitor, data);
            }
        }
    }
}
