using GestorPersonal.Domain;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Menus;

/// <param name="Area">Solo cuenta al crear: un menú no cambia de área.</param>
/// <param name="Icon">Clave del icono, en minúsculas.</param>
public sealed record MenuRequest(MenuArea Area, string? Name, string? Icon) : IValidated
{
    public string CleanName => Name?.Trim() ?? "";

    public void Validate(RequestErrors errors)
    {
        errors.Require(Enum.IsDefined(Area), "area", "El área no es válida.");
        errors.Require(CustomCategory.IsValidName(CleanName), "name", $"Escribe un nombre de hasta {CustomCategory.MaxNameLength} caracteres.");
        errors.Require(!(Area == MenuArea.Expense ? ExpenseCategories.IsReserved(CleanName) : IncomeKinds.IsReserved(CleanName)),
            "name", "Ese nombre ya lo usa una sección de la aplicación.");
        errors.Require(Icon?.Length is > 0 and <= 20 && Icon.All(char.IsAsciiLetterLower), "icon", "El icono no es válido.");
    }
}

public sealed record MenuResponse(long Id, MenuArea Area, string Name, string Icon);
