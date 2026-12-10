using DotFixAPI.Applications.Autenticacao;
using DotFixAPI.Applications.Configuracoes;
using DotFixAPI.Applications.Services;
using DotFixAPI.Contexts;
using DotFixAPI.Hubs;
using DotFixAPI.Interfaces;
using DotFixAPI.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.Extensions.Options;
using Npgsql;
using System.Text;
using DotNetEnv;

AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

// Carrega o .env local (em produção as variáveis vêm do ambiente do Render).
var envPath = Path.Combine(Directory.GetCurrentDirectory(), ".env");
if (File.Exists(envPath))
    Env.Load(envPath);

var builder = WebApplication.CreateBuilder(args);

// Connection string -> variável de ambiente (ConnectionStrings__DefaultConnection ou DATABASE_URL)
// ou appsettings.json. Aceita tanto o formato Npgsql quanto uma URI postgres://... (padrão Supabase/Render).
var connectionString = ResolverConnectionString(builder.Configuration)
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' não configurada. " +
        "Defina a variável de ambiente ConnectionStrings__DefaultConnection (ou DATABASE_URL).");

connectionString = NormalizarConnectionString(connectionString);

if (connectionString.Contains("supabase.co", StringComparison.OrdinalIgnoreCase) &&
    !connectionString.Contains("pooler.supabase.com", StringComparison.OrdinalIgnoreCase))
{
    Console.WriteLine(
        "[AVISO] A conexão direta 'db.<projeto>.supabase.co' só funciona por IPv6. " +
        "Em Render/hospedagens sem IPv6 use o Pooler: Host=aws-0-<região>.pooler.supabase.com;Port=5432;" +
        "Username=postgres.<projeto>;Password=<senha>;Database=postgres;SSL Mode=Require;Trust Server Certificate=true");
}

// JWT Services & Autenticação
builder.Services.AddScoped<GeradorTokenJwt>();
builder.Services.AddScoped<AutenticacaoService>();
builder.Services.AddScoped<RecuperacaoSenhaService>();
builder.Services.AddHttpClient();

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
	options.UseNpgsql(connectionString, npgsql =>
		npgsql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null)));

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

// Garante a tabela de códigos de recuperação de senha (o banco Supabase é criado por script, sem migrations do EF).
using (var scope = app.Services.CreateScope())
{
	try
	{
		var db = scope.ServiceProvider.GetRequiredService<DotFixContext>();
		await db.Database.ExecuteSqlRawAsync(@"
CREATE TABLE IF NOT EXISTS public.codigo_recuperacao_senha (
	codigo_recuperacao_senha_id BIGINT GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY,
	funcionario_id INTEGER NOT NULL,
	codigo_hash CHAR(64) NOT NULL,
	expira_em TIMESTAMPTZ NOT NULL,
	usado BOOLEAN NOT NULL DEFAULT FALSE,
	criado_em TIMESTAMPTZ NOT NULL DEFAULT NOW(),
	CONSTRAINT fk_codigo_recuperacao_senha_funcionario_id
		FOREIGN KEY (funcionario_id)
		REFERENCES ""Funcionario"" (""FuncionarioID"")
		ON DELETE CASCADE
);");
	}
	catch (Exception ex)
	{
		app.Logger.LogWarning(ex, "Não foi possível garantir a tabela codigo_recuperacao_senha no banco.");
	}
}

// Loga qualquer exceção não tratada com o stack trace completo (facilita diagnosticar erros 500).
app.Use(async (context, next) =>
{
    try
    {
        await next();
    }
    catch (Exception ex)
    {
        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erro não tratado em {Metodo} {Caminho}", context.Request.Method, context.Request.Path);

        if (!context.Response.HasStarted)
        {
            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                mensagem = "Erro interno no servidor.",
                detalhe = app.Environment.IsDevelopment() ? ex.ToString() : ex.Message
            });
        }
    }
});

app.UseCors("CorsPolicy");

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication(); // Importante incluir antes do UseAuthorization!
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificacaoHub>("/hubs/notificacoes");

app.MapGet("/", () => Results.Redirect("/swagger"))
   .ExcludeFromDescription();

app.MapGet("/api/teste", () =>
{
    return Results.Ok("API funcionando!");
});

// Diagnóstico da conexão com o banco. Acesse /health no navegador para ver o erro real.
app.MapGet("/health", async (CancellationToken cancellationToken) =>
{
    try
    {
        await using var conexao = new NpgsqlConnection(connectionString);
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(10));

        await conexao.OpenAsync(timeout.Token);
        return Results.Ok(new { status = "ok", banco = "conectado" });
    }
    catch (Exception ex)
    {
        return Results.Json(
            new { status = "erro", banco = ex.GetBaseException().Message },
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
}).ExcludeFromDescription();

app.Run();

static string? ResolverConnectionString(IConfiguration configuration)
{
    var daConfiguracao = configuration.GetConnectionString("DefaultConnection");
    if (!string.IsNullOrWhiteSpace(daConfiguracao))
        return daConfiguracao;

    var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
    return string.IsNullOrWhiteSpace(databaseUrl) ? null : databaseUrl;
}

static string NormalizarConnectionString(string connectionString)
{
    connectionString = connectionString.Trim();

    // Aceita postgres://usuario:senha@host:porta/banco (formato comum no Render/Supabase)
    if (Uri.TryCreate(connectionString, UriKind.Absolute, out var uri) &&
        (uri.Scheme.Equals("postgres", StringComparison.OrdinalIgnoreCase) ||
         uri.Scheme.Equals("postgresql", StringComparison.OrdinalIgnoreCase)))
    {
        var userInfo = uri.UserInfo.Split(':', 2);
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.Trim('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty,
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }

    return connectionString;
}
