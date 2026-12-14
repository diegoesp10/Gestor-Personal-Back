using GestorPersonal.Data;
using GestorPersonal.Domain;
using GestorPersonal.Features.Auth;
using Microsoft.EntityFrameworkCore;

namespace GestorPersonal.Features.Accounts;

/// <summary>Dinero que ha entrado y salido de una cuenta, según lo apuntado.</summary>
public readonly record struct AccountFlow(long In, long Out, int Incomes, int Expenses, int TransfersIn, int TransfersOut)
{
    public long Net => In - Out;
}

public sealed class AccountFlows(GestorDbContext db, CurrentUser user)
{
    /// <summary>Entradas y salidas de cada cuenta del usuario. Las que no tienen movimientos no aparecen.</summary>
    public async Task<Dictionary<long, AccountFlow>> ReadAsync(CancellationToken token)
    {
        var userId = user.Id;
        var incomes = await db.Incomes.Where(i => i.UserId == userId)
            .GroupBy(i => i.AccountId)
            .Select(g => new { Account = g.Key, Count = g.Count(), Cents = g.Sum(i => i.Cents) })
            .ToListAsync(token);

        // Lo incluido y la gasolina pagada con tarjeta ya están dentro del total de esa tarjeta, si el mes lo tiene.
        var expenses = await db.Expenses.Where(e => e.UserId == userId)
            .GroupBy(e => new { e.AccountId, e.CardId, e.Date.Year, e.Date.Month })
            .Select(g => new
            {
                g.Key.AccountId,
                Count = g.Count(),
                All = g.Sum(e => e.Cents),
                Total = g.Sum(e => e.Category == ExpenseCategories.Card ? e.Cents : 0L),
                Detail = g.Sum(e => e.Category != ExpenseCategories.Card
                    && (e.Included || (e.CardId != null && e.Category == ExpenseCategories.Fuel)) ? e.Cents : 0L)
            })
            .ToListAsync(token);

        var flows = incomes.ToDictionary(i => i.Account, i => new AccountFlow(i.Cents, 0, i.Count, 0, 0, 0));
        foreach (var account in expenses.GroupBy(e => e.AccountId))
            flows[account.Key] = flows.GetValueOrDefault(account.Key) with
            {
                Out = account.Sum(m => m.All - Math.Min(m.Total, m.Detail)),
                Expenses = account.Sum(m => m.Count)
            };

        // Cada transferencia sale de una cuenta y entra en otra; falta una de las dos si no está en la aplicación.
        var transfers = await db.Transfers.Where(t => t.UserId == userId)
            .GroupBy(t => new { t.FromAccountId, t.ToAccountId })
            .Select(g => new { g.Key.FromAccountId, g.Key.ToAccountId, Count = g.Count(), Cents = g.Sum(t => t.Cents) })
            .ToListAsync(token);
        foreach (var transfer in transfers)
        {
            if (transfer.FromAccountId is { } from)
            {
                var flow = flows.GetValueOrDefault(from);
                flows[from] = flow with { Out = flow.Out + transfer.Cents, TransfersOut = flow.TransfersOut + transfer.Count };
            }
            if (transfer.ToAccountId is { } to)
            {
                var flow = flows.GetValueOrDefault(to);
                flows[to] = flow with { In = flow.In + transfer.Cents, TransfersIn = flow.TransfersIn + transfer.Count };
            }
        }
        return flows;
    }

    /// <summary>
    /// Reorganiza movimientos entre cuentas sin alterar sus saldos: lo que hay en cada una lo dijo el usuario y no cambia por ordenarlos.
    /// Debe ejecutarse dentro de una transacción.
    /// </summary>
    public async Task KeepBalancesAsync(Func<Task> reorganize, CancellationToken token)
    {
        var before = await ReadAsync(token);
        await reorganize();
        var after = await ReadAsync(token);
        var userId = user.Id;
        foreach (var account in await db.Accounts.Where(a => a.UserId == userId && a.OpeningCents != null).ToListAsync(token))
            account.OpeningCents += before.GetValueOrDefault(account.Id).Net - after.GetValueOrDefault(account.Id).Net;
        await db.SaveChangesAsync(token);
    }
}
