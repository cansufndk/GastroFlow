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
