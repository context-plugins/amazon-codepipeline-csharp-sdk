using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutActionRevision>))]
public sealed class XAmzTargetPutActionRevision : OpenStringEnum<XAmzTargetPutActionRevision>
{
    private XAmzTargetPutActionRevision(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutActionRevision CodePipeline20150709PutActionRevision = new(
        "CodePipeline_20150709.PutActionRevision");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutActionRevision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PutActionRevision => onCodePipeline20150709PutActionRevision(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutActionRevision, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PutActionRevision) onCodePipeline20150709PutActionRevision();
        else otherwise(Value);
    }
}
