using System.Collections.Generic;
using UnityEngine;

public class VirtualKeyboard : MonoBehaviour
{
    [SerializeField] private BaseInputFieldWrapper targetField;
    [SerializeField] private KeyboardLayout layout;

    [Header("View")]
    [SerializeField] private Key keyTemplate;
    [SerializeField] private GameObject rowTemplate;

    private Dictionary<Key, KeyData> _keys;

    [SerializeField] private List<KeyPair> _keyPairs;

    private KeyboardState _keyboardState;

    [System.Serializable]
    public class KeyPair
    {
        public Key Key;
        public KeyData KeyData;
    }

    private TransformerChain _transformerChain;

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 50;

        if (_keyboardState != null && _keyboardState.Modifiers.Count > 0)
        {
            foreach (var item in _keyboardState.Modifiers)
            {
                GUILayout.Label(item.ToString());
            }
        }
    }

    [ContextMenu("Create Keyboard")]
    public void CreateKeyboard()
    {
        int size = 0;
        foreach (var item in layout.Rows)
        {
            size += item.KeyData.Length;
        }

        _keyPairs = new List<KeyPair>(size);

        if (layout == null)
        {
            return;
        }

        foreach (KeyRow item in layout.Rows)
        {
            GameObject newRow = Instantiate(rowTemplate, transform);
            foreach (KeyData data in item.KeyData)
            {
                Key newKey = Instantiate(keyTemplate, newRow.transform);
                newKey.SetCharacter(data.keyValue);
                _keyPairs.Add(new KeyPair { Key = newKey, KeyData = data });
            }
        }
    }

    private void Awake()
    {
        _keyboardState = new KeyboardState();
        _transformerChain = new TransformerChain();

        _keys = new Dictionary<Key, KeyData>();

        foreach (var keyPair in _keyPairs)
        {
            _keys.Add(keyPair.Key, keyPair.KeyData);
            keyPair.Key.Clicked += Key_OnClicked;
        }
    }

    private void Key_OnClicked(Key key)
    {
        if (!_keys.TryGetValue(key, out KeyData data))
        {
            return;
        }

        if (data.type == KeyType.Character)
        {
            HandleCharacterKey(data);
        }
        else if (data.type == KeyType.Modifier)
        {
            HandleModifierKey(data);
        }
    }

    private void HandleCharacterKey(KeyData data)
    {
        string input = _transformerChain.Process(data, _keyboardState);

        targetField.Text += input;
    }

    private void HandleModifierKey(KeyData data)
    {
        if (_keyboardState.IsActive(data.ModifierType))
        {
            _keyboardState.Deactivate(data.ModifierType);
            return;
        }

        _keyboardState.Activate(data.ModifierType);
    }
}
