using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Diary.Interface
{
    public class DiaryEventArgs : EventArgs
    {
        private IWellDiary diary;

        public IWellDiary Diary
        {
            get { return diary; }
            set { diary = value; }
        }

    }
}
