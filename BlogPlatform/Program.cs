using BlogPlatform.Data;
using BlogPlatform.Business.Interfaces;
using BlogPlatform.Business.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure SQLite Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key_1234567890!@#$%^&*()";
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "BlogPlatform",
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "BlogPlatformUsers",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Register Business Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IArticleService, ArticleService>();
builder.Services.AddScoped<ITagService, TagService>();
builder.Services.AddScoped<ICommentService, CommentService>();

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

app.UseAuthentication(); // Добавляем middleware аутентификации
app.UseAuthorization();  // Добавляем middleware авторизации

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Инициализируем БД с ролями
try
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    Console.WriteLine("Проверка базы данных...");

    // Создаем базу, если ее нет
    var created = await context.Database.EnsureCreatedAsync();
    Console.WriteLine(created ? "База создана" : "База уже существует");

    // Проверяем, есть ли роли
    if (!await context.Roles.AnyAsync())
    {
        Console.WriteLine("Добавляем роли...");

        // Создаем роли
        var roles = new[]
        {
            new BlogPlatform.Core.Models.Role
            {
                Name = "Admin",
                Description = "Администратор системы",
                CreatedAt = DateTime.UtcNow
            },
            new BlogPlatform.Core.Models.Role
            {
                Name = "Moderator",
                Description = "Модератор контента",
                CreatedAt = DateTime.UtcNow
            },
            new BlogPlatform.Core.Models.Role
            {
                Name = "User",
                Description = "Обычный пользователь",
                CreatedAt = DateTime.UtcNow
            }
        };

        context.Roles.AddRange(roles);
        await context.SaveChangesAsync();
        Console.WriteLine($"Добавлено {roles.Length} ролей");
    }

    // Проверяем, есть ли пользователи
    if (!await context.Users.AnyAsync())
    {
        Console.WriteLine("Добавляем тестовых пользователей...");

        // Создаем пользователей
        var adminUser = new BlogPlatform.Core.Models.User
        {
            Username = "admin",
            Email = "admin@blog.com",
            PasswordHash = "admin123",
            FullName = "Администратор Системы",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var moderatorUser = new BlogPlatform.Core.Models.User
        {
            Username = "moderator",
            Email = "moderator@blog.com",
            PasswordHash = "moderator123",
            FullName = "Модератор Контента",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var regularUser = new BlogPlatform.Core.Models.User
        {
            Username = "user",
            Email = "user@blog.com",
            PasswordHash = "user123",
            FullName = "Обычный Пользователь",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(adminUser, moderatorUser, regularUser);
        await context.SaveChangesAsync();
        Console.WriteLine($"Добавлено {3} пользователя");

        // Назначаем роли
        var adminRole = await context.Roles.FirstAsync(r => r.Name == "Admin");
        var moderatorRole = await context.Roles.FirstAsync(r => r.Name == "Moderator");
        var userRole = await context.Roles.FirstAsync(r => r.Name == "User");

        var userRoles = new[]
        {
            new BlogPlatform.Core.Models.UserRole
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id,
                AssignedAt = DateTime.UtcNow
            },
            new BlogPlatform.Core.Models.UserRole
            {
                UserId = moderatorUser.Id,
                RoleId = moderatorRole.Id,
                AssignedAt = DateTime.UtcNow
            },
            new BlogPlatform.Core.Models.UserRole
            {
                UserId = regularUser.Id,
                RoleId = userRole.Id,
                AssignedAt = DateTime.UtcNow
            },
            new BlogPlatform.Core.Models.UserRole
            {
                UserId = moderatorUser.Id,
                RoleId = userRole.Id, // Модератор тоже имеет роль User
                AssignedAt = DateTime.UtcNow
            }
        };

        context.UserRoles.AddRange(userRoles);
        await context.SaveChangesAsync();
        Console.WriteLine("Роли назначены пользователям");

        // Добавляем тестовую статью
        var article = new BlogPlatform.Core.Models.Article
        {
            Title = "Добро пожаловать в блог с системой ролей!",
            Slug = "welcome-to-blog-with-roles",
            Content = "Эта платформа теперь имеет систему ролей и аутентификации через JWT токены.",
            Excerpt = "Введение в новую систему безопасности",
            AuthorId = adminUser.Id,
            IsPublished = true,
            PublishedAt = DateTime.UtcNow,
            ViewCount = 0,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Articles.Add(article);
        await context.SaveChangesAsync();
        Console.WriteLine($"Добавлена тестовая статья");
    }
    else
    {
        var userCount = await context.Users.CountAsync();
        var roleCount = await context.Roles.CountAsync();
        Console.WriteLine($"В базе уже есть {userCount} пользователей и {roleCount} ролей");
    }

    Console.WriteLine("База данных готова к работе!");
}
catch (Exception ex)
{
    Console.WriteLine($"Ошибка при инициализации базы: {ex.Message}");
    if (ex.InnerException != null)
    {
        Console.WriteLine($"Внутренняя ошибка: {ex.InnerException.Message}");
    }
}

app.Run();