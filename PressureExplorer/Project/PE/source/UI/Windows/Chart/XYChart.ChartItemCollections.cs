using System;
using System.Collections;
using System.Collections.Generic;
using Steema.TeeChart.Drawing;

namespace RWeb6.UI.Windows.Chart
{
    partial class XYChart
    {
        // the posible intersectPoints of the ChartLines
        private List<LineIntersectPoint> intersectPoints = new List<LineIntersectPoint>();

        public IList<LineIntersectPoint> IntersectPoints
        {
            get { return intersectPoints.AsReadOnly(); }
        }

        /// <summary>
        /// encapsulate the logic of creating, deleting, and any other operations related to
        /// the collection of chart items
        /// </summary>
        #region inner classes for HorizontalLine, gradientLine, Text collection

        public class HorizontalLineCollection : IList, IEnumerable, ICollection
        {
            private XYChart owner;
            private IList<ChartHorizontalLine> horizontalLines = new List<ChartHorizontalLine>();

            public HorizontalLineCollection(XYChart owner)
            {
                this.owner = owner;
            }

            #region public methods

            public virtual ChartHorizontalLine Add(double y, double x1, double x2)
            {
                ChartHorizontalLine chl = new ChartHorizontalLine(owner, y, x1, x2);
                return add(chl);
            }

            public virtual void Remove(ChartHorizontalLine item)
            {
                if (horizontalLines.Contains(item))
                {
                    owner.OnChartControlRemoving(item);

                    if (owner.GetComponentSelected(item))
                        owner.SetSelectedComponents(new object[] { item }, System.ComponentModel.Design.SelectionTypes.Remove);

                    horizontalLines.Remove(item);
                    item.Delete();
                }
                //do nothing if the chartHorizontalLine is not in the collection
            }

            public void RemoveAt(int index)
            {
                if (horizontalLines.Count <= index || index < 0)
                    throw new ArgumentOutOfRangeException("index", "the index are too big or smaller then 0");

                owner.OnChartControlRemoving(horizontalLines[index]);
                horizontalLines.RemoveAt(index);
            }

            public int IndexOf(ChartHorizontalLine item)
            {
                return horizontalLines.IndexOf(item);
            }

            public bool Contains(ChartHorizontalLine item)
            {
                return horizontalLines.Contains(item);
            }

            public void Clear()
            {
                if (horizontalLines.Count > 0)
                    for (int i = horizontalLines.Count - 1; i >= 0; i--)
                    {
                        this.Remove(horizontalLines[i]);
                    }
            }

            #endregion

            #region public properties

            public int Count
            {
                get { return horizontalLines.Count; }
            }

            public bool IsReadOnly
            {
                get { return false; }
            }

            public XYChart Owner
            {
                get { return owner; }
            }

            public ChartHorizontalLine this[int index]
            {
                get { return horizontalLines[index]; }
                //TODO: make this indexer readonly(remove set accessor)????
                set { horizontalLines[index] = value; }
            }

            #endregion

            #region utility methods

            protected ChartHorizontalLine add(ChartHorizontalLine item)
            {
                horizontalLines.Add(item);
                owner.OnChartControlAdded(item);
                return item;
            }

            private void checkType(object valueToCheck, string parameterName)
            {
                if (!(valueToCheck is ChartHorizontalLine))
                {
                    throw new ArgumentException("Parameter must be of type ChartHorizontalLine", parameterName);
                }
            }

            #endregion

            #region IList Members

            int IList.Add(object value)
            {
                checkType(value, "value");
                add((ChartHorizontalLine)value);
                return IndexOf((ChartHorizontalLine)value);

            }

            void IList.Clear()
            {
                this.Clear();
            }

            bool IList.Contains(object value)
            {
                checkType(value, "value");
                return this.Contains((ChartHorizontalLine)value);
            }

            int IList.IndexOf(object value)
            {
                checkType(value, "value");
                return IndexOf((ChartHorizontalLine)value);
            }

            void IList.Insert(int index, object value)
            {
                checkType(value, "value");
                throw new NotSupportedException("the operation is not supported");
            }

            bool IList.IsFixedSize
            {
                get { return false; }
            }

            bool IList.IsReadOnly
            {
                get { return this.IsReadOnly; }
            }

            void IList.Remove(object value)
            {
                checkType(value, "value");
                this.Remove((ChartHorizontalLine)value);
            }

            void IList.RemoveAt(int index)
            {
                RemoveAt(index);
            }

            object IList.this[int index]
            {
                get
                {
                    return this[index];
                }
                set
                {
                    checkType(value, "value");
                    this[index] = (ChartHorizontalLine)value;
                }
            }

            #endregion

            #region ICollection Members

            void ICollection.CopyTo(Array array, int index)
            {
                new ArrayList((ICollection)horizontalLines).CopyTo(array, index);
               // horizontalLines.CopyTo((ChartHorizontalLine[])array, index);
            }

