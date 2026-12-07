using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

/// <summary>
/// The type of the configuration property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRuleConfigurationProperty>))]
public sealed class TypeRuleConfigurationProperty : OpenStringEnum<TypeRuleConfigurationProperty>
{
    private TypeRuleConfigurationProperty(string value) : base(value)
    {
    }

    public static readonly TypeRuleConfigurationProperty String = new("String");

    public static readonly TypeRuleConfigurationProperty Number = new("Number");

    public static readonly TypeRuleConfigurationProperty Boolean = new("Boolean");

    public TResult Match<TResult>(Func<TResult> onString,
        Func<TResult> onNumber,
        Func<TResult> onBoolean,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == String => onString(),
            _ when this == Number => onNumber(),
            _ when this == Boolean => onBoolean(),
            _ => otherwise(Value)
        };

    public void Match(Action onString, Action onNumber, Action onBoolean, Action<string> otherwise)
    {
        if (this == String) onString();
        else if (this == Number) onNumber();
        else if (this == Boolean) onBoolean();
        else otherwise(Value);
    }
}
