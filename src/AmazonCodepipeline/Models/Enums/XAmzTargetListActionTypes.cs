using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListActionTypes>))]
public sealed class XAmzTargetListActionTypes : OpenStringEnum<XAmzTargetListActionTypes>
{
    private XAmzTargetListActionTypes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListActionTypes CodePipeline20150709ListActionTypes = new(
        "CodePipeline_20150709.ListActionTypes");

    public TResult Match<TResult>(Func<TResult> onCodePipeline20150709ListActionTypes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CodePipeline20150709ListActionTypes => onCodePipeline20150709ListActionTypes(),
            _ => otherwise(Value)
        };

    public void Match(Action onCodePipeline20150709ListActionTypes, Action<string> otherwise)
    {
        if (this == CodePipeline20150709ListActionTypes) onCodePipeline20150709ListActionTypes();
        else otherwise(Value);
    }
}
