using System.Collections.Generic;
using Opc.Ua;
using Opc.Ua.Configuration;
using Opc.Ua.Server;

public class MyOpcServer : StandardServer

{

    protected override MasterNodeManager CreateMasterNodeManager(IServerInternal server, ApplicationConfiguration configuration)

    {
        List<INodeManager> nodeManagers = new List<INodeManager>();
        // create the custom node managers.
        nodeManagers.Add(new MyNodeManager(server, configuration));
        return new MasterNodeManager(server, configuration, null, nodeManagers.ToArray());

    }

}