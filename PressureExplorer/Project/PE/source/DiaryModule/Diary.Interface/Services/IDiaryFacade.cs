using System;
using System.Collections.Generic;
using System.Text;

namespace RWeb.Diary.Interface
{
    public interface IDiaryFacade
    {
        IWellDiary GetDiaryByID(Guid id);
    }
}
