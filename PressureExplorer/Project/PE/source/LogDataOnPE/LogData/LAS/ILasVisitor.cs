using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.BO.LogData.LAS
{
    public interface ILasVisitor
    {
        void Visit(LasCurveColumnDefinitionSection node, object data);
        void Visit(LasVersionSection node, object data);
        void Visit(LasWellSection node, object data);
        void Visit(LasCurveDataSection node, object data);

        void Visit(LasColumnDataLine node, object data);
        void Visit(LasColumnDefinitionLine node, object data);
        void Visit(LasDataLine node, object data);
        void Visit(LasParameterDataLine node, object data);
        void Visit(LasCurveDataLine node, object data);

    }
}
