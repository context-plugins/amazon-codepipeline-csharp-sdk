using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The rule owner to filter on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleOwnerFilter>))]
public sealed class RuleOwnerFilter : OpenStringEnum<RuleOwnerFilter>
{
    private RuleOwnerFilter(string value) : base(value)
    {
    }

    public static readonly RuleOwnerFilter Aws = new("AWS");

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
