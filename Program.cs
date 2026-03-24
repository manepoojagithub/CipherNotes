using CipherNotes.Data;
using CipherNotes.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// ----------------------------
// Services Registration
// ----------------------------

// Razor Pages
builder.Services.AddRazorPages();

// Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // session timeout
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Scoped Services
builder.Services.AddScoped<DbHelper>();
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AuthService>();

// ----------------------------
// Build the App
// ----------------------------
var app = builder.Build();

// ----------------------------
//  Middleware Pipeline
// ----------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Session Middleware (UseAuthorization च्या आधी)
app.UseSession();

app.UseAuthorization();

// Razor Pages mapping
app.MapRazorPages();

// ----------------------------
//  Run the App
// ----------------------------
app.Run();