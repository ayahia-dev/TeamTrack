using System;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TeamTrack.Application.Identity;
using TeamTrack.Application.Projects;
using TeamTrack.Application.Tasks;
using TeamTrack.Application.Users;
using TeamTrack.Domain.Identity;
using TeamTrack.Domain.Projects;
using TeamTrack.Domain.Tasks;
using TeamTrack.Domain.Users;
using TeamTrack.Infrastructure.Database;
using TeamTrack.Infrastructure.Identity;
using TeamTrack.Infrastructure.Projects;
using TeamTrack.Infrastructure.Repository;
using TeamTrack.Infrastructure.Tasks;
using TeamTrack.Infrastructure.Users;

namespace TeamTrack.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddScoped<RegisterUserCommandHandler>();
            builder.Services.AddScoped<IUserRepository, EFUserRepository>();
            builder.Services.AddScoped<LoginUserCommandHandler>();
            builder.Services.AddScoped<GetUsersQueryHandler>();
            builder.Services.AddScoped<IRevokedTokenRepository, RevokedTokenRepository>();
            builder.Services.AddScoped<LogoutCommandHandler>();
            builder.Services.AddScoped<IProjectRepository, EFProjectRepository>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(AddProjectCommandHandler).Assembly));
            var jwtKey = "ThisIsASecretKeyForJwtTokenDontShare";

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("ThisIsASecretKeyForJwtTokenDontShare")) // ? ???? ???? ??? ??????? ???? ??? Login handler
                };
            });


            builder.Services.AddControllers();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<ITaskRepository, EFTaskRepository>();
            builder.Services.AddScoped<IEmailService, ConsoleEmailService>();
            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthentication();    
            app.UseAuthorization();

            app.UseMiddleware<TokenRevocationMiddleware>(); 

            app.MapControllers();

            app.Run();
        }
    }
}
