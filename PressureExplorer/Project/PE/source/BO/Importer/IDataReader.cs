using System;

namespace RWeb6.BO.Importer
{
    public interface IDataReader
    {
        int Line
        {
            get;
        }

        object this[int i]
        {
            get;
        }

        int FieldCount
        {
            get;
        }
        object GetValue(int i);
        bool Read();
        void Close();
        int GetValues(object[] values);
    }
}
