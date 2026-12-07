using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget CodePipeline20150709AcknowledgeJob = new("CodePipeline_20150709.AcknowledgeJob");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709AcknowledgeJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709AcknowledgeJob => onCodePipeline20150709AcknowledgeJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709AcknowledgeJob, Action<string> otherwise)
    {
        if (this == CodePipeline20150709AcknowledgeJob) onCodePipeline20150709AcknowledgeJob();
        else otherwise(Value);
    }
}
