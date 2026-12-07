using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of pipeline execution for the stage, such as a rollback pipeline execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeStageExecution>))]
public sealed class TypeStageExecution : OpenStringEnum<TypeStageExecution>
{
    private TypeStageExecution(string value) : base(value)
    {
    }

    public static readonly TypeStageExecution Standard = new("STANDARD");

    public static readonly TypeStageExecution Rollback = new("ROLLBACK");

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
