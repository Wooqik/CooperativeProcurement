FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CooperativeProcurement.WebAPI/CooperativeProcurement.WebAPI.csproj", "CooperativeProcurement.WebAPI/"]
COPY ["CooperativeProcurement.Core/CooperativeProcurement.Core.csproj", "CooperativeProcurement.Core/"]
COPY ["CooperativeProcurement.Infrastructure/CooperativeProcurement.Infrastructure.csproj", "CooperativeProcurement.Infrastructure/"]

RUN dotnet restore "CooperativeProcurement.WebAPI/CooperativeProcurement.WebAPI.csproj"

COPY . .

WORKDIR "/src/CooperativeProcurement.WebAPI"
RUN dotnet build "CooperativeProcurement.WebAPI.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "CooperativeProcurement.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "CooperativeProcurement.WebAPI.dll"]