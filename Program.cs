using clubmanager.Models;
using clubmanager.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DataContext>(options => options.UseSqlServer(connection));
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromHours(4); options.Cookie.HttpOnly = true; options.Cookie.IsEssential = true; });

// ===== TH13: Chatbot =====
#pragma warning disable SKEXP0010
builder.Services.AddTransient<Kernel>(sp =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    string modelId = cfg["AI:ModelId"] ?? throw new InvalidOperationException("Thiếu AI:ModelId");
    string apiKey = cfg["AI:ApiKey"] ?? throw new InvalidOperationException("Thiếu AI:ApiKey (User Secrets)");
    string endpoint = cfg["AI:Endpoint"] ?? "";

    var kb = Kernel.CreateBuilder();
    if (string.IsNullOrWhiteSpace(endpoint))
    {
        kb.AddOpenAIChatCompletion(modelId: modelId, apiKey: apiKey);
    }
    else
    {
        kb.AddOpenAIChatCompletion(modelId: modelId, endpoint: new Uri(endpoint), apiKey: apiKey);
    }

    return kb.Build();
});
#pragma warning restore SKEXP0010

builder.Services.Configure<RagOptions>(builder.Configuration.GetSection("Rag"));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<RagOptions>>().Value);
builder.Services.AddHttpClient<EmbeddingClient>();
builder.Services.AddScoped<PostIndexer>();
builder.Services.AddScoped<PostRetriever>();
builder.Services.AddScoped<RagChatService>();

var app = builder.Build();
app.UseStaticFiles();
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();

app.UseAuthorization();
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();