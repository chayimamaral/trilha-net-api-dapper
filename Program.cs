using System.Text.Json.Serialization;
using Npgsql;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<Func<NpgsqlConnection>>(sp =>
    () => new NpgsqlConnection(sp.GetRequiredService<IConfiguration>()
                                   .GetConnectionString("PostgreSqlConnection"))
);


builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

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
