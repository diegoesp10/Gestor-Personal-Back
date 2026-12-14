using GestorPersonal.Data;
using GestorPersonal.Documentation;
using GestorPersonal.Features.Accounts;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Cards;
using GestorPersonal.Features.Expenses;
using GestorPersonal.Features.Incomes;
using GestorPersonal.Features.Menus;
using GestorPersonal.Features.Status;
using GestorPersonal.Features.Transfers;
using GestorPersonal.Features.Validation;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGestorData(builder.Configuration);
builder.Services.AddGestorAuth();
builder.Services.AddGestorStatus();
builder.Services.AddGestorValidation();
builder.Services.AddGestorDocumentation();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<ExpenseSearchService>();
builder.Services.AddScoped<PaymentSource>();
builder.Services.AddScoped<AccountService>();
builder.Services.AddScoped<AccountFlows>();
builder.Services.AddScoped<AccountMovements>();
builder.Services.AddScoped<CardService>();
builder.Services.AddScoped<IncomeService>();
builder.Services.AddScoped<TransferService>();
builder.Services.AddScoped<MenuService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<RequestGuardMiddleware>();
app.UseAuthorization();

app.MapAuth();
app.MapExpenses();
app.MapAccounts();
app.MapCards();
app.MapIncomes();
app.MapTransfers();
app.MapMenus();
app.MapStatus();
app.MapGestorDocumentation();
app.Run();
