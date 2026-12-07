FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions/AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions.csproj", "AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions/"]
RUN dotnet restore "AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions/AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions.csproj"
COPY . .
WORKDIR "/src/AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions"
RUN dotnet build "./AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AbortRebortThe2nd-MinimalAPIsThroughAppClassExtensions.dll"]
