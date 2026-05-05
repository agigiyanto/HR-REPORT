FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["HRReportServer/HRReportServer.WebApi/HRReportServer.WebApi.csproj", "HRReportServer/HRReportServer.WebApi/"]
RUN dotnet restore "HRReportServer/HRReportServer.WebApi/HRReportServer.WebApi.csproj"
COPY . .
WORKDIR "/src/HRReportServer/HRReportServer.WebApi"
RUN dotnet build "HRReportServer.WebApi.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "HRReportServer.WebApi.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRReportServer.WebApi.dll"]
