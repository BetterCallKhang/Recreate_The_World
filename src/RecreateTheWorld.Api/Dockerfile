FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["RecreateTheWorld.Api.csproj", "RecreateTheWorld.Api.csproj"]
RUN dotnet restore "RecreateTheWorld.Api.csproj"
COPY . .
WORKDIR /src
RUN dotnet publish "RecreateTheWorld.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "RecreateTheWorld.Api.dll"]
