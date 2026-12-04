FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY DotFixAPI/DotFixAPI.csproj DotFixAPI/
RUN dotnet restore DotFixAPI/DotFixAPI.csproj
COPY DotFixAPI/ DotFixAPI/
RUN dotnet publish DotFixAPI/DotFixAPI.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080
ENTRYPOINT ["dotnet", "DotFixAPI.dll"]
