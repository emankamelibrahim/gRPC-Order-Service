
using InventoryService;
using orderService.Services;
using PaymentService;

namespace orderService
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddGrpc();

            builder.Services.AddGrpcClient<OrderDeduction.OrderDeductionClient>(o =>
            {
                o.Address = new Uri("https://localhost:7020");
            });

            builder.Services.AddGrpcClient<DeductBalance.DeductBalanceClient>(o =>
            {
                o.Address = new Uri("https://localhost:7069");
            });

            builder.Services.AddScoped<OrderProcessingService>();
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("GrpcCors", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });
            var app = builder.Build();


            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.UseCors();
            app.UseGrpcWeb();
            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();
            app.MapGrpcService<OrderGrpcService>().EnableGrpcWeb().RequireCors("GrpcCors");
            app.Run();
        }
    }
}