            int ICollection.Count
            {
                get { return this.Count; }
            }

            bool ICollection.IsSynchronized
            {
                get { return false; }
            }

            object ICollection.SyncRoot
            {
                get { return null; }
            }

            #endregion

            #region IEnumerable Members

            IEnumerator IEnumerable.GetEnumerator()
            {
                return horizontalLines.GetEnumerator();
            }

            #endregion


        }

        public class ChartLineCollection : IList, IEnumerable, ICollection
        {
            private IList<ChartLine> chartLines = new List<ChartLine>();
            private XYChart owner;

            public ChartLineCollection(XYChart owner)
            {
                this.owner = owner;
            }

            #region public methods

            public ChartLine Add(double x1, double y1, double x2, double y2)
            {
                return Add(new PointDouble(x1, y1), new PointDouble(x2, y2));
            }

            public virtual ChartLine Add(PointDouble startPos, PointDouble endPos)
            {
                ChartLine chl = new ChartLine(owner, startPos, endPos);
                return add(chl);
            }

            public virtual TrendLine Add(IList<XYChartSeriesPoint> gradientPoints)
            {
                TrendLine tl = new TrendLine(owner, gradientPoints);
                return (TrendLine)add(tl);
            }

            public void Remove(ChartLine item)
            {
                if (chartLines.Contains(item))
                {
                    owner.OnChartControlRemoving(item);

                    if (owner.GetComponentSelected(item))
                        owner.SetSelectedComponents(new object[] { item }, System.ComponentModel.Design.SelectionTypes.Remove);

                    chartLines.Remove(item);

                    if (owner.intersectPoints.Count > 0)
                        for (int i = owner.intersectPoints.Count - 1; i >= 0; i--)
                        {
                            if (owner.intersectPoints[i].IsOnLine(item))
                            {
                                owner.intersectPoints[i].Dispose();
                                owner.intersectPoints.RemoveAt(i);
                            }
                        }

                    item.Delete();
                }
                //do nothing if the chartHorizontalLine is not in the collection
            }

            public void RemoveAt(int index)
            {
                if (chartLines.Count <= index || index < 0)
                    throw new ArgumentOutOfRangeException("index", "the index are too big or smaller then 0");
                Remove(chartLines[index]);
            }

            public int IndexOf(ChartLine item)
            {
                return chartLines.IndexOf(item);
            }

            public bool Contains(ChartLine item)
            {
                return chartLines.Contains(item);
            }

            public void Clear()
            {
                if (chartLines.Count > 0)
                    for (int i = chartLines.Count - 1; i >= 0; i--)
                    {
                        this.Remove(chartLines[i]);
                    }
            }

            #endregion

            #region public properties

            public int Count
            {
                get { return chartLines.Count; }
            }

            public bool IsReadOnly
            {
                get { return false; }
            }

            public XYChart Owner
            {
                get { return owner; }
            }

            public ChartLine this[int index]
            {
                get { return chartLines[index]; }
                //TODO: make this indexer readonly(remove set accessor)????
                set { chartLines[index] = value; }
            }

            #endregion

            #region private utility

            private void checkType(object valueToCheck, string parameterName)
            {
                if (!(valueToCheck is ChartLine))
                {
                    throw new ArgumentException("Parameter must be of type ChartLine", parameterName);
                }
            }

            #endregion

            #region IList Members

            int IList.Add(object value)
            {
                checkType(value, "value");
                this.add((ChartLine)value);
                return chartLines.IndexOf((ChartLine)value);
            }

            void IList.Clear()
            {
                this.Clear();
            }

            bool IList.Contains(object value)
            {
                checkType(value, "value");
                return this.Contains((ChartLine)value);
            }

            int IList.IndexOf(object value)
            {
                checkType(value, "value");
                return this.IndexOf((ChartLine)value);
            }

            void IList.Insert(int index, object value)
            {
                throw new NotSupportedException("the operation is not supported");
            }

            bool IList.IsFixedSize
            {
                get { return false; }
            }

            bool IList.IsReadOnly
            {
                get { return false; }
            }

            void IList.Remove(object value)
            {
                checkType(value, "value");
                Remove((ChartLine)value);

            }

            void IList.RemoveAt(int index)
            {
                RemoveAt(index);
            }

            object IList.this[int index]
            {
                get
                {
                    return this[index];
                }
                set
                {
                    this[index] = (ChartLine)value;
                }
            }

            #endregion

            #region ICollection Members

            void ICollection.CopyTo(Array array, int index)
            {
                new ArrayList((ICollection)chartLines).CopyTo(array, index);

            }

            int ICollection.Count
            {
                get { return Count; }
            }

            bool ICollection.IsSynchronized
            {
                get { return false; }
            }

            object ICollection.SyncRoot
            {
                get { return null; }
            }

            #endregion

            #region IEnumerable Members

            IEnumerator IEnumerable.GetEnumerator()
            {
                return chartLines.GetEnumerator();
            }

            #endregion

