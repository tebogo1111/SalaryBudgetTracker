
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using SalaryBudgetTracker.Blazor.Services;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Register a single HttpClient for API calls (use ApiBaseUrl from configuration, fallback to http://localhost:5081)
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(
        !string.IsNullOrWhiteSpace(builder.Configuration["ApiBaseUrl"])
            ? builder.Configuration["ApiBaseUrl"]
            : "http://localhost:5081"
    )
});

// Register generated API services
builder.Services.AddScoped<AuthApiService>();
builder.Services.AddScoped<SalaryApiService>();
builder.Services.AddScoped<ExpenseApiService>();
builder.Services.AddScoped<DebitOrderApiService>();
builder.Services.AddScoped<SavingsGoalApiService>();
builder.Services.AddScoped<DashboardApiService>();


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();
