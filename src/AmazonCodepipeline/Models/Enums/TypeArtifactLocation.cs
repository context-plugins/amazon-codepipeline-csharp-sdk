using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of artifact in the location.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeArtifactLocation>))]
public sealed class TypeArtifactLocation : OpenStringEnum<TypeArtifactLocation>
{
    private TypeArtifactLocation(string value) : base(value)
    {
    }

    public static readonly TypeArtifactLocation S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onS3, Action<string> otherwise)
    {
        if (this == S3) onS3();
        else otherwise(Value);
    }
}
