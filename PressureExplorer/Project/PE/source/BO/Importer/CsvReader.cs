using System;

namespace RWeb6.BO.Importer
{
    public class CsvReader : CharDelimitedReader
    {
        #region Constructor

        public CsvReader(string filePath)
            :base(filePath, ',')
        {
        }

        #endregion
    }
}
