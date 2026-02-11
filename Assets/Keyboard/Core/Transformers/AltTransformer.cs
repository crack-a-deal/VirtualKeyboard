public class AltTransformer : IKeyTransformer
{
    public bool CanTransorm(KeyboardState state)
    {
        return state.IsActive(ModifierType.Alt);
    }

    public string Transform(string input, KeyData data)
    {
        return string.IsNullOrEmpty(data.altValue) ? input : data.altValue;
    }
}