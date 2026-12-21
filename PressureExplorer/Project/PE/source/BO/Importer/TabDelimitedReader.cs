using System;

namespace RWeb6.BO.Importer
{
    public class TabDelimitedReader : CharDelimitedReader
    {
        public TabDelimitedReader(string filePath)
            : base(filePath, '\t')
        {
        }
    }
}
