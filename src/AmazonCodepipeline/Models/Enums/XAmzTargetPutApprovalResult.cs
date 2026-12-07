using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutApprovalResult>))]
public sealed class XAmzTargetPutApprovalResult : OpenStringEnum<XAmzTargetPutApprovalResult>
{
    private XAmzTargetPutApprovalResult(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutApprovalResult CodePipeline20150709PutApprovalResult = new(
        "CodePipeline_20150709.PutApprovalResult");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709PutApprovalResult,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709PutApprovalResult => onCodePipeline20150709PutApprovalResult(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709PutApprovalResult, Action<string> otherwise)
    {
        if (this == CodePipeline20150709PutApprovalResult) onCodePipeline20150709PutApprovalResult();
        else otherwise(Value);
    }
}
