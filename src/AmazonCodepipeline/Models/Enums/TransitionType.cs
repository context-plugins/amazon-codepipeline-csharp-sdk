using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Specifies whether artifacts are prevented from transitioning into the stage and being processed by the actions in that stage (inbound), or prevented from transitioning from the stage after they have been processed by the actions in that stage (outbound).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitionType>))]
public sealed class TransitionType : OpenStringEnum<TransitionType>
{
    private TransitionType(string value) : base(value)
    {
    }

    public static readonly TransitionType Inbound = new("Inbound");

    public static readonly TransitionType Outbound = new("Outbound");

    public TResult Match<TResult>(Func<TResult> onInbound, Func<TResult> onOutbound, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Inbound => onInbound(),
            _ when this == Outbound => onOutbound(),
            _ => otherwise(Value)
        };

    public void Match(Action onInbound, Action onOutbound, Action<string> otherwise)
    {
        if (this == Inbound) onInbound();
        else if (this == Outbound) onOutbound();
        else otherwise(Value);
    }
}
