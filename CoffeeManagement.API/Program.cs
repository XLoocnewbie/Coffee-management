using CoffeeManagement.Core.Data;
using CoffeeManagement.Core.Models;
using CoffeeManagement.Core.Repositories.Implementations;
using CoffeeManagement.Core.Repositories.Interfaces;
using CoffeeManagement.Core.Services.Implementations;
using CoffeeManagement.Core.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// === 1️⃣ KHAI BÁO DATABASE CONTEXT
// ==========================================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sqlOptions => sqlOptions
            .MigrationsAssembly("CoffeeManagement.API")
            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
    );
});

// ==========================================
// === 2️⃣ CẤU HÌNH IDENTITY
// ==========================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // 👇 Cấu hình Identity để giảm yêu cầu mạnh (cho testing)
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 3;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// ==========================================
// === 3️⃣ CORS CONFIG - PHẢI ĐẶT TRƯỚC AUTHENTICATION
// ==========================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "https://localhost:5233",  // Frontend URL
                "http://localhost:5233",   // HTTP fallback
                "https://localhost:7074",  // API self
                "http://localhost:7074"    // HTTP API
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()  // 👈 QUAN TRỌNG: Cho phép gửi credentials
            .WithExposedHeaders("WWW-Authenticate"); // 👈 Cho phép expose auth headers
    });
});

// ==========================================
// === 4️⃣ JWT AUTHENTICATION FIX (chống 401)
// ==========================================
var jwtSection = builder.Configuration.GetSection("JWT");
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // 👈 Cho phép HTTP trong development
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSection["ValidIssuer"],
        ValidAudience = jwtSection["ValidAudience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSection["Secret"])),
        NameClaimType = ClaimTypes.Email, // 👈 Cực quan trọng: để GetUserAsync(User) nhận đúng user
        RoleClaimType = ClaimTypes.Role,

        // 👇 Thêm các cấu hình quan trọng để tránh lỗi thời gian
        ClockSkew = TimeSpan.FromMinutes(5), // Cho phép chênh lệch 5 phút
    };

    // 👇 Thêm sự kiện để debug authentication
    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine($"🔐 JWT Authentication Failed: {context.Exception.Message}");
            Console.WriteLine($"🔐 Exception Type: {context.Exception.GetType().Name}");
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("✅ JWT Token Validated Successfully");
            var email = context.Principal.FindFirstValue(ClaimTypes.Email);
            Console.WriteLine($"✅ Authenticated User: {email}");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine($"🚨 JWT Challenge: {context.Error}, {context.ErrorDescription}");
            return Task.CompletedTask;
        },
        OnForbidden = context =>
        {
            Console.WriteLine("🚫 JWT Forbidden: Access denied");
            return Task.CompletedTask;
        }
    };
});

// ==========================================
// === 5️⃣ AUTHORIZATION
// ==========================================
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAuthenticatedUser", policy =>
    {
        policy.RequireAuthenticatedUser();
    });
});

// ==========================================
// === 6️⃣ EMAIL SERVICE + DEPENDENCIES
// ==========================================
builder.Services.AddTransient<IEmailSender, EmailService>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IChiTietHoaDonRepository, ChiTietHoaDonRepository>();
builder.Services.AddScoped<ISanPhamRepository, SanPhamRepository>();
builder.Services.AddScoped<ISanPhamService, SanPhamService>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IBanRepository, BanRepository>();
builder.Services.AddScoped<IBanService, BanService>();
builder.Services.AddScoped<IDatBanRepository, DatBanRepository>();
builder.Services.AddScoped<IDatBanService, DatBanService>();
builder.Services.AddScoped<IRevenueRepository, RevenueRepository>();
builder.Services.AddScoped<IRevenueService, RevenueService>();

// ==========================================
// === 7️⃣ CONTROLLERS + JSON OPTIONS
// ==========================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = null; // Giữ nguyên case
        options.JsonSerializerOptions.DictionaryKeyPolicy = null;
    });

builder.Services.AddEndpointsApiExplorer();

// ==========================================
// === 8️⃣ SWAGGER + JWT UI SUPPORT
// ==========================================
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Coffee Management API",
        Version = "v1",
        Description = "API for Coffee Management system (with JWT Authentication)"
    });

    // 🔒 Cấu hình xác thực bằng JWT trong Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token dạng: **Bearer {token}** (ví dụ: Bearer eyJhbGciOi...)"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ==========================================
// === 9️⃣ MIDDLEWARE PIPELINE - THỨ TỰ RẤT QUAN TRỌNG
// ==========================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Coffee Management API v1");
        c.OAuthClientId("swagger-ui");
        c.OAuthAppName("Swagger UI");
        c.OAuthUsePkce();
    });
}

app.UseHttpsRedirection();


// 👇 THỨ TỰ MIDDLEWARE QUAN TRỌNG:
app.UseRouting();

// 👇 CORS phải đứng trước Authentication
app.UseCors("AllowFrontend");

// 👇 CẤU HÌNH STATIC FILES TRIỆT ĐỂ
app.UseStaticFiles(); // Cho wwwroot

// Hoặc nếu muốn cấu hình chi tiết hơn:
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
    RequestPath = ""
});

