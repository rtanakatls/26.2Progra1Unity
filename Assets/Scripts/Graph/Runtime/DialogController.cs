using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class DialogController : MonoBehaviour
{

    [SerializeField] private TextMeshProUGUI dialogText;
    [SerializeField] private GenericRuntimeGraph graph;

    private void Start()
    {
        Resolve();
    }


    private async void Resolve()
    {
        await Task.Yield();
        INodeResolver<TextRuntimeNode> resolver = new TextNodeResolver();

        foreach (GenericRuntimeNode node in graph.nodes)
        {
            switch(node)
            {
                case TextRuntimeNode textNode:
                    await resolver.Resolve(this, textNode);
                    break;
            }
        }
    }


    public void DisplayText(string text)
    {
        dialogText.text = text;
    }
}
