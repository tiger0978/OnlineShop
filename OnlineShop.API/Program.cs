using FluentValidation;
using Microsoft.EntityFrameworkCore;
using OnlineShop.API.Filters;
using OnlineShop.API.Interceptors;
using OnlineShop.Application.Commons.Behaviors;
using OnlineShop.Application.Features.Authentication.Registration;
using OnlineShop.Database.Entities;
using OnlineShop.Infrastructure;

var builder = WebApplication.CreateBuilder(args);


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // 加入自動轉換 Result 文件的 Filter
    options.OperationFilter<ResultWrapperOperationFilter>();
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails(); // .NET 內建的預設支援



builder.Services.RegisterRepositories();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ResultWrapperFilter>();
});


// 1. 取得 Application 專案的 Assembly (假設你隨便拿一個 Application 裡的類別，例如某個 Command)
var applicationAssembly = typeof(RegisterUserCommand).Assembly;

// 2. 註冊 MediatR (它會自動掃描該 Assembly 內所有的 Handler)
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(applicationAssembly);
    // 如果你有寫我們上一個回覆提到的 ValidationBehavior (攔截器)，也是在這裡註冊
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>)); 
});

// 3. 註冊 FluentValidation (自動掃描該 Assembly 內所有的 Validator)
// 這裡就會用到 DependencyInjectionExtensions 套件提供的擴充方法
builder.Services.AddValidatorsFromAssembly(applicationAssembly);


builder.Services.AddDbContext<DBContext>(options =>
{
    // 從 appsettings.json 讀取連線字串
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    options.UseSqlServer(connectionString);
});


var app = builder.Build();

app.UseExceptionHandler(_ => { });

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
