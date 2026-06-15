using Microsoft.EntityFrameworkCore;
using UserRegForm.Data;

{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowReactApp",
           policy =>
           {
               policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
           });
    });
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        var app = builder.Build();
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        //app.UseCors("AllowAll");
        app.UseCors("AllowReactApp");
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
    

