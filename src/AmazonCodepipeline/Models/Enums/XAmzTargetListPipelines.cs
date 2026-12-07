using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListPipelines>))]
public sealed class XAmzTargetListPipelines : OpenStringEnum<XAmzTargetListPipelines>
{
    private XAmzTargetListPipelines(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListPipelines CodePipeline20150709ListPipelines = new(
        "CodePipeline_20150709.ListPipelines");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListPipelines, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListPipelines => onCodePipeline20150709ListPipelines(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListPipelines, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListPipelines) onCodePipeline20150709ListPipelines();
        else otherwise(Value);
    }
}
