FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DotFixAPI.csproj ./
RUN dotnet restore DotFixAPI.csproj
COPY . .
RUN dotnet publish DotFixAPI.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
# O HTTPS fica no Caddy; a API escuta HTTP na rede interna
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
ENTRYPOINT ["dotnet", "DotFixAPI.dll"]