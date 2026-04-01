using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;
using MetacortexITAdminPanel.Domain.DataContext;
using MetacortexITAdminPanel.Service.BlogCategory;
using MetacortexITAdminPanel.Service.Collection;
using MetacortexITAdminPanel.Service.MetaSection;
using MetacortexITAdminPanel.Service.Slider;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<ICollectionRepository,CollectionRepository>();
builder.Services.AddScoped<IMetaSectionRepository, MetaSectionRepository>();
builder.Services.AddScoped<IBlogRepo, BlogRepo>();
builder.Services.AddScoped<ISliderRepository, SliderRepository>();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.Limits.MaxRequestBodySize = 209_715_200; // 200 MB
});

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 209_715_200; // 200 MB
    options.MultipartHeadersLengthLimit = int.MaxValue;
});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Dashboard}/{id?}");

app.Run();
