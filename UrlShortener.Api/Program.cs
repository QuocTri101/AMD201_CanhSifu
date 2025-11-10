using Microsoft.EntityFrameworkCore;
using UrlShortener.Api.Data;
using UrlShortener.Api.Repositories;
using UrlShortener.Api.Mapping;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<IUrlRepository, UrlRepository>();

// Register AutoMapper using the mapping profile
builder.Services.AddAutoMapper(typeof(UrlMappingProfile));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Cho phép gọi API từ web (CORS)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

var app = builder.Build();

// 🔹 Chỉ bật Swagger khi cần (môi trường Development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "UrlShortener API v1");
        c.RoutePrefix = "swagger"; // Swagger chỉ mở tại /swagger
    });
}

// 🔸 Kích hoạt CORS
app.UseCors("AllowAll");

// 🔸 Chuyển hướng HTTPS (nếu muốn test http thì có thể tạm tắt dòng này)
//app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

// ✅ Phải đặt UseStaticFiles trước MapGet để ASP.NET phục vụ file HTML/js/css
app.UseStaticFiles();

// 🔸 Khi vào root "/", sẽ trả về giao diện web (index.html)
app.MapGet("/", async context =>
{
    context.Response.ContentType = "text/html";
    await context.Response.SendFileAsync(Path.Combine("wwwroot", "index.html"));
});

// 🔸 Map Controllers (API endpoints)
app.MapControllers();

app.Run();