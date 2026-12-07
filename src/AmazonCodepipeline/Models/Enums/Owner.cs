using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The creator of the action being called. There are three valid values for the Owner field in the action category section within your pipeline structure: AWS, ThirdParty, and Custom. For more information, see Valid Action Types and Providers in CodePipeline .
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Owner>))]
public sealed class Owner : OpenStringEnum<Owner>
{
    private Owner(string value) : base(value)
    {
    }

    public static readonly Owner Aws = new("AWS");

    public static readonly Owner ThirdParty = new("ThirdParty");

    public static readonly Owner Custom = new("Custom");

    public TResult Match<TResult>(Func<TResult> onAws,
        Func<TResult> onThirdParty,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aws => onAws(),
            _ when this == ThirdParty => onThirdParty(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onAws, Action onThirdParty, Action onCustom, Action<string> otherwise)
    {
        if (this == Aws) onAws();
        else if (this == ThirdParty) onThirdParty();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
