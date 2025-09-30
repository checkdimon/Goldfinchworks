
using UnityEngine;

public class HintProvider : MonoBehaviour
{
    [TextArea]
    [SerializeField] private string hintText;

    public string HintText => hintText;
}