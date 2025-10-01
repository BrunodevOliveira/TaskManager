using Base.API.Filters;
using Base.API.Middleware;
using Base.Application;
using Base.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
// builder.Services.AddEndpointsApiExplorer(); Somente para minimalAPIs
builder.Services.AddSwaggerGen();

//informa a DI que samos controllers
builder.Services.AddControllers();

// Utilização do exception filter
builder.Services.AddMvc(options => options.Filters.Add(typeof(ExceptionFilter)));

//Injeções de dependência
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAplication();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<CultureMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
