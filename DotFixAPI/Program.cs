using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Applications.Configuracoes;
using DotFixAPI.Applications.Conversao;
using DotFixAPI.Applications.Services;
using DotFixAPI.Applications.Startup;
using DotFixAPI.Contexts;
using DotFixAPI.Hubs;
using DotFixAPI.Interfaces;
using DotFixAPI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;
using DotNetEnv;

Env.Load(); // Carrega o .env antes de construir o WebApplicationBuilder

var builder = WebApplication.CreateBuilder(args);

// Connection string -> Puxando do appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

// JWT Services & Autenticação
builder.Services.AddScoped<GeradorTokenJwt>();
builder.Services.AddScoped<AutenticacaoService>();
builder.Services.AddScoped<RecuperacaoSenhaService>();

// GOOGLE - Login com Google (validação do ID token)
// ↳ Usa IOptions<GoogleSettings> (ClientId do OAuth 2.0)
builder.Services.Configure<GoogleSettings>(builder.Configuration.GetSection(GoogleSettings.SectionName));

var jwtKey = builder.Configuration["Jwt:Key"] ?? "SENHA_SUPER_SECRETA_CRIACAO_DA_CHAVE_JWT_32";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "DotFixApi";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "DotFixFront";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		ValidIssuer = jwtIssuer,
		ValidAudience = jwtAudience,
		IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
	};

	// SignalR: navegadores não enviam o header Authorization no WebSocket,
	// então o token chega como query string (?access_token=...) nos hubs.
	options.Events = new JwtBearerEvents
	{
		OnMessageReceived = context =>
		{
			var accessToken = context.Request.Query["access_token"];
			var path = context.HttpContext.Request.Path;

			if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
			{
				context.Token = accessToken;
			}

			return Task.CompletedTask;
		}
	};
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSignalR();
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
    options.UseSqlServer(connectionString));

// REPOSITORY
builder.Services.AddScoped<IEquipeRepository, EquipeRepository>();
builder.Services.AddScoped<IAgendamentoRepository, AgendamentoRepository>();
builder.Services.AddScoped<IFuncionarioRepository, FuncionarioRepository>();
builder.Services.AddScoped<IStatusEquipeRepository, StatusEquipeRepository>();
builder.Services.AddHttpClient<IGeolocalizacaoService, GeolocalizacaoService>();
builder.Services.AddScoped<ISedeDaEmpresaRepository, SedeDaEmpresaRepository>();
builder.Services.AddScoped<ITipoFuncionarioRepository, TipoFuncionarioRepository>();
builder.Services.AddScoped<IStatusAgendamentoRepository, StatusAgendamentoRepository>();
builder.Services.AddScoped<ICodigoRecuperacaoRepository, CodigoRecuperacaoRepository>();


// SERVICE
builder.Services.AddScoped<EquipeService>();
builder.Services.AddScoped<AgendamentoService>();
builder.Services.AddScoped<FuncionarioService>();

// IA - Preenchimento automático de formulário (autofill)
// ↳ Usa IHttpClientFactory + IOptions<AiSettings> (Endpoint, ApiKey, Model e TimeoutSegundos)
builder.Services.Configure<AiSettings>(builder.Configuration.GetSection(AiSettings.SectionName));
builder.Services.AddHttpClient<IFormExtractionService, FormExtractionService>((serviceProvider, client) =>
{
    AiSettings aiSettings = serviceProvider.GetRequiredService<IOptions<AiSettings>>().Value;
    int timeoutSegundos = aiSettings.TimeoutSegundos > 0 ? aiSettings.TimeoutSegundos : 30;
    client.Timeout = TimeSpan.FromSeconds(timeoutSegundos);
});

// SKIASHARP - Gerador de imagem
// Inicia fazendo a validação dos funcionários e equipes
// ↳ caso não possuam imagem, gera uma imagem padrão com as iniciais do nome
builder.Services.AddScoped<IAvatarService, AvatarService>();
builder.Services.AddHostedService<InicializadorImagensService>();

// MAILJET - Envio de e-mail (código de recuperação de senha)
// ↳ Usa IHttpClientFactory + IOptions<MailjetSettings> (BaseUrl, ApiKey, ApiSecret, RemetenteEmail e TimeoutSegundos)
builder.Services.Configure<MailjetSettings>(builder.Configuration.GetSection(MailjetSettings.SectionName));
builder.Services.AddHttpClient<IEmailService, MailjetEmailService>((serviceProvider, client) =>
{
    MailjetSettings mailjetSettings = serviceProvider.GetRequiredService<IOptions<MailjetSettings>>().Value;
    int timeoutSegundos = mailjetSettings.TimeoutSegundos > 0 ? mailjetSettings.TimeoutSegundos : 30;
    client.Timeout = TimeSpan.FromSeconds(timeoutSegundos);
});

var app = builder.Build();

app.UseCors("CorsPolicy");

// Swagger liberado também no servidor (projeto acadêmico: facilita testar a API publicada)
app.UseSwagger();
app.UseSwaggerUI();

// O HTTPS fica no Caddy (proxy na frente da API), que já redireciona http para https

app.UseStaticFiles();

app.UseAuthentication(); // Importante incluir antes do UseAuthorization!
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificacaoHub>("/hubs/notificacoes");

app.Run();