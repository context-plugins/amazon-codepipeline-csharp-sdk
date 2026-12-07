using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetOverrideStageCondition>))]
public sealed class XAmzTargetOverrideStageCondition : OpenStringEnum<XAmzTargetOverrideStageCondition>
{
    private XAmzTargetOverrideStageCondition(string value) : base(value)
    {
    }

    public static readonly XAmzTargetOverrideStageCondition CodePipeline20150709OverrideStageCondition = new(
        "CodePipeline_20150709.OverrideStageCondition");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709OverrideStageCondition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709OverrideStageCondition => onCodePipeline20150709OverrideStageCondition(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709OverrideStageCondition, Action<string> otherwise)
    {
        if (this == CodePipeline20150709OverrideStageCondition) onCodePipeline20150709OverrideStageCondition();
        else otherwise(Value);
    }
}
