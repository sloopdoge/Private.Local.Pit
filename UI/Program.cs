using MudBlazor.Services;
using UI.Application.ApiClients;
using UI.Application.Extensions;
using UI.Application.Interfaces;
using UI.Application.Services;
using UI.Components;
using UI.Domain;

namespace UI;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();
        
        builder.Services.AddMudServices();
        
        builder.Services.AddHttpClient<ICredentialApiClient, CredentialApiClient>(s =>
        {
            s.BaseAddress = new Uri(builder.Configuration.GetValue<string>(ConfigurationNames.ApiUrl)!);
        });
        
        builder.Services.AddHttpClient<ICredentialGroupApiClient, CredentialGroupApiClient>(s =>
        {
            s.BaseAddress = new Uri(builder.Configuration.GetValue<string>(ConfigurationNames.ApiUrl)!);
        });

        builder.Services.AddStateServices();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}