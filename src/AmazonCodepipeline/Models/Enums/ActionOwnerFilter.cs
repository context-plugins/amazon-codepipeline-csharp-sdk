using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// Filters the list of action types to those created by a specified entity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionOwnerFilter>))]
public sealed class ActionOwnerFilter : OpenStringEnum<ActionOwnerFilter>
{
    private ActionOwnerFilter(string value) : base(value)
    {
    }

    public static readonly ActionOwnerFilter Aws = new("AWS");

    public static readonly ActionOwnerFilter ThirdParty = new("ThirdParty");

    public static readonly ActionOwnerFilter Custom = new("Custom");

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
