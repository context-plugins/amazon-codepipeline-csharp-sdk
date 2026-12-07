using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of source revision, based on the source provider. For example, the revision type for the CodeCommit action provider is the commit ID.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RevisionType>))]
public sealed class RevisionType : OpenStringEnum<RevisionType>
{
    private RevisionType(string value) : base(value)
    {
    }

    public static readonly RevisionType CommitId = new("COMMIT_ID");

    public static readonly RevisionType ImageDigest = new("IMAGE_DIGEST");

    public static readonly RevisionType S3ObjectVersionId = new("S3_OBJECT_VERSION_ID");

    public static readonly RevisionType S3ObjectKey = new("S3_OBJECT_KEY");

    public TResult Match<TResult>(Func<TResult> onCommitId,
        Func<TResult> onImageDigest,
        Func<TResult> onS3ObjectVersionId,
        Func<TResult> onS3ObjectKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CommitId => onCommitId(),
            _ when this == ImageDigest => onImageDigest(),
            _ when this == S3ObjectVersionId => onS3ObjectVersionId(),
            _ when this == S3ObjectKey => onS3ObjectKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onCommitId,
        Action onImageDigest,
        Action onS3ObjectVersionId,
        Action onS3ObjectKey,
        Action<string> otherwise)
    {
        if (this == CommitId) onCommitId();
        else if (this == ImageDigest) onImageDigest();
        else if (this == S3ObjectVersionId) onS3ObjectVersionId();
        else if (this == S3ObjectKey) onS3ObjectKey();
        else otherwise(Value);
    }
}
