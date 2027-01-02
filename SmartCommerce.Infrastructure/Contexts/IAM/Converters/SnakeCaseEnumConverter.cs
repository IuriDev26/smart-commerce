using System.Text;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SmartCommerce.Infrastructure.Contexts.IAM.Converters;

public sealed class SnakeCaseEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    v => ToSnakeCase(v.ToString()),
    v => Enum.Parse<TEnum>(FromSnakeCase(v), ignoreCase: true))
    where TEnum : struct, Enum
{
    private static string ToSnakeCase(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;

        var sb = new StringBuilder(value.Length + 4);
        for (var i = 0; i < value.Length; i++)
        {
            var c = value[i];
            if (char.IsUpper(c))
            {
                if (i > 0) sb.Append('_');
                sb.Append(char.ToLowerInvariant(c));
            }
            else
            {
                sb.Append(char.ToLowerInvariant(c));
            }
        }
        return sb.ToString();
    }

    private static string FromSnakeCase(string value)
    {
        var parts = value.Split('_', StringSplitOptions.RemoveEmptyEntries);
        for (var i = 0; i < parts.Length; i++)
        {
            var p = parts[i].ToLowerInvariant();
            parts[i] = char.ToUpperInvariant(p[0]) + p[1..];
        }
        return string.Concat(parts);
    }
}