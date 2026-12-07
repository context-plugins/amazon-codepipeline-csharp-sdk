using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Extensions;
using AmazonCodepipeline.Core.Models;

namespace AmazonCodepipeline.Models;

public record ActionTypePermissions
{
    /// <summary>
    /// A list of Amazon Web Services account IDs with access to use the action type in their pipelines.
    /// </summary>
    [JsonPropertyName("allowedAccounts")]
    public required IReadOnlyList<string> AllowedAccounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionTypePermissions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedAccounts.ValueEquals(other.AllowedAccounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedAccounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
