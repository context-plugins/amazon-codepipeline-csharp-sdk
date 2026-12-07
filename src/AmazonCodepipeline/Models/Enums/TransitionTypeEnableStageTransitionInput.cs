using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Specifies whether artifacts are allowed to enter the stage and be processed by the actions in that stage (inbound) or whether already processed artifacts are allowed to transition to the next stage (outbound).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitionTypeEnableStageTransitionInput>))]
public sealed class TransitionTypeEnableStageTransitionInput : OpenStringEnum<TransitionTypeEnableStageTransitionInput>
{
    private TransitionTypeEnableStageTransitionInput(string value) : base(value)
    {
    }

    public static readonly TransitionTypeEnableStageTransitionInput Inbound = new("Inbound");

    public static readonly TransitionTypeEnableStageTransitionInput Outbound = new("Outbound");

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
