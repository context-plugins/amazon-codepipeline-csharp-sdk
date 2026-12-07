using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPollForThirdPartyJobs>))]
public sealed class XAmzTargetPollForThirdPartyJobs : OpenStringEnum<XAmzTargetPollForThirdPartyJobs>
{
    private XAmzTargetPollForThirdPartyJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPollForThirdPartyJobs CodePipeline20150709PollForThirdPartyJobs = new(
        "CodePipeline_20150709.PollForThirdPartyJobs");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PollForThirdPartyJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PollForThirdPartyJobs => onCodePipeline20150709PollForThirdPartyJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PollForThirdPartyJobs, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PollForThirdPartyJobs) onCodePipeline20150709PollForThirdPartyJobs();
        else otherwise(Value);
    }
}
