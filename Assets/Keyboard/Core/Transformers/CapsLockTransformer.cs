public class CapsLockTransformer : IKeyTransformer
{
    public bool CanTransorm(KeyboardState state)
    {
        return state.IsActive(ModifierType.CapsLock);
    }

    public string Transform(string input, KeyData data)
    {
        return input.ToUpper();
    }
}
