using System;
using NHibernate;
using System.Data;
using NHibernate.SqlTypes;

namespace RWeb6.BO.Geology.IUserType
{
    public class YesNoType : NHibernate.IUserType

    {
        public bool IsMutable
        {
            get { return false; }
        }

        public Type ReturnedType
        {
            get { return typeof(YesNoType); }
        }

        public SqlType[] SqlTypes
        {
            get
            {
                return new SqlType[]{
                      NHibernateUtil.String.SqlType
                    }; 
            }
        }
        public object NullSafeGet(IDataReader rs, string[] names, object owner)
        {
            object obj = NHibernateUtil.String.NullSafeGet(rs, names[0]);

            if (obj == null) return null;

            string yesNo = (string)obj;

            switch (yesNo)
            {
                case "1" :
                    yesNo = "Y";
                    break;
                case "0" :
                    yesNo = "N";
                    break;
                default:
                    break;
            }

            if (yesNo != "Y" && yesNo != "N")
                throw new Exception("Expected data to be Y or N.");

            return yesNo == "Y";
        }

        public void NullSafeSet(IDbCommand cmd, object value, int index)
        {
            if (value == null)
            {
                ((IDataParameter)cmd.Parameters[index]).Value = DBNull.Value;
            }
            else
            {
                bool yes = (bool)value;
                ((IDataParameter)cmd.Parameters[index]).Value = yes ? "Y" : "N";
            }
        }

        public object DeepCopy(object value)
        {
            return value;
        }

        public object Replace(object original, object target, object owner)
        {
            return original;
        }

        public object Assemble(object cached, object owner)
        {
            return cached;
        }

        public object Disassemble(object value)
        {
            return value;
        }

        public new bool Equals(object x, object y)
        {
            if (ReferenceEquals(x, y)) return true;

            if (x == null || y == null) return false;

            return x.Equals(y);
        }

        public int GetHashCode(object x)
        {
            return x == null ? typeof(bool).GetHashCode() + 473 : x.GetHashCode();
        }

    }
}
