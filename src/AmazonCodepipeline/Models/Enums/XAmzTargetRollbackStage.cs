using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRollbackStage>))]
public sealed class XAmzTargetRollbackStage : OpenStringEnum<XAmzTargetRollbackStage>
{
    private XAmzTargetRollbackStage(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRollbackStage CodePipeline20150709RollbackStage = new(
        "CodePipeline_20150709.RollbackStage");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709RollbackStage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709RollbackStage => onCodePipeline20150709RollbackStage(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709RollbackStage, Action<string> otherwise)
    {
        if (this == CodePipeline20150709RollbackStage) onCodePipeline20150709RollbackStage();
        else otherwise(Value);
    }
}
