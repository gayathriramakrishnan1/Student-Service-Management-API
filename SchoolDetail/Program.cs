using Microsoft.EntityFrameworkCore;
using SchoolDetail.BusinessLogic;
using SchoolDetail.BusinessLogic.IBusinessLogic;

using SchoolDetail.BusinessRepository.IBusinessRepository;
using SchoolDetail.DatabaseContext;
using SchoolDetail.BusinessRepository;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<SchoolDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



builder.Services.AddScoped<IUserBl, UserBl>();
builder.Services.AddScoped<IUserBr, UserBr>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();