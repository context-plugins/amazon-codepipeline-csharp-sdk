using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The name on which to filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Name>))]
public sealed class Name : OpenStringEnum<Name>
{
    private Name(string value) : base(value)
    {
    }

    public static readonly Name TargetStatus = new("TARGET_STATUS");

    public TResult Match<TResult>(Func<TResult> onTargetStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TargetStatus => onTargetStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onTargetStatus, Action<string> otherwise)
    {
        if (this == TargetStatus) onTargetStatus();
        else otherwise(Value);
    }
}
