using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The response submitted by a reviewer assigned to an approval action request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusApprovalResult>))]
public sealed class StatusApprovalResult : OpenStringEnum<StatusApprovalResult>
{
    private StatusApprovalResult(string value) : base(value)
    {
    }

    public static readonly StatusApprovalResult Approved = new("Approved");

    public static readonly StatusApprovalResult Rejected = new("Rejected");

    public TResult Match<TResult>(Func<TResult> onApproved,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Approved => onApproved(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onApproved, Action onRejected, Action<string> otherwise)
    {
        if (this == Approved) onApproved();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
