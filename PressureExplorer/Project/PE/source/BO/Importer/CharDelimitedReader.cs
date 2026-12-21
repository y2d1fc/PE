using System;
using System.IO;

namespace RWeb6.BO.Importer
{
    public class CharDelimitedReader : IDataReader
    {
        #region Variables

        private string filePath;
        private StreamReader sr = null;
        private string currentLine = null;
        private string[] lineElements;
        private int line = 0;
        private char delimiter;
        private int elementsCount;

        #endregion

        #region Constructor

        public CharDelimitedReader(string filePath, char delimiter)
        {
            if (!File.Exists(filePath))
            {
                throw new ImporterException("File does not exist.");
            }

            this.filePath = filePath;
            this.delimiter = delimiter;
            //sr = new StreamReader(filePath);
            sr = new StreamReader(filePath, System.Text.Encoding.Default);  // (or UTF-7) to allow detecting ° temperature degree!!
        }

        #endregion

        #region IDataReader Members

        public int Line
        {
            get { return line; }
        }

        public object this[int i]
        {
            get { return getElement(i); }
        }

        public int FieldCount
        {
            get
            {
                if (currentLine == null)
                {
                    return 0;
                }

                return lineElements.Length;
            }
        }

        public object GetValue(int i)
        {
            return getElement(i);
        }

        public bool Read()
        {
            currentLine = sr.ReadLine();
            line++;
            if (currentLine == null)
            {
                return false;
            }
            else
            {
                currentLine = checkDelimiterCount(currentLine);
                lineElements = currentLine.Split(delimiter);
                return true;
            }
        }

        public void Close()
        {
            sr.Close();
        }

        public int GetValues(object[] values)
        {
            if (values == null)
            {
                return 0;
            }

            if (currentLine == null)
            {
                values = null;
                return 0;
            }

            //values = new object[FieldCount];
            for (int i = 0; i < values.Length; i++)
            {
                values[i] = lineElements[i];
            }
            return FieldCount;
        }

        #endregion

        #region Utility

        private object getElement(int i)
        {
            if (currentLine == null)
            {
                throw new ImporterException("There is no current row.");
            }

            if (i >= lineElements.Length)
            {
                throw new ImporterException("Index is out of bound.");
            }
            return lineElements[i];
        }

        private string checkDelimiterCount(string line)
        {
            string[] elements = line.Split(delimiter);
            int delta = 0;
            if (elementsCount == 0)
                elementsCount = elements.Length;
            else if (elements.Length < elementsCount)
            {
                delta = elementsCount - elements.Length;
                for (int i = 0; i < delta; i++)
                    line += delimiter;
            }
            else if (elements.Length > elementsCount)
            {
                delta = elements.Length - elementsCount;
                for (int i = 0; i < delta; i++)
                {
                    int pos = line.LastIndexOf(delimiter);
                    line = line.Remove(pos);
                }
            }
            return line;
        }

        #endregion
    }
}
