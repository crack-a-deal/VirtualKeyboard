[System.Serializable]
public class KeyData :BaseKeyData
{
    public string keyValue => Value;
    public string shiftValue;
    public string altValue;
    public KeyType type => Type;

    public ModifierType ModifierType;
}
