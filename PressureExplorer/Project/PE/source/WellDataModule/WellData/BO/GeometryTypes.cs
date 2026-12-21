using System;
using FW.Persistence.Interface;
using RWeb6.FW.Persistence;
using System.ComponentModel;
using RWeb6.FW.AttributeHandler;

namespace RWeb6.BO.WellData
{
    public class GeometryTypes : BOBaseGuid, IDeleteable
    {
        public GeometryTypes() { }

        private int geometryTypeCode;


        private string geometryDescr;



        [Primary(), DisplayName("GeometryTypeCode"), Browsable(true)]
        public int GeometryTypeCode
        {
            get { return geometryTypeCode; }
            set { geometryTypeCode = value; }
        }

        [DisplayName("GeometryDescr"), Browsable(true)]
        public string GeometryDescr
        {
            get { return geometryDescr; }
            set { geometryDescr = value; }
        }

        #region IDeleteable Members

        public void Delete()
        {
            string _sessionkey = Guid.NewGuid().ToString();
            this.Delete(_sessionkey);
            SessionManager.GetInstance().CloseSession(_sessionkey);
        }
        public void Delete(string sessionKey)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        #endregion
    }
}
