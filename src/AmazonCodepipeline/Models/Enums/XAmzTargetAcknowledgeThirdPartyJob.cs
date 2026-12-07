using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAcknowledgeThirdPartyJob>))]
public sealed class XAmzTargetAcknowledgeThirdPartyJob : OpenStringEnum<XAmzTargetAcknowledgeThirdPartyJob>
{
    private XAmzTargetAcknowledgeThirdPartyJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAcknowledgeThirdPartyJob CodePipeline20150709AcknowledgeThirdPartyJob = new(
        "CodePipeline_20150709.AcknowledgeThirdPartyJob");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709AcknowledgeThirdPartyJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709AcknowledgeThirdPartyJob => onCodePipeline20150709AcknowledgeThirdPartyJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709AcknowledgeThirdPartyJob, Action<string> otherwise)
    {
        if (this == CodePipeline20150709AcknowledgeThirdPartyJob) onCodePipeline20150709AcknowledgeThirdPartyJob();
        else otherwise(Value);
    }
}
