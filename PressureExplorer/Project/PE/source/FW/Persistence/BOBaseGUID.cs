using System;
using System.ComponentModel;

namespace RWeb6.FW.Persistence
{
	/// <summary>
	/// Summary description for BOBaseGUID.
	/// </summary>
	[Serializable]
	public class BOBaseGuid : BOBase, IEquatable<BOBaseGuid>
	{
		private Guid id;

		[Browsable(false)]
		public Guid ID
		{
			get { return id; }
			set { id = value; }
        }

        public bool Equals(BOBaseGuid obj)
        {
            if (ReferenceEquals(null, obj))
                return false;

            if (ReferenceEquals(this, obj))
                return true;

            return id == Guid.Empty && obj.id == Guid.Empty ? base.Equals(obj) : obj.id.Equals(id);
        }

	    public override bool Equals(object obj)
	    {
            if (ReferenceEquals(null, obj)) 
                return false;

            if (ReferenceEquals(this, obj)) 
                return true;

	        BOBaseGuid objGuid = obj as BOBaseGuid;

            return objGuid != null && Equals(objGuid);
	    }

	    public override int GetHashCode()
	    {
	        return id.GetHashCode();
	    }

	    public static bool operator ==(BOBaseGuid left, BOBaseGuid right)
	    {
	        return Equals(left, right);
	    }

	    public static bool operator !=(BOBaseGuid left, BOBaseGuid right)
	    {
	        return !Equals(left, right);
	    }
    }
}
