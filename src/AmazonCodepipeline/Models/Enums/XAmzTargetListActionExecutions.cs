using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListActionExecutions>))]
public sealed class XAmzTargetListActionExecutions : OpenStringEnum<XAmzTargetListActionExecutions>
{
    private XAmzTargetListActionExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListActionExecutions CodePipeline20150709ListActionExecutions = new(
        "CodePipeline_20150709.ListActionExecutions");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListActionExecutions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListActionExecutions => onCodePipeline20150709ListActionExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListActionExecutions, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListActionExecutions) onCodePipeline20150709ListActionExecutions();
        else otherwise(Value);
    }
}
