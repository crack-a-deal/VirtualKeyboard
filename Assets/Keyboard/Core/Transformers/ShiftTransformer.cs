public class ShiftTransformer : IKeyTransformer
{
    public bool CanTransorm(KeyboardState state)
    {
        return state.IsActive(ModifierType.Shift);
    }

    public string Transform(string input, KeyData data)
    {
        if (string.IsNullOrEmpty(data.shiftValue))
        {
            return ToggleCase(input);
        }
        else
        {
            return data.shiftValue;
        }
    }

    private string ToggleCase(string input)
    {
        char c = input[0];
        if (char.IsLower(c)) return char.ToUpper(c).ToString();
        else if (char.IsUpper(c)) return char.ToLower(c).ToString();
        return input;
    }
}
