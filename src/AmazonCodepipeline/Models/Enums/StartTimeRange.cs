using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The start time to filter on for the latest execution in the pipeline. Valid options: All Latest
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StartTimeRange>))]
public sealed class StartTimeRange : OpenStringEnum<StartTimeRange>
{
    private StartTimeRange(string value) : base(value)
    {
    }

    public static readonly StartTimeRange Latest = new("Latest");

    public static readonly StartTimeRange All = new("All");

    public TResult Match<TResult>(Func<TResult> onLatest, Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Latest => onLatest(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onLatest, Action onAll, Action<string> otherwise)
    {
        if (this == Latest) onLatest();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
