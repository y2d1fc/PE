using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.PressureExplorer
{
    public class RecentViewInfoCollection
    {

        private List<RecentViewInfo> recentViewInfoList;


        public RecentViewInfoCollection() { recentViewInfoList = new List<RecentViewInfo>(); }

        
        public List<RecentViewInfo> RecentViewInfoList
        {
            get { return recentViewInfoList; }
            set { recentViewInfoList = value; }
        }

        public int Count
        {
            get { return recentViewInfoList.Count; }
        }

        public void Add(RecentViewInfo recentViewInfo)
        {
            recentViewInfoList.Add(recentViewInfo);
        }

        public void Remove(RecentViewInfo recentViewInfo)
        {
            foreach (RecentViewInfo info in recentViewInfoList)
            {
                if (info.ViewID == recentViewInfo.ViewID )
                {
                    recentViewInfoList.Remove(recentViewInfo);
                }
            }            
        }


        // sort by Order in RecentViewInfo
        public void Sort()
        {
            List<RecentViewInfo> tmp = new List<RecentViewInfo>();

            for (int i = 0; i < recentViewInfoList.Count ; i++) {
                tmp.Add(GetRecentViewInfoByOrder(i));
            }

            if (tmp.Count == recentViewInfoList.Count)
            {
                recentViewInfoList = tmp;
            }
        }

        public RecentViewInfo GetRecentViewInfoByOrder(int order)
        {
            foreach (RecentViewInfo info in recentViewInfoList)
            {
                if (info.Order == order)
                {
                    return info;
                }
            }
            return null;
        }


        public bool Contains(RecentViewInfo recentViewInfo)
        {
            foreach (RecentViewInfo info in recentViewInfoList)
            {
                if (info.ViewID == recentViewInfo.ViewID)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
