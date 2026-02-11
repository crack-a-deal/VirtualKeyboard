using UnityEngine;

[CreateAssetMenu(fileName = "KeyboardLayout", menuName = "ScriptableObjects/KeyboardLayout")]
public class KeyboardLayout : ScriptableObject
{
    [SerializeField] private KeyRow[] rowData;
    public KeyRow[] Rows=>rowData;
}
