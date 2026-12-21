using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public abstract class LasSection : LasNode
    {
        // tilde("~") starts a section
        public const char SECTION_TITLE_INDICATOR = '~';
        public static readonly char[] SECTION_TITLE_SEPARATOR = new char[] { ' ', '|', '\n' };


        public abstract void Initialize(string[] data);
        public LasDataLine[] Datalines;

        public LasParameterDataLine GetParameterDataLine(string mnemonic)
        {
            foreach (LasDataLine dataline in Datalines)
            {
                LasParameterDataLine lasParam = dataline as LasParameterDataLine;
                if (lasParam != null && string.Equals(lasParam.Mnemonic,mnemonic, StringComparison.CurrentCultureIgnoreCase))
                {
                    return lasParam;
                }                
            }

            //not found
            return null;
        }

        protected LasDocument lasDocument;
        public LasDocument LasDocument
        {
            get { return lasDocument; }
        }

        public abstract string SectionTitle{get;}
    }
}
