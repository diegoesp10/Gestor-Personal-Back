using System.Linq.Expressions;
using GestorPersonal.Domain;
using GestorPersonal.Features.Validation;

namespace GestorPersonal.Features.Incomes;

public sealed record IncomeRequest(DateOnly Date, string? Kind, string? Title, long Cents, long AccountId, string? Description = null) : IValidated
{
    public string? CleanDescription => string.IsNullOrWhiteSpace(Description) ? null : Description.Trim();

    public void Validate(RequestErrors errors)
    {
        errors.Title(Title);
        errors.Movement(Date, Cents, CleanDescription);
        errors.Require(IncomeKinds.IsValid(Kind), "kind", "El tipo de ingreso no es válido.");
    }
}

public sealed record IncomeResponse(long Id, DateOnly Date, string Kind, string Title, string? Description, long Cents, long AccountId)
{
    public static readonly Expression<Func<Income, IncomeResponse>> FromIncome = i =>
        new IncomeResponse(i.Id, i.Date, i.Kind, i.Title, i.Description, i.Cents, i.AccountId);
}

public sealed record IncomeCreated(long Id);
