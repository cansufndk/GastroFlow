using GastroFlow.Application.Services;
using GastroFlow.Persistence;
using GastroFlow.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// JSON dosyalarının saklanacağı klasörü belirler.
var configuredPath = builder.Configuration["GastroFlow:DataDirectory"] ?? "../Data";

// Göreceli klasör yolunu tam dosya yoluna dönüştürür.
var dataDirectory = Path.GetFullPath(configuredPath, builder.Environment.ContentRootPath);

// Repository ve Application servislerini sisteme bağlar.
builder.Services.AddGastroFlow(dataDirectory);

var app = builder.Build();

// Uygulama başlamadan önce saklanan verileri doğrular.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var integrityService = scope.ServiceProvider.GetRequiredService<DataIntegrityService>();

        integrityService.Validate();

        app.Logger.LogInformation("Data integrity validation completed successfully.");
    }
    catch (Exception exception)
    {
        // Hatalı verilerle uygulamanın başlamasını engeller.
        // Mevcut JSON dosyaları değiştirilmez.
        app.Logger.LogCritical(
            exception,
            "Data integrity validation failed. " + "Check the JSON files and available backups."
        );

        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
