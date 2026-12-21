using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.BO.LogData.LAS;

namespace RWeb6.BO.LogData
{
    class test
    {
        [STAThread()]
        public static void Main(string[] args)
        {
            LasParser parser = new LasParser(@"C:\Documents and Settings\yangching\Desktop\EXAMPLE_WELL-1_RUN1_QUINT.las");
            RWebLasModel lasModel = new RWebLasModel();
            
            // get metadata
            parser.Parse(lasModel);
        }
    }
}
