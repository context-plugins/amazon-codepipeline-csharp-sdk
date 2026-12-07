using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of condition to override for the stage, such as entry conditions, failure conditions, or success conditions.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConditionType>))]
public sealed class ConditionType : OpenStringEnum<ConditionType>
{
    private ConditionType(string value) : base(value)
    {
    }

    public static readonly ConditionType BeforeEntry = new("BEFORE_ENTRY");

    public static readonly ConditionType OnSuccess = new("ON_SUCCESS");

    public TResult Match<TResult>(Func<TResult> onBeforeEntry,
        Func<TResult> onOnSuccess,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BeforeEntry => onBeforeEntry(),
            _ when this == OnSuccess => onOnSuccess(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeforeEntry, Action onOnSuccess, Action<string> otherwise)
    {
        if (this == BeforeEntry) onBeforeEntry();
        else if (this == OnSuccess) onOnSuccess();
        else otherwise(Value);
    }
}