// 👇 Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 👇 ENDPOINT KIỂM TRA STATIC FILES
app.MapGet("/debug-static-files", async (IWebHostEnvironment env) =>
{
    var results = new List<object>();

    var testFiles = new[]
    {
        "/test.txt",
        "/img/default-avatar.png",
        "/img/avatars/"
    };

    foreach (var file in testFiles)
    {
        var physicalPath = Path.Combine(env.WebRootPath, file.TrimStart('/'));
        var exists = System.IO.File.Exists(physicalPath) || Directory.Exists(physicalPath);

        results.Add(new
        {
            file = file,
            physicalPath = physicalPath,
            exists = exists,
            type = exists ? (System.IO.File.Exists(physicalPath) ? "file" : "directory") : "not found",
            url = $"https://localhost:7074{file}"
        });
    }

    // Kiểm tra một số file avatar thực tế
    var avatarsDir = Path.Combine(env.WebRootPath, "img", "avatars");
    if (Directory.Exists(avatarsDir))
    {
        var avatarFiles = Directory.GetFiles(avatarsDir)
            .Take(5) // Lấy 5 file đầu tiên
            .Select(f => new
            {
                fileName = Path.GetFileName(f),
                fileSize = new FileInfo(f).Length,
                url = $"https://localhost:7074/img/avatars/{Path.GetFileName(f)}"
            });

        results.Add(new { avatarFiles = avatarFiles });
    }

    return Results.Json(results);
});

// 👇 ENDPOINT TEST TRUY CẬP FILE CỤ THỂ
app.MapGet("/test-file/{*filePath}", async (IWebHostEnvironment env, string filePath) =>
{
    var physicalPath = Path.Combine(env.WebRootPath, filePath);

    if (!System.IO.File.Exists(physicalPath))
    {
        return Results.NotFound(new
        {
            message = "File not found",
            physicalPath = physicalPath,
            webRoot = env.WebRootPath
        });
    }

    var fileInfo = new FileInfo(physicalPath);
    return Results.Ok(new
    {
        fileName = Path.GetFileName(physicalPath),
        fileSize = fileInfo.Length,
        exists = true,
        physicalPath = physicalPath,
        url = $"https://localhost:7074/{filePath}",
        accessible = true
    });
});

// 👇 Thêm endpoint mặc định để test
app.MapGet("/", () => "Coffee Management API is running! 🚀");
app.MapGet("/api/test", () => new { message = "API is working!", timestamp = DateTime.UtcNow });

// ==========================================
// === 🔟 KHỞI TẠO ROLE + USER MẶC ĐỊNH
// ==========================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    try
    {
        Console.WriteLine("🔄 Đang khởi tạo database và seed data...");

        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 👇 Đảm bảo database được tạo
        await context.Database.EnsureCreatedAsync();
        Console.WriteLine("✅ Database đã sẵn sàng");

        // Tạo roles
        string[] roleNames = { "QuanLy", "NhanVienBanHang", "KhachHang" };

        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
                Console.WriteLine($"✅ Đã tạo role: {roleName}");
            }
        }

        // Tạo admin user
        var adminEmail = "admin@coffee.com";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "Quản Lý Hệ Thống",
                PhoneNumber = "0123456789"
            };

            var result = await userManager.CreateAsync(admin, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "QuanLy");
                Console.WriteLine($"✅ Đã tạo admin user: {adminEmail}");
            }
            else
            {
                Console.WriteLine($"❌ Lỗi tạo admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Tạo staff user
        var staffEmail = "staff@coffee.com";
        if (await userManager.FindByEmailAsync(staffEmail) == null)
        {
            var staff = new ApplicationUser
            {
                UserName = staffEmail,
                Email = staffEmail,
                EmailConfirmed = true,
                FullName = "Nhân Viên Bán Hàng",
                PhoneNumber = "0987654321"
            };

            var result = await userManager.CreateAsync(staff, "Staff@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(staff, "NhanVienBanHang");
                Console.WriteLine($"✅ Đã tạo staff user: {staffEmail}");
            }
            else
            {
                Console.WriteLine($"❌ Lỗi tạo staff: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Tạo test customer
        var customerEmail = "customer@coffee.com";
        if (await userManager.FindByEmailAsync(customerEmail) == null)
        {
            var customer = new ApplicationUser
            {
                UserName = customerEmail,
                Email = customerEmail,
                EmailConfirmed = true,
                FullName = "Khách Hàng Test",
                PhoneNumber = "0912345678",
                NgaySinh = new DateTime(1990, 1, 1),
                GioiTinh = "Nam",
                DiaChi = "123 Test Street",
                DiemTichLuy = 100
            };

            var result = await userManager.CreateAsync(customer, "Customer@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(customer, "KhachHang");
                Console.WriteLine($"✅ Đã tạo customer user: {customerEmail}");
            }
            else
            {
                Console.WriteLine($"❌ Lỗi tạo customer: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        Console.WriteLine("🎉 Khởi tạo database hoàn tất!");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Lỗi khi khởi tạo database: {ex.Message}");
        Console.WriteLine($"❌ StackTrace: {ex.StackTrace}");
    }
}

Console.WriteLine("🚀 Coffee Management API đang chạy...");
Console.WriteLine($"📚 Swagger UI: https://localhost:7074/swagger");
Console.WriteLine($"🌐 API Base: https://localhost:7074/api");
Console.WriteLine($"📁 Static Files Test: https://localhost:7074/debug-static-files");

app.Run();