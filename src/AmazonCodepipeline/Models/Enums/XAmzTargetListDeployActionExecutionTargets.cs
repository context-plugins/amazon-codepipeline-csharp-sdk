using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDeployActionExecutionTargets>))]
public sealed class XAmzTargetListDeployActionExecutionTargets : OpenStringEnum<XAmzTargetListDeployActionExecutionTargets>
{
    private XAmzTargetListDeployActionExecutionTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDeployActionExecutionTargets CodePipeline20150709ListDeployActionExecutionTargets = new(
        "CodePipeline_20150709.ListDeployActionExecutionTargets");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListDeployActionExecutionTargets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                CodePipeline20150709ListDeployActionExecutionTargets => onCodePipeline20150709ListDeployActionExecutionTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListDeployActionExecutionTargets, Action<string> otherwise)
    {
        if (this ==
            CodePipeline20150709ListDeployActionExecutionTargets) onCodePipeline20150709ListDeployActionExecutionTargets();
        else otherwise(Value);
    }
}
