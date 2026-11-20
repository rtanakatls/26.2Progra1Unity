using UnityEngine;
using System.Collections.Generic;
public class GenericRuntimeGraph : ScriptableObject
{
    [SerializeReference] public List<GenericRuntimeNode> nodes = new List<GenericRuntimeNode>();
}
