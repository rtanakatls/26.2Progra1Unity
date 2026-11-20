using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;

[ScriptedImporter(1, GenericGraph.AssetExtension)]
public class GraphImporter : ScriptedImporter
{
    public override void OnImportAsset(AssetImportContext ctx)
    {
        GenericGraph graph = GraphDatabase.LoadGraphForImporter<GenericGraph>(ctx.assetPath);
        StartNode startNode=graph.GetNodes().OfType<StartNode>().FirstOrDefault();
        GenericRuntimeGraph runtimeGraph = ScriptableObject.CreateInstance<GenericRuntimeGraph>();
        INode nextNode= GetNextNode(startNode);
        while(nextNode!=null)
        {
            List<GenericRuntimeNode> nodes=ConvertNodes(nextNode);
            runtimeGraph.nodes.AddRange(nodes);
            nextNode= GetNextNode(nextNode);
        }
        ctx.AddObjectToAsset("RuntimeGraph", runtimeGraph);
        ctx.SetMainObject(runtimeGraph);
    }

    static INode GetNextNode(INode node)
    {
        if (node == null)
        {
            return null;
        }

        IPort outputPort=node.GetOutputPortByName(GenericNode.OUTPUT_PORT_NAME);
        IPort nextNodePort= outputPort.firstConnectedPort;
        INode nextNode = nextNodePort.GetNode();
        return nextNode;
             
    }

    static List<GenericRuntimeNode> ConvertNodes(INode node)
    {
        List<GenericRuntimeNode> runtimeNodes = new List<GenericRuntimeNode>();
        switch(node)
        {
            case TextNode textNode:
                runtimeNodes.Add(new TextRuntimeNode
                {
                    text = GetInputPortValue<string>(textNode.GetInputPortByName(TextNode.TEXT_PORT_NAME)),
                    waitTime=GetInputPortValue<int>(textNode.GetInputPortByName(TextNode.WAIT_TIME_PORT_NAME))              


                });
                break;
        }
        return runtimeNodes;
    }

    static T GetInputPortValue<T>(IPort port)
    {
        T value = default;
        if(port.isConnected)
        {
            switch(port.firstConnectedPort.GetNode())
            {
                case IVariableNode variableNode:
                    variableNode.variable.TryGetDefaultValue<T>(out value);
                    return value;
                    break;
                case IConstantNode constantNode:
                    constantNode.TryGetValue<T>(out value);
                    return value;
                    break;
            }
        }
        else
        {
            port.TryGetValue<T>(out value);
        }
        return value;
    }
}
