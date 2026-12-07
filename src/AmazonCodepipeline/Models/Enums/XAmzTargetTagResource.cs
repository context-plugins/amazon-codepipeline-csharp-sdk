using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource CodePipeline20150709TagResource = new(
        "CodePipeline_20150709.TagResource");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709TagResource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709TagResource => onCodePipeline20150709TagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709TagResource, Action<string> otherwise)
    {
        if (this == CodePipeline20150709TagResource) onCodePipeline20150709TagResource();
        else otherwise(Value);
    }
}
