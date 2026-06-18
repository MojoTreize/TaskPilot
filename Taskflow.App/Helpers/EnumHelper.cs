using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;

namespace Taskflow.App.Helpers;

/// <summary>Helpers for reading the [Description] (German label) of enum values.</summary>
public static class EnumHelper
{
    /// <summary>Returns the [Description] of an enum value, or its name as a fallback.</summary>
    public static string GetDescription(Enum value)
    {
        var field = value.GetType().GetField(value.ToString());
        var attribute = field?.GetCustomAttribute<DescriptionAttribute>();
        return attribute?.Description ?? value.ToString();
    }

    /// <summary>Returns all values of an enum together with their German labels.</summary>
    public static IReadOnlyList<EnumOption<T>> GetOptions<T>() where T : struct, Enum
    {
        return Enum.GetValues<T>()
            .Select(v => new EnumOption<T>(v, GetDescription(v)))
            .ToList();
    }
}

/// <summary>An enum value paired with its localized display label.</summary>
public record EnumOption<T>(T Value, string Label) where T : struct, Enum
{
    public override string ToString() => Label;
}
