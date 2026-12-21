using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace RWeb6.BO.FormationPressure
{
    public class FormationPressureDataCol : BindingList<FormationPressureData>
    {
        public FormationPressureDataCol()
            :base()
        {
        }

        public FormationPressureDataCol(List<FormationPressureData> data)
            : base(data)
        {
        }

        protected override object AddNewCore()
        {
            FormationPressureData fpd = new FormationPressureData();
            this.Add(fpd);
            return fpd;
        }

        
    }
}