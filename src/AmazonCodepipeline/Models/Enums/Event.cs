using System;
using System.Text.Json.Serialization;
using AmazonCodepipeline.Core.Enum;

namespace AmazonCodepipeline.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Event>))]
public sealed class Event : OpenStringEnum<Event>
{
    private Event(string value) : base(value)
    {
    }

    public static readonly Event Open = new("OPEN");

    public static readonly Event Updated = new("UPDATED");

    public static readonly Event Closed = new("CLOSED");

    public TResult Match<TResult>(Func<TResult> onOpen,
        Func<TResult> onUpdated,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Open => onOpen(),
            _ when this == Updated => onUpdated(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onOpen, Action onUpdated, Action onClosed, Action<string> otherwise)
    {
        if (this == Open) onOpen();
        else if (this == Updated) onUpdated();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
