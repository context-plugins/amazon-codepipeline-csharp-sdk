using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record DeployActionExecutionTarget
{
    /// <summary>
    /// The ID of the target for the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetId")]
    public string? TargetId { get; init; }

    /// <summary>
    /// The type of target for the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetType")]
    public string? TargetType { get; init; }

    /// <summary>
    /// The status of the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The start time for the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The end time for the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The lifecycle events for the deploy action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("events")]
    public IReadOnlyList<DeployTargetEvent>? Events { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeployActionExecutionTarget? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetId.ValueEquals(other.TargetId)
            && TargetType.ValueEquals(other.TargetType)
            && Status.ValueEquals(other.Status)
            && StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && Events.ValueEquals(other.Events)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetId);
        hash.AddValue(TargetType);
        hash.AddValue(Status);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(Events);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
