using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The creator of the rule being called. The valid value for the Owner field in the rule category is AWS.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OwnerRuleTypeId>))]
public sealed class OwnerRuleTypeId : OpenStringEnum<OwnerRuleTypeId>
{
    private OwnerRuleTypeId(string value) : base(value)
    {
    }

    public static readonly OwnerRuleTypeId Aws = new("AWS");

    public TResult Match<TResult>(Func<TResult> onAws, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aws => onAws(),
            _ => otherwise(Value)
        };

    public void Match(Action onAws, Action<string> otherwise)
    {
        if (this == Aws) onAws();
        else otherwise(Value);
    }
}
