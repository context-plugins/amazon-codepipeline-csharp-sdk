using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource CodePipeline20150709ListTagsForResource = new(
        "CodePipeline_20150709.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListTagsForResource => onCodePipeline20150709ListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListTagsForResource, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListTagsForResource) onCodePipeline20150709ListTagsForResource();
        else otherwise(Value);
    }
}
