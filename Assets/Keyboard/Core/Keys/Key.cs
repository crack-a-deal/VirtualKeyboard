using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Key : MonoBehaviour, IPointerClickHandler
{
    public event Action<Key> Clicked;

    [SerializeField] private TMP_Text keyText;

    public void SetCharacter(string character)
    {
        if (keyText.text == character)
        {
            return;
        }

        keyText.SetText(character);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        Press();
    }

    private void Press()
    {
        Clicked?.Invoke(this);
    }
}
