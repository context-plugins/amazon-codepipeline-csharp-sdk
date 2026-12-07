using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetPipelineExecution>))]
public sealed class XAmzTargetGetPipelineExecution : OpenStringEnum<XAmzTargetGetPipelineExecution>
{
    private XAmzTargetGetPipelineExecution(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetPipelineExecution CodePipeline20150709GetPipelineExecution = new(
        "CodePipeline_20150709.GetPipelineExecution");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetPipelineExecution,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709GetPipelineExecution => onCodePipeline20150709GetPipelineExecution(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetPipelineExecution, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetPipelineExecution) onCodePipeline20150709GetPipelineExecution();
        else otherwise(Value);
    }
}
