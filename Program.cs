using GestorPersonal.Data;
using GestorPersonal.Documentation;
using GestorPersonal.Features.Auth;
using GestorPersonal.Features.Expenses;
using GestorPersonal.Features.PaymentMethods;
using GestorPersonal.Features.Status;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddGestorData(builder.Configuration);
builder.Services.AddGestorAuth();
builder.Services.AddGestorStatus();
builder.Services.AddGestorDocumentation();
builder.Services.AddScoped<ExpenseService>();
builder.Services.AddScoped<PaymentMethodService>();

var app = builder.Build();

app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseMiddleware<RequestGuardMiddleware>();
app.UseAuthorization();

app.MapAuth();
app.MapExpenses();
app.MapPaymentMethods();
app.MapStatus();
app.MapGestorDocumentation();
app.Run();
