using RandomMovieApp.Components;
using RandomMovieApp.Core;
using RandomMovieApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register HttpClient and bind the Interface to the Implementation (Dependency Inversion)
builder.Services.AddHttpClient();
builder.Services.AddScoped<IMovieService, TmdbMovieService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();