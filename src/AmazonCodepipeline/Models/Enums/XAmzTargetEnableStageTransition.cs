using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetEnableStageTransition>))]
public sealed class XAmzTargetEnableStageTransition : OpenStringEnum<XAmzTargetEnableStageTransition>
{
    private XAmzTargetEnableStageTransition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetEnableStageTransition CodePipeline20150709EnableStageTransition = new(
        "CodePipeline_20150709.EnableStageTransition");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709EnableStageTransition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709EnableStageTransition => onCodePipeline20150709EnableStageTransition(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709EnableStageTransition, Action<string> otherwise)
    {
        if (this == CodePipeline20150709EnableStageTransition) onCodePipeline20150709EnableStageTransition();
        else otherwise(Value);
    }
}
