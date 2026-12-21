using System;
using System.Collections;
using RWeb.Infrastructure.Interface;
using Infragistics.Win.UltraWinGrid;
namespace RWeb.Infrastructure.SharedUI.Interface
{
    public class CollectionEventArgs : EventArgs
    {
        private IList dataSource = null;
        private bool canEditUnit = false;
        private UnitSystem unitSystem = UnitSystem.METRIC;
        private Type dataType = null;
        private AllowAddNew addNewRow = AllowAddNew.No;
        private string layoutFilePath = "";
        private bool readOnly = false;
        
        public CollectionEventArgs()
        {
           
        }

        public IList DataSource
        {
            get { return dataSource; }
            set { dataSource=value; }
        }
       
        public Type DataType
        {
            get { return dataType; }
            set { dataType = value; }
        }

        public bool CanEditUnit
        {
            get { return canEditUnit; }
            set { canEditUnit = value; }
        }

        public UnitSystem UnitSystem
        {
            get { return unitSystem; }
            set { unitSystem = value; }
        }

        public AllowAddNew AddNewRow
        {
            get { return addNewRow; }
            set { addNewRow = value; }
        }

        public string LayoutFilePath
        {
            get { return layoutFilePath; }
            set { layoutFilePath = value; }
        }

        public bool ReadOnly
        {
            get { return readOnly; }
            set { readOnly = value; }
        }

    }
}
