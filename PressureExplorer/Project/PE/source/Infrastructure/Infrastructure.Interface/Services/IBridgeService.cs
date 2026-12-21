using System;
using System.Collections.Generic;
using System.Reflection;

namespace RWeb.Infrastructure.Interface.Services   
{
    public interface IBridgeService
    {
        //Registration
        void RegisterAssembly(Assembly ass);
        void AddBridge(IBridge bridge);

        //Bridge Queries
        IList<IBridge> GetBridges(Type parentType);
        bool HasBridges(Type parentType);
        IBridge GetBridge(Type parentType, string bridgeProperty);
    }
}
