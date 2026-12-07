using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource CodePipeline20150709UntagResource = new(
        "CodePipeline_20150709.UntagResource");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709UntagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709UntagResource => onCodePipeline20150709UntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709UntagResource, Action<string> otherwise)
    {
        if (this == CodePipeline20150709UntagResource) onCodePipeline20150709UntagResource();
        else otherwise(Value);
    }
}
