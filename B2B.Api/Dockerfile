FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["Directory.Packages.props", "./"]

COPY ["B2B.Api/B2B.Api.csproj", "B2B.Api/"]
COPY ["B2B.Application/B2B.Application.csproj", "B2B.Application/"]
COPY ["B2B.Infrastructure/B2B.Infrastructure.csproj", "B2B.Infrastructure/"]
COPY ["B2B.Domain/B2B.Domain.csproj", "B2B.Domain/"]

RUN dotnet restore "B2B.Api/B2B.Api.csproj"

COPY . .

WORKDIR "/src/B2B.Api"
RUN dotnet publish "B2B.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "B2B.Api.dll"]