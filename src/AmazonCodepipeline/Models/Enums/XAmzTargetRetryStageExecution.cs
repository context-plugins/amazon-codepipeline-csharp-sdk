using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRetryStageExecution>))]
public sealed class XAmzTargetRetryStageExecution : OpenStringEnum<XAmzTargetRetryStageExecution>
{
    private XAmzTargetRetryStageExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRetryStageExecution CodePipeline20150709RetryStageExecution = new(
        "CodePipeline_20150709.RetryStageExecution");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709RetryStageExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709RetryStageExecution => onCodePipeline20150709RetryStageExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709RetryStageExecution, Action<string> otherwise)
    {
        if (this == CodePipeline20150709RetryStageExecution) onCodePipeline20150709RetryStageExecution();
        else otherwise(Value);
    }
}
