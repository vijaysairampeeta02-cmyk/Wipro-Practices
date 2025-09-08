var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ✅ Enables access to wwwroot static files

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages(); // ✅ Maps .cshtml Razor Pages

app.Run();
