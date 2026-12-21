using System;
using RWeb6.FW.Persistence;

namespace RWeb6.FW.Administration
{
    public class Logo : BOBaseGuid
    {
        #region Fields
        private char type;
        private string path;
        private string comments;
        private double width;
        private double height;
        private Byte[] image;
        #endregion

        #region Properties

        public Char Type
        {
            get
            {
                return type;
            }
            set
            {
                type = value;
            }
        }

        public string Path
        {
            get
            {
                return path;
            }
            set
            {
                path = value;
            }
        }

        public Byte[] Image
        {
            get
            {
                return image;
            }
            set
            {
                image = value;
            }
        }

        public string Comments
        {
            get
            {
                return comments;
            }
            set
            {
                comments = value;
            }
        }

        public double Width
        {
            get
            {
                return width;
            }
            set
            {
                width = value;
            }
        }

        public double Height
        {
            get
            {
                return height;
            }
            set
            {
                height = value;
            }
        }
        #endregion

    }
}