            protected ChartLine add(ChartLine item)
            {
                // add any posible intersection point
                foreach (ChartLine line in chartLines)
                {
                    LineIntersectPoint intersection = new LineIntersectPoint(owner, line, item);
                    owner.intersectPoints.Add(intersection);
                    intersection.ShowDepthLabel = this.owner.ShowInterceptDepth;
                    intersection.Visible = this.owner.ShowIntercept;
                }

                chartLines.Add(item);
                owner.OnChartControlAdded(item);
                return item;
            }
        }

        public class ChartTextCollection : IList, IEnumerable, ICollection
        {
            private IList<ChartText> chartTexts = new List<ChartText>();
            private XYChart owner;

            public ChartTextCollection(XYChart owner)
            {
                this.owner = owner;
            }

            #region public methods

            public virtual ChartText Add(PointDouble location)
            {
                return Add(location.X, location.Y);
            }

            public virtual ChartText Add(double x, double y)
            {
                ChartText ct = new ChartText(owner);
                ct.Left = x;
                ct.Top = y;

                return add(ct);
            }

            public virtual ChartLineText AddChartLineText(IHasAnnotation chartLine)
            {
                ChartLineText clt = new ChartLineText(owner, chartLine);
                clt.SetTextDefaultPosition();

                return (ChartLineText)add(clt);
            }

            public virtual void Remove(ChartText ct)
            {
                if (chartTexts.Contains(ct))
                {
                    owner.OnChartControlRemoving(ct);

                    if (owner.GetComponentSelected(ct))
                        owner.SetSelectedComponents(new object[] { ct }, System.ComponentModel.Design.SelectionTypes.Remove);

                    chartTexts.Remove(ct);
                    ct.Delete();
                }
            }

            public virtual void RemoveAt(int index)
            {
                if (chartTexts.Count <= index || index < 0)
                    throw new ArgumentOutOfRangeException("index", "the index are too big or smaller then 0");

                owner.OnChartControlRemoving(chartTexts[index]);
                chartTexts.RemoveAt(index);
            }

            public int IndexOf(ChartText item)
            {
                return chartTexts.IndexOf(item);
            }

            public bool Contains(ChartText item)
            {
                return chartTexts.Contains(item);
            }

            public void Clear()
            {
                if (chartTexts.Count > 0)
                    for (int i = chartTexts.Count - 1; i >= 0; i--)
                    {
                        this.Remove(chartTexts[i]);
                    }
            }


            #endregion

            #region public properties

            public int Count
            {
                get { return chartTexts.Count; }
            }

            public bool IsReadOnly
            {
                get { return false; }
            }

            public virtual XYChart Owner
            {
                get { return owner; }
            }

            public ChartText this[int index]
            {
                get { return chartTexts[index]; }
                //TODO: make this indexer readonly(remove set accessor)????
                set { chartTexts[index] = value; }
            }


            #endregion

            #region IList Members

            int IList.Add(object value)
            {
                checkType(value, "value");
                add((ChartText)value);
                return IndexOf((ChartText)value);
            }

            void IList.Clear()
            {
                this.Clear();
            }

            bool IList.Contains(object value)
            {
                checkType(value, "value");
                return this.Contains((ChartText)value);

            }

            int IList.IndexOf(object value)
            {
                checkType(value, "value");
                return this.IndexOf((ChartText)value);
            }

            void IList.Insert(int index, object value)
            {
                throw new NotSupportedException("the operation is not supported");
            }

            bool IList.IsFixedSize
            {
                get { return false; }
            }

            bool IList.IsReadOnly
            {
                get { return false; }
            }

            void IList.Remove(object value)
            {
                checkType(value, "value");
                Remove((ChartText)value);
            }

            void IList.RemoveAt(int index)
            {
                RemoveAt(index);
            }

            object IList.this[int index]
            {
                get
                {
                    return this[index];
                }
                set
                {
                    checkType(value, "value");
                    this[index] = (ChartText)value;
                }
            }

            #endregion

            #region ICollection Members

            void ICollection.CopyTo(Array array, int index)
            {
                new ArrayList((ICollection)chartTexts).CopyTo(array, index);
            }

            int ICollection.Count
            {
                get { return Count; }
            }

            bool ICollection.IsSynchronized
            {
                get { return false; }
            }

            object ICollection.SyncRoot
            {
                get { return null; }
            }

            #endregion

            #region IEnumerable Members

            IEnumerator IEnumerable.GetEnumerator()
            {
                return chartTexts.GetEnumerator();
            }

            #endregion

            #region private utility

            private void checkType(object valueToCheck, string parameterName)
            {
                if (!(valueToCheck is ChartText))
                {
                    throw new ArgumentException("Parameter must be of type ChartLine", parameterName);
                }
            }
            #endregion

            protected ChartText add(ChartText item)
            {
                chartTexts.Add(item);
                owner.OnChartControlAdded(item);
                return item;
            }
        }

        #endregion

    }
}
