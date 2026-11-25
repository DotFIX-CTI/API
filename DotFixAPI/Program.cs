using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Applications.Services;
using DotFixAPI.Contexts;
using DotFixAPI.Interfaces;
using DotFixAPI.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

//JWT
builder.Services.AddScoped<GeradorTokenJwt>();
builder.Services.AddScoped<AutenticacaoService>();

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
	options.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=DotFix;Trusted_Connection=True;TrustServerCertificate=True;"));

// REPOSITORY
builder.Services.AddScoped<IEquipeRepository, EquipeRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<IStatusEquipeRepository, StatusEquipeRepository>();
builder.Services.AddHttpClient<IGeolocalizacaoService, GeolocalizacaoService>();
builder.Services.AddScoped<ISedeDaEmpresaRepository, SedeDaEmpresaRepository>();
builder.Services.AddScoped<ITipoFuncionarioRepository, TipoFuncionarioRepository>();
builder.Services.AddScoped<IStatusAgendamentoRepository, StatusAgendamentoRepository>();


// SERVICE
builder.Services.AddScoped<EquipeService>();
builder.Services.AddScoped<AgendamentoService>();
builder.Services.AddScoped<FuncionarioService>();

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