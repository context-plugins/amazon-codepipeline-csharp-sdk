using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRuleTypes>))]
public sealed class XAmzTargetListRuleTypes : OpenStringEnum<XAmzTargetListRuleTypes>
{
    private XAmzTargetListRuleTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRuleTypes CodePipeline20150709ListRuleTypes = new(
        "CodePipeline_20150709.ListRuleTypes");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListRuleTypes, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListRuleTypes => onCodePipeline20150709ListRuleTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListRuleTypes, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListRuleTypes) onCodePipeline20150709ListRuleTypes();
        else otherwise(Value);
    }
}
