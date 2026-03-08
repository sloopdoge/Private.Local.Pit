# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS base
WORKDIR /app
EXPOSE 9010

ENV DOTNET_GC_SERVER=0 \
    DOTNET_GC_CONCURRENT=1 \
    DOTNET_GC_HEAP_HARD_LIMIT=350000000 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1 \
    ASPNETCORE_URLS=http://+:9010

# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["UI/UI.csproj", "UI/"]
COPY ["UI.Application/UI.Application.csproj", "UI.Application/"]
COPY ["UI.Domain/UI.Domain.csproj", "UI.Domain/"]
COPY ["Common/Common.csproj", "Common/"]

RUN dotnet restore "UI/UI.csproj"
COPY . .
WORKDIR "/src/UI"

RUN dotnet publish "UI.csproj" \
    -c $BUILD_CONFIGURATION \
    -o /app/publish \
    --self-contained false \
    /p:UseAppHost=false \
    /p:PublishTrimmed=false

# ---------- final ----------
FROM base AS final
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UI.dll"]
