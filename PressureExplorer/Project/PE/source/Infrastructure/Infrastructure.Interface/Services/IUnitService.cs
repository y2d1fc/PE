using System;
using System.Collections.Generic;
using System.Text;
using RWeb6.FW.Units;

namespace RWeb.Infrastructure.Interface.Services
{
    public interface IUnitService
    {
        UnitSystem UnitSystem { get; set; }
    }
}
