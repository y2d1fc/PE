using System;
using System.Data;
using RWeb6.FW.Units;

namespace RWeb6.BO.Importer
{
    public class DataImportColumn : DataColumn
    {
        #region Variables

        private Unit unit;

        #endregion

        #region Constructor

        public DataImportColumn()
            : base()
        {
        }

        public DataImportColumn(string columnName)
            : base(columnName)
        {
        }

        public DataImportColumn(string columnName, Type dataType)
            : base(columnName, dataType)
        {
        }

        public DataImportColumn(string columnName, Type dataType, string expr)
            : base(columnName, dataType, expr)
        {
        }

        public DataImportColumn(string columnName, Type dataType, string expr, MappingType type)
            : base(columnName, dataType, expr, type)
        {
        }

        #endregion

        #region Accessors

        public Unit Unit
        {
            get { return unit; }
            set { unit = value; }
        }

        #endregion
    }
}
