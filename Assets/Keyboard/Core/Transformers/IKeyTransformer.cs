public interface IKeyTransformer
{
    bool CanTransorm(KeyboardState state);
    public string Transform(string input, KeyData data);
}
