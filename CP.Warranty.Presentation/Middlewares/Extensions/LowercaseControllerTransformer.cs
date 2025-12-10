namespace CP.Warranty.Presentation.Middlewares.Extensions;

public class LowercaseControllerTransformer : IOutboundParameterTransformer
{
    public string? TransformOutbound(object? value)
    {
        return value?.ToString()?.ToLowerInvariant();
    }
}
