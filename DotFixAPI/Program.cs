using System.Reflection;
using System.Text;
using DotFixAPI.Applications.Services;
using DotFixAPI.Contexts;
using DotFixAPI.Interfaces;
using DotFixAPI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
	options.AddDefaultPolicy(policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
	options.AddPolicy("CorsPolicy", policy =>
	{
		policy.AllowAnyOrigin()
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Insira o token JWT desta forma: Bearer {seu_token}"
	});

	c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
	{
		[new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
	});
});


builder.Services.AddDbContext<DotFixContext>(options =>
	options.UseSqlServer("Server=N03S05-1253867;Database=DotFix;Trusted_Connection=True;TrustServerCertificate=True;"));

builder.Services.AddScoped<IStatusEquipeRepository, StatusEquipeRepository>();
builder.Services.AddScoped<ISedeDaEmpresaRepository, SedeDaEmpresaRepository>();
builder.Services.AddScoped<IStatusAgendamentoRepository, StatusAgendamentoRepository>();
builder.Services.AddScoped<ITipoFuncionarioRepository, TipoFuncionarioRepository>();
builder.Services.AddScoped<IEquipeRepository, EquipeRepository>();

builder.Services.AddScoped<EquipeService>();

var app = builder.Build();

app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment())
{
	app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseAuthentication(); // Importante incluir antes do UseAuthorization
app.UseAuthorization();
app.MapControllers();

app.Run();