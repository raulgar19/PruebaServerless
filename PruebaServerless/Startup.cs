using Microsoft.EntityFrameworkCore;
using PruebaServerless.Data;
using PruebaServerless.Repositories;
using Scalar.AspNetCore;

namespace PruebaServerless;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    // This method gets called by the runtime. Use this method to add services to the container
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        string connectionString = Configuration.GetConnectionString("AzureSql");
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddTransient<HospitalRepository>();
        services.AddOpenApi();

        services.AddCors(options =>
        {
            options.AddPolicy("Allow", x => x.AllowAnyOrigin());

        });
    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseCors(x => x.AllowAnyOrigin());

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapOpenApi();
            endpoints.MapScalarApiReference();
            endpoints.MapGet("/", context =>
            {
                context.Response.Redirect("/Prod/scalar");
                return Task.CompletedTask;
            });
        });
    }
}