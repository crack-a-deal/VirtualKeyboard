using System.Collections.Generic;

public class TransformerChain
{
    private Stack<IKeyTransformer> _transformers;

    public TransformerChain()
    {
        _transformers = new Stack<IKeyTransformer>();
        _transformers.Push(new ShiftTransformer());
        _transformers.Push(new CapsLockTransformer());
        _transformers.Push(new AltTransformer());
    }

    public string Process(KeyData data, KeyboardState state)
    {
        string input = data.keyValue;

        foreach (var transformer in _transformers)
        {
            if (transformer.CanTransorm(state))
            {
                input = transformer.Transform(input, data);
            }
        }

        return input;
    }
}