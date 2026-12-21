using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.Geology
{
    public class FormationEnum
    {
        public FormationEnum() { }

        public enum FormationCurrency
        {
            Yes,
            No
        }

        public enum FormationStatus
        {
            Informal,
            Described,
            Briefly_Described,
            Probably_Misspelt,
            Defined,
            Fully_Described,
            Redefined,
            Reserved,
            Mentioned
        }
    }
}
