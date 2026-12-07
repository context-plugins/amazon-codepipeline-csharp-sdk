using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The method that the pipeline will use to handle multiple executions. The default mode is SUPERSEDED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionMode>))]
public sealed class ExecutionMode : OpenStringEnum<ExecutionMode>
{
    private ExecutionMode(string value) : base(value)
    {
    }

    public static readonly ExecutionMode Queued = new("QUEUED");

    public static readonly ExecutionMode Superseded = new("SUPERSEDED");

    public static readonly ExecutionMode Parallel = new("PARALLEL");

    public TResult Match<TResult>(Func<TResult> onQueued,
        Func<TResult> onSuperseded,
        Func<TResult> onParallel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Queued => onQueued(),
            _ when this == Superseded => onSuperseded(),
            _ when this == Parallel => onParallel(),
            _ => otherwise(Value)
        };

    public void Match(Action onQueued, Action onSuperseded, Action onParallel, Action<string> otherwise)
    {
        if (this == Queued) onQueued();
        else if (this == Superseded) onSuperseded();
        else if (this == Parallel) onParallel();
        else otherwise(Value);
    }
}
