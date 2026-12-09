# Estágio de build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia o arquivo de projeto e restaura dependências (melhor cache de camadas)
COPY ["DotFixAPI/DotFixAPI.csproj", "DotFixAPI/"]
RUN dotnet restore "DotFixAPI/DotFixAPI.csproj"

# Copia o restante do código-fonte e gera a publicação Release
COPY ["DotFixAPI/", "DotFixAPI/"]
WORKDIR /src/DotFixAPI
RUN dotnet publish "DotFixAPI.csproj" -c Release -o /app/publish --no-restore

# Estágio final (runtime leve)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Render define a variável PORT (padrão 10000). Fallback para 10000 caso não esteja definida.
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 10000

COPY --from=build /app/publish .

ENTRYPOINT ["sh", "-c", "export ASPNETCORE_HTTP_PORTS=${PORT:-10000} && exec dotnet DotFixAPI.dll"]
