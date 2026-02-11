using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(InputField))]
public class LegacyInputFieldWrapper : BaseInputFieldWrapper
{
    [SerializeField] private InputField inputField;
    public override string Text
    {
        get => inputField.text;
        set => inputField.text = value;
    }
}

public abstract class BaseInputFieldWrapper : MonoBehaviour, IInputField
{
    public abstract string Text { get; set; }
}