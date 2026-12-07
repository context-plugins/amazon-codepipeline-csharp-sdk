using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of the pipeline execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionType>))]
public sealed class ExecutionType : OpenStringEnum<ExecutionType>
{
    private ExecutionType(string value) : base(value)
    {
    }

    public static readonly ExecutionType Standard = new("STANDARD");

    public static readonly ExecutionType Rollback = new("ROLLBACK");

    public TResult Match<TResult>(Func<TResult> onStandard,
        Func<TResult> onRollback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Standard => onStandard(),
            _ when this == Rollback => onRollback(),
            _ => otherwise(Value)
        };

    public void Match(Action onStandard, Action onRollback, Action<string> otherwise)
    {
        if (this == Standard) onStandard();
        else if (this == Rollback) onRollback();
        else otherwise(Value);
    }
}
