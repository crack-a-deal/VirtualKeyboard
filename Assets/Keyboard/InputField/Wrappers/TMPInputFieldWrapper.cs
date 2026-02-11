using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_InputField))]
public class TMPInputFieldWrapper : BaseInputFieldWrapper
{
    [SerializeField] private TMP_InputField inputField;
    public override string Text
    {
        get => inputField.text;
        set => inputField.text = value;
    }
}
