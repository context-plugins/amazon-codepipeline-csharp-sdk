using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDisableStageTransition>))]
public sealed class XAmzTargetDisableStageTransition : OpenStringEnum<XAmzTargetDisableStageTransition>
{
    private XAmzTargetDisableStageTransition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDisableStageTransition CodePipeline20150709DisableStageTransition = new(
        "CodePipeline_20150709.DisableStageTransition");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709DisableStageTransition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709DisableStageTransition => onCodePipeline20150709DisableStageTransition(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709DisableStageTransition, Action<string> otherwise)
    {
        if (this == CodePipeline20150709DisableStageTransition) onCodePipeline20150709DisableStageTransition();
        else otherwise(Value);
    }
}
