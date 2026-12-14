using GestorPersonal.Features.Search;

namespace GestorPersonal.Features.Validation;

/// <summary>Reglas que comparten gastos, ingresos, transferencias y búsquedas.</summary>
public static class CommonRules
{
    private const long MaxCents = 999_999_999;
    private const int MaxFilters = 50;

    public static void Movement(this RequestErrors errors, DateOnly date, long cents, string? description)
    {
        errors.Require(cents is > 0 and <= MaxCents, "cents", "El importe debe ser un número mayor que 0 y menor que 10.000.000 €.");
        errors.Require(date.Year is >= 1900 and <= 2100, "date", "La fecha no es válida.");
        errors.Require(description is null || (description.Length <= 300 && IsPlain(description)), "description",
            "La descripción admite hasta 300 caracteres, sin saltos de línea ni símbolos de control.");
    }

    public static void Title(this RequestErrors errors, string? title) =>
        errors.Require(title?.Trim().Length is > 0 and <= 100 && IsPlain(title), "title", "Escribe un concepto de hasta 100 caracteres.");

    /// <param name="lists">Filtros con varios valores.</param>
    public static void Search(this RequestErrors errors, string? text, SearchPeriod period, SearchOrder order, PageRequest paging, params string[]?[] lists)
    {
        errors.Require((text?.Length ?? 0) <= SearchText.MaxLength, "q", $"La búsqueda admite hasta {SearchText.MaxLength} caracteres.");
        errors.Require(period.IsValid(), "period", "Las fechas no son válidas. La primera no puede ser posterior a la última.");
        errors.Require(order.IsValid(), "sort", "No se puede ordenar por esa columna.");
        errors.Require(paging.IsValid(), "page", "La página pedida no es válida.");
        errors.Require(lists.All(l => (l?.Length ?? 0) <= MaxFilters), "filters", $"No se admiten más de {MaxFilters} filtros a la vez.");
    }

    private static bool IsPlain(string text) => !text.Any(char.IsControl);
}
