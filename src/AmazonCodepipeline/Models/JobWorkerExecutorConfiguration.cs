using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record JobWorkerExecutorConfiguration
{
    /// <summary>
    /// The accounts in which the job worker is configured and might poll for jobs as part of the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pollingAccounts")]
    public IReadOnlyList<string>? PollingAccounts { get; init; }

    /// <summary>
    /// The service Principals in which the job worker is configured and might poll for jobs as part of the action execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pollingServicePrincipals")]
    public IReadOnlyList<string>? PollingServicePrincipals { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(JobWorkerExecutorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PollingAccounts.ValueEquals(other.PollingAccounts)
            && PollingServicePrincipals.ValueEquals(other.PollingServicePrincipals)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PollingAccounts);
        hash.AddValue(PollingServicePrincipals);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
