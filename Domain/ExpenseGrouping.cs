using System.Globalization;
using System.Text.Json.Serialization;

namespace GestorPersonal.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<ExpenseGrouping>))]
public enum ExpenseGrouping { Day, Month, Year }

public static class ExpenseGroupingExtensions
{
    /// <summary>Clave del grupo de una fecha: AAAA-MM-DD, AAAA-MM o AAAA.</summary>
    public static string KeyOf(this ExpenseGrouping grouping, DateOnly date) => date.ToString(grouping switch
    {
        ExpenseGrouping.Day => "yyyy-MM-dd",
        ExpenseGrouping.Month => "yyyy-MM",
        _ => "yyyy"
    }, CultureInfo.InvariantCulture);
}
