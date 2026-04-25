using AadharDetail.DatabaseContext;
using AadharDetail.BusinessLogic;
using AadharDetail.BusinessLogic.IBusinessLogic;
using AadharDetail.BusinessRepository;
using AadharDetail.BusinessRepository;
using Microsoft.EntityFrameworkCore;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddDbContext<AadharDBContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped<IUserBl, UserBl>();
        builder.Services.AddScoped<IUserBr, UserBr>();

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();
        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}