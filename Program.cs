using Microsoft.EntityFrameworkCore;
using PantryTracker.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/"); // locks down all pages
    options.Conventions.AllowAnonymousToPage("/Index"); // allow Index page
    options.Conventions.AllowAnonymousToPage("/Privacy"); // allow Privacy page
}); 

builder.Services.AddControllers(); // for Web API controllers
builder.Services.AddEndpointsApiExplorer(); // needed for Swagger
builder.Services.AddSwaggerGen();

// Configure EF Core with SQL Server (LocalDB or your own connection string)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<IdentityUser>(options => 
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // to redirect to Swagger
    //app.UseSwaggerUI(c =>
    //{
    //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PantryTracker API V1");
    //    c.RoutePrefix = string.Empty; // makes Swagger UI open at the root URL
    //});
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();    // for Razor Pages
app.MapControllers();   // for Web API controllers

app.Run();
