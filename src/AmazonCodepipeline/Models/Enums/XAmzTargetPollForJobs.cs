using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPollForJobs>))]
public sealed class XAmzTargetPollForJobs : OpenStringEnum<XAmzTargetPollForJobs>
{
    private XAmzTargetPollForJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPollForJobs CodePipeline20150709PollForJobs = new(
        "CodePipeline_20150709.PollForJobs");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PollForJobs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PollForJobs => onCodePipeline20150709PollForJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PollForJobs, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PollForJobs) onCodePipeline20150709PollForJobs();
        else otherwise(Value);
    }
}
