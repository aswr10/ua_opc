using Opc.Ua;
using Opc.Ua.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

public class MyNodeManager : CustomNodeManager2

{

    public MyNodeManager(IServerInternal server, ApplicationConfiguration configuration)

        : base(server, configuration, "http://yourcompany.com/MyOpcServer/")

    {

    }
    public override void CreateAddressSpace(IDictionary<NodeId, IList<IReference>> externalReferences)
    {

        var (val1, val2, val3) = XmlDataReader.ReadValues("DataValues.xml");

        var folder = CreateFolder(null, "MyData", "MyData");

        CreateVariable(folder, "Value1", val1);

        CreateVariable(folder, "Value2", val2);

        CreateVariable(folder, "Value3", val3);

    }

    private FolderState CreateFolder(NodeState parent, string name, string displayName)

    {

        var folder = new FolderState(parent)

        {

            SymbolicName = name,

            ReferenceTypeId = ReferenceTypeIds.Organizes,

            TypeDefinitionId = ObjectTypeIds.FolderType,

            NodeId = new NodeId(name, NamespaceIndex),

            BrowseName = new QualifiedName(name, NamespaceIndex),

            DisplayName = displayName,

            EventNotifier = EventNotifiers.None

        };

        AddPredefinedNode(SystemContext, folder);

        return folder;

    }

    private void CreateVariable(NodeState parent, string name, double value)

    {

        var variable = new BaseDataVariableState(parent)

        {

            SymbolicName = name,

            ReferenceTypeId = ReferenceTypeIds.HasComponent,

            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,

            NodeId = new NodeId(name, NamespaceIndex),

            BrowseName = new QualifiedName(name, NamespaceIndex),

            DisplayName = name,

            Value = value,

            StatusCode = StatusCodes.Good,

            Timestamp = DateTime.UtcNow,

            DataType = DataTypeIds.Double,

            ValueRank = ValueRanks.Scalar,

            AccessLevel = AccessLevels.CurrentRead,

            UserAccessLevel = AccessLevels.CurrentRead

        };

        parent?.AddChild(variable);

        AddPredefinedNode(SystemContext, variable);

    }

}