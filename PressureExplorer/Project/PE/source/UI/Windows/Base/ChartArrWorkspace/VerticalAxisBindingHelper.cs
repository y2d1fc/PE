using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb6.UI.Windows.ChartWorkspace
{
    /// <summary>
    /// the virtual master y axis
    /// </summary>
    internal class VerticalAxisBindingHelper  : IVerticalAxis
    {

        private double maximum;
        private double minimum;
        private double increment;
        private int minorTickCount;
        private System.Drawing.Drawing2D.DashStyle majorGridLinesStyle;
        private System.Drawing.Color majorGridLinesColor;
        private bool majorGridLinesVisible;
        private System.Drawing.Color minorGridLinesColor;
        private System.Drawing.Drawing2D.DashStyle minorGridLinesStyle;
        private bool minorGridLinesVisible;


        public VerticalAxisBindingHelper()
        {
            dataBindings = new System.Windows.Forms.ControlBindingsCollection(this);
        }

        #region IVerticalAxis Members

        public double Maximum
        {
            get
            {
                return maximum;
            }
            set
            {
                maximum = value;
                OnPropertyChanged("Maximum");
            }
        }

        public double Minimum
        {
            get
            {
                return minimum;
            }
            set
            {
                minimum = value;
                OnPropertyChanged("Minimum");

            }
        }

        public double Increment
        {
            get
            {
                return increment;
            }
            set
            {
                increment = value;
                OnPropertyChanged("Increment");

            }
        }

        public int MinorTickCount
        {
            get
            {
                return minorTickCount;
            }
            set
            {
                minorTickCount = value;
                OnPropertyChanged("MinorTickCount");

            }
        }

        public System.Drawing.Drawing2D.DashStyle MajorGridLinesStyle
        {
            get
            {
                return majorGridLinesStyle;
            }
            set
            {
                majorGridLinesStyle = value;
                OnPropertyChanged("MajorGridLinesStyle");

            }
        }

        public System.Drawing.Color MajorGridLinesColor
        {
            get
            {
                return majorGridLinesColor;
            }
            set
            {
                majorGridLinesColor = value;
                OnPropertyChanged("MajorGridLinesColor");

            }
        }

        public bool MajorGridLinesVisible
        {
            get
            {
                return majorGridLinesVisible;
            }
            set
            {
                majorGridLinesVisible = value;
                OnPropertyChanged("MajorGridLinesVisible");

            }
        }

        public System.Drawing.Color MinorGridLinesColor
        {
            get
            {
                return minorGridLinesColor;
            }
            set
            {
                minorGridLinesColor = value;
                OnPropertyChanged("MinorGridLinesColor");

            }
        }

        public System.Drawing.Drawing2D.DashStyle MinorGridLinesStyle
        {
            get
            {
                return minorGridLinesStyle;
            }
            set
            {
                minorGridLinesStyle = value;
                OnPropertyChanged("MinorGridLinesStyle");

            }
        }

        public bool MinorGridLinesVisible
        {
            get
            {
                return minorGridLinesVisible;
            }
            set
            {
                minorGridLinesVisible = value;
                OnPropertyChanged("MinorGridLinesVisible");

            }
        }

        public void HideAxis()
        {
           
        }

        public void ShowAxis()
        {
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
                PropertyChanged(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));
        }

        #endregion

        #region IBindableComponent Members

        private System.Windows.Forms.BindingContext bindingContext;
        public System.Windows.Forms.BindingContext BindingContext
        {
            get
            {
                if (bindingContext == null)
                    bindingContext = new System.Windows.Forms.BindingContext();

                return bindingContext;
            }
            set
            {
                bindingContext = value;
            }
        }

        private System.Windows.Forms.ControlBindingsCollection dataBindings;
        public System.Windows.Forms.ControlBindingsCollection DataBindings
        {
            get { return dataBindings; }
        }

        #endregion

        #region IComponent Members

        public event EventHandler Disposed;

        private System.ComponentModel.ISite site;
        public System.ComponentModel.ISite Site
        {
            get
            {
                return site;
            }
            set
            {
                site = value;
            }
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            dataBindings.Clear();
            Disposed(this, new EventArgs());
        }

        #endregion
    }
}
