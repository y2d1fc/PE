using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public class LasCurveDataLine : LasDataLine
    {
        private LasSection section;
        private double[] data;
        private char[] delemeter;
        private int index;

        #region properties

        public override LasSection Section
        {
            get
            {
                return section;
            }
            set
            {
                section = value;
                delemeter = new char[] { section.LasDocument.Version.Delimiter };
            }
        }

        public int Index
        {
            get { return index; }
            internal set { index = value; }
        }

        #endregion


        public double[] Data
        {
            get { return data; }
        }

        public override void Initialize(string data)
        {
            //StringBuilder builder = new StringBuilder(data);
            string[] doubleData = data.Split(delemeter, StringSplitOptions.RemoveEmptyEntries);
            this.data = new double[doubleData.Length];
            for (int i = 0; i < doubleData.Length; i++)
            {
                this.data[i] = double.Parse(doubleData[i]);
            }
        }

        ////added: arnold 20110105
        //private void initialize(string[] data)
        //{
        //    //to manage WRAP data, join array items into a string data

        //    string rowData = "";
            
        //    rowData = String.Join(new string(delemeter), data);

        //    Initialize(rowData);
        //}

        ////added: arnold 20110105
        //public static LasDataLine[] Parse(string[] data, int curveCount, char[] delemeter)
        //{
        //    //method for handle WRAP and NO-WRAP data
        //    //all data assumed as WRAP data and will be converted into NO-WRAP data

        //    int firstRow = 1;
        //    int lastRow = firstRow;
        //    int columnCount = 0;

        //    List<LasCurveDataLine> dataList = new List<LasCurveDataLine>();

        //    for (int i = 1; i < data.Length; i++)
        //    {
        //        //count data column
        //        string[] doubleData = data[i].Split(delemeter, StringSplitOptions.RemoveEmptyEntries);
        //        columnCount += doubleData.Length;
                
        //        if (columnCount >= curveCount)
        //        {
        //            lastRow = i;

        //            string[] rowData = new string[lastRow - firstRow + 1];
        //            Array.Copy(data, firstRow, rowData, 0, rowData.Length);

        //            LasCurveDataLine current = new LasCurveDataLine();
        //            current.initialize(rowData);
        //            dataList.Add(current);

        //            columnCount = 0;
        //            firstRow = i + 1;
        //        }
        //    }

        //    LasDataLine[] result = dataList.ToArray();

        //    return result;
        //}


        public override void ReadToLasDocumentObject(ILasVisitor visitor, object data)
        {
            visitor.Visit(this, data);
        }
    }
}
