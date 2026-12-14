using System.Text.Json.Serialization;

namespace GestorPersonal.Domain;

[JsonConverter(typeof(JsonStringEnumConverter<MenuArea>))]
public enum MenuArea { Expense, Income }

/// <summary>Sección creada por el usuario en el menú de gastos o de ingresos. Muestra los movimientos de su categoría.</summary>
public sealed class Menu
{
    public long Id { get; init; }
    public required Guid UserId { get; init; }
    public required MenuArea Area { get; init; }
    public required string Name { get; set; }

    /// <summary>Clave del icono. La web decide cómo se dibuja.</summary>
    public required string Icon { get; set; }

    /// <summary>Categoría de los gastos, o tipo de los ingresos, que muestra.</summary>
    public string Category => CustomCategory.For(Name);
}
