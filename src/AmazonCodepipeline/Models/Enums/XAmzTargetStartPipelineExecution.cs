using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartPipelineExecution>))]
public sealed class XAmzTargetStartPipelineExecution : OpenStringEnum<XAmzTargetStartPipelineExecution>
{
    private XAmzTargetStartPipelineExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartPipelineExecution CodePipeline20150709StartPipelineExecution = new(
        "CodePipeline_20150709.StartPipelineExecution");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709StartPipelineExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709StartPipelineExecution => onCodePipeline20150709StartPipelineExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709StartPipelineExecution, Action<string> otherwise)
    {
        if (this == CodePipeline20150709StartPipelineExecution) onCodePipeline20150709StartPipelineExecution();
        else otherwise(Value);
    }
}
