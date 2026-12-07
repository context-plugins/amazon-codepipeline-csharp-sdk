using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPipelineExecutions>))]
public sealed class XAmzTargetListPipelineExecutions : OpenStringEnum<XAmzTargetListPipelineExecutions>
{
    private XAmzTargetListPipelineExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPipelineExecutions CodePipeline20150709ListPipelineExecutions = new(
        "CodePipeline_20150709.ListPipelineExecutions");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListPipelineExecutions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListPipelineExecutions => onCodePipeline20150709ListPipelineExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListPipelineExecutions, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListPipelineExecutions) onCodePipeline20150709ListPipelineExecutions();
        else otherwise(Value);
    }
}
