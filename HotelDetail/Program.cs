using HotelDetail.BusinessLogic;
using HotelDetail.BusinessLogic.IBusinessLogic;
using HotelDetail.BusinessRepository;
using HotelDetail.BusinessRepository.IBusinessRepository;
using HotelDetail.DatabaseContext;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<FoodDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// DI
builder.Services.AddScoped<IUserBr, UserBr>();
builder.Services.AddScoped<IUserBl, UserBl>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();