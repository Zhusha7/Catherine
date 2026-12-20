using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy(
        "CatherinePolicy",
        policy =>
        {
            policy
                .WithOrigins(
                    builder.Configuration.GetValue<String>("FrontendOrigin")
                        ?? throw new InvalidOperationException("FrontendOrigin is not configured.")
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    );
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseCors("CatherinePolicy");

app.UseAuthorization();

app.MapControllers();

app.Run();
