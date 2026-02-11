using System.Collections.Generic;

public class KeyboardState
{
    private List<ModifierType> _modifierTypes;

    public List<ModifierType> Modifiers => _modifierTypes;

    public KeyboardState()
    {
        _modifierTypes = new List<ModifierType>();
    }

    public bool IsActive(ModifierType modifier)
    {
        return _modifierTypes.Contains(modifier);
    }

    public void Activate(ModifierType modifier)
    {
        if (IsActive(modifier))
        {
            return;
        }
        _modifierTypes.Add(modifier);
    }

    public void Deactivate(ModifierType modifier)
    {
        _modifierTypes.Remove(modifier);
    }
}
