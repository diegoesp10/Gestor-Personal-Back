using GestorPersonal.Features.Accounts;
using GestorPersonal.Features.Cards;
using GestorPersonal.Features.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace GestorPersonal.Features.Expenses;

/// <summary>Comprueba con qué se paga un gasto: la tarjeta o la cuenta deben ser del usuario.</summary>
public sealed class PaymentSource(AccountService accounts, CardService cards)
{
    public static ValidationProblem Unknown => RequestErrors.Of("accountId", "Elige una de tus cuentas o tarjetas para pagar.");

    /// <summary>El gasto con su cuenta: con tarjeta, siempre la de la tarjeta. Null si no es del usuario.</summary>
    public async Task<ExpenseRequest?> ResolveAsync(ExpenseRequest request, CancellationToken token)
    {
        if (request.CardId is { } card)
            return await cards.AccountOfAsync(card, token) is { } owner ? request with { AccountId = owner } : null;
        return request.AccountId is { } account && await accounts.ExistsAsync(account, token) ? request : null;
    }
}
