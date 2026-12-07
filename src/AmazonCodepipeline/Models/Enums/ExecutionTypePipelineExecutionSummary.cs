using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Type of the pipeline execution.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionTypePipelineExecutionSummary>))]
public sealed class ExecutionTypePipelineExecutionSummary : OpenStringEnum<ExecutionTypePipelineExecutionSummary>
{
    private ExecutionTypePipelineExecutionSummary(string value) : base(value)
    {
    }

    public static readonly ExecutionTypePipelineExecutionSummary Standard = new("STANDARD");

    public static readonly ExecutionTypePipelineExecutionSummary Rollback = new("ROLLBACK");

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
