# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
WORKDIR /app
EXPOSE 9000

ENV DOTNET_GC_SERVER=0 \
    DOTNET_GC_CONCURRENT=1 \
    DOTNET_GC_HEAP_HARD_LIMIT=300000000 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 \
    ASPNETCORE_URLS=http://+:9000

RUN mkdir /data
VOLUME ["/data"]

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["API/API.csproj", "API/"]
COPY ["API.Application/API.Application.csproj", "API.Application/"]
COPY ["API.Repository/API.Repository.csproj", "API.Repository/"]
COPY ["API.Domain/API.Domain.csproj", "API.Domain/"]
COPY ["Common/Common.csproj", "Common/"]

RUN dotnet restore "API/API.csproj"
COPY . .
WORKDIR "/src/API"

RUN dotnet publish "API.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --self-contained false \
    /p:UseAppHost=false \
    /p:PublishTrimmed=false

# ---------- final ----------
FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "API.dll"]
