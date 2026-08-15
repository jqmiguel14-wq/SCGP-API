FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

EXPOSE 10000


FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


COPY ["SCGP.Api/SCGP.Api.csproj", "SCGP.Api/"]
COPY ["SCGP.Application/SCGP.Application.csproj", "SCGP.Application/"]
COPY ["SCGP.Domain/SCGP.Domain.csproj", "SCGP.Domain/"]
COPY ["SCGP.Infrastructure/SCGP.Infrastructure.csproj", "SCGP.Infrastructure/"]


RUN dotnet restore "SCGP.Api/SCGP.Api.csproj"


COPY . .


WORKDIR "/src/SCGP.Api"


RUN dotnet publish "SCGP.Api.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false


FROM base AS final

WORKDIR /app


COPY --from=build /app/publish .


ENTRYPOINT ["dotnet", "SCGP.Api.dll"]