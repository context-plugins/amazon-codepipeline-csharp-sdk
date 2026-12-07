using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRuleExecutions>))]
public sealed class XAmzTargetListRuleExecutions : OpenStringEnum<XAmzTargetListRuleExecutions>
{
    private XAmzTargetListRuleExecutions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRuleExecutions CodePipeline20150709ListRuleExecutions = new(
        "CodePipeline_20150709.ListRuleExecutions");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListRuleExecutions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListRuleExecutions => onCodePipeline20150709ListRuleExecutions(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListRuleExecutions, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListRuleExecutions) onCodePipeline20150709ListRuleExecutions();
        else otherwise(Value);
    }
}
