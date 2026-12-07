using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetJobDetails>))]
public sealed class XAmzTargetGetJobDetails : OpenStringEnum<XAmzTargetGetJobDetails>
{
    private XAmzTargetGetJobDetails(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetJobDetails CodePipeline20150709GetJobDetails = new(
        "CodePipeline_20150709.GetJobDetails");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709GetJobDetails, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709GetJobDetails => onCodePipeline20150709GetJobDetails(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709GetJobDetails, Action<string> otherwise)
    {
        if (this == CodePipeline20150709GetJobDetails) onCodePipeline20150709GetJobDetails();
        else otherwise(Value);
    }
}
