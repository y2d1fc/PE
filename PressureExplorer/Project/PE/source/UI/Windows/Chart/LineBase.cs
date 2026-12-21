using System.ComponentModel;


namespace RWeb6.UI.Windows.Chart
{
    public class LineBase : INotifyPropertyChanged
    {
        private double x1, x2, y1, y2;

        public LineBase(XYChart chart)
        {

        }

        #region Properties

        public double X1
        {
            get { return x1; }
            set { x1 = value; }
        }

        public double X2
        {
            get { return x2; }
            set { x2 = value; }
        }

        public double Y1
        {
            get { return y1; }
            set { y1 = value; }
        }

        public double Y2
        {
            get { return y2; }
            set { y2 = value; }
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propName)
        {
            if(PropertyChanged!=null)
                PropertyChanged(this,new PropertyChangedEventArgs(propName));
        }

        #endregion
    }
}
