using aitalk.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Add HttpClient for RAG System API
var ragApiBaseUrl = builder.Configuration["RagSystemApi:BaseUrl"] ?? "http://localhost:5185";
builder.Services.AddHttpClient<RagSystemApiClient>(client =>
{
    client.BaseAddress = new Uri(ragApiBaseUrl);
    client.Timeout = TimeSpan.FromMinutes(2); // For long-running embedding operations
});

// Add session for storing chat session IDs
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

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
app.UseAuthorization();
app.UseSession();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
