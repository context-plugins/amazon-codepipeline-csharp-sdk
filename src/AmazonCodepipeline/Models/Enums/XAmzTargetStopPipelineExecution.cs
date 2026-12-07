using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopPipelineExecution>))]
public sealed class XAmzTargetStopPipelineExecution : OpenStringEnum<XAmzTargetStopPipelineExecution>
{
    private XAmzTargetStopPipelineExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopPipelineExecution CodePipeline20150709StopPipelineExecution = new(
        "CodePipeline_20150709.StopPipelineExecution");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709StopPipelineExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709StopPipelineExecution => onCodePipeline20150709StopPipelineExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709StopPipelineExecution, Action<string> otherwise)
    {
        if (this == CodePipeline20150709StopPipelineExecution) onCodePipeline20150709StopPipelineExecution();
        else otherwise(Value);
    }
}
