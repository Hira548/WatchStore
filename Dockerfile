# ---------- Stage 1: build ----------
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# Restore first (cached layer if the .csproj did not change)
COPY WatchStore/WatchStore.csproj WatchStore/
RUN dotnet restore WatchStore/WatchStore.csproj

# Copy the rest of the source and publish
COPY WatchStore/ WatchStore/
RUN dotnet publish WatchStore/WatchStore.csproj -c Release -o /app/publish --no-restore

# ---------- Stage 2: runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app

# Official ASP.NET images listen on 8080 (non-root user).
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
EXPOSE 8080

COPY --from=build /app/publish .

# Folder for uploaded watch pictures, writable by the non-root user
RUN mkdir -p /app/wwwroot/images/watches \
    && chown -R $APP_UID:$APP_UID /app/wwwroot/images

USER $APP_UID
ENTRYPOINT ["dotnet", "WatchStore.dll"]
