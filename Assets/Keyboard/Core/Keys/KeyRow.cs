using UnityEngine;

[System.Serializable]
public class KeyRow
{
    [SerializeField] private KeyData[] Row;
    public KeyData[] KeyData => Row;

}
