using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasCurveDataSection : LasSection
    {
        public LasCurveDataSection(LasDocument doc)
        {
            base.lasDocument = doc;
        }

        //ARS-Task999 - for unwrapping LAS data
        private string[] getUnWrappedData(string[] data)
        {
            char[] delemeter = this.LasDocument.Version.Delimiter.ToString().ToCharArray();
            int curveCount = getCurveCount();
            int firstRow = 1;
            int lastRow = firstRow;
            int columnCount = 0;

            List<string> newRowData = new List<string>();
            newRowData.Add(data[0]);

            for (int i = 1; i < data.Length; i++)
            {
                
                //ARS-20120420 
                //to anticipate error caused by an empty line in rowdata
                //when an empty line found, we assumed that we already reach the end of data
                if (data[i] == null)
                    break;

                //count data column
                string[] doubleData = data[i].Split(delemeter, StringSplitOptions.RemoveEmptyEntries);
                columnCount += doubleData.Length;

                if (columnCount >= curveCount)
                {
                    lastRow = i;

                    string[] rowData = new string[lastRow - firstRow + 1];
                    Array.Copy(data, firstRow, rowData, 0, rowData.Length);

                    string rd = "";
                    rd = String.Join(new string(delemeter), rowData);
                    newRowData.Add(rd);
                    columnCount = 0;
                    firstRow = i + 1;
                }
                
            }

            string[] wrappedData = newRowData.ToArray();
            return wrappedData;
        }

        //modified: arnold 20110105
        public override void Initialize(string[] data)
        {
            //ARS-Task999 - Test for LAS file issue (20110804)
            //isNewCode = true -> support wrapped LAS file
            //bool isNewCode = false;

            //assume all LAS data is wrapped, so we must unwrap it first
            data = getUnWrappedData(data);

            //remarked by arnold, 20110105,
            //but later we still use this code because data is already unwrapped using getWrappedData function
            this.Datalines = new LasDataLine[data.Length - 1];

            for (int i = 1; i < data.Length; i++)
            {
                LasCurveDataLine dataline = new LasCurveDataLine();
                dataline.Section = this;

                dataline.Initialize(data[i]);
                this.Datalines[i - 1] = dataline;
                dataline.Index = i - 1;
            }

            //wrong code
            //int curveCount = getCurveCount();
            //this.Datalines = LasCurveDataLine.Parse(data, curveCount, this.LasDocument.Version.Delimiter.ToString().ToCharArray());

            //foreach (LasCurveDataLine dataline in this.Datalines)
            //{
            //    dataline.Section = this;
            //}

            
        }

        private int getCurveCount()
        {
            int index = 0;
            for (int i = 0; i < this.lasDocument.Sections.Count; i++)
            {
                if (this.lasDocument.Sections[i].GetType() == typeof(LasCurveColumnDefinitionSection))
                    index = i;
            }
            return this.lasDocument.Sections[index].Datalines.Length;
        }

        public override string SectionTitle
        {
            get { return "A"; }
        }

        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
            foreach (LasDataLine line in Datalines)
                line.ReadToLasDocumentObject(visitor, data);
        }
    }
}
