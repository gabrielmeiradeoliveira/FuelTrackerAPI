FROM mcr.microsoft.com/dotnet/sdk:10.0 AS restore
WORKDIR /src

COPY FuelTrackerAPI.slnx ./
COPY FuelTrackerAPI/FuelTrackerAPI.csproj FuelTrackerAPI/
COPY FuelTrackerAPI.Tests/FuelTrackerAPI.Tests.csproj FuelTrackerAPI.Tests/
RUN dotnet restore FuelTrackerAPI.slnx

FROM restore AS build
COPY . .
RUN dotnet publish FuelTrackerAPI/FuelTrackerAPI.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish

FROM restore AS test-runner
COPY . .
CMD ["dotnet", "test", "FuelTrackerAPI.slnx", "--no-restore"]

FROM test-runner AS test
RUN dotnet test FuelTrackerAPI.Tests/FuelTrackerAPI.Tests.csproj \
    --configuration Release \
    --no-restore \
    --logger "console;verbosity=normal"

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

USER $APP_UID

ENTRYPOINT ["dotnet", "FuelTrackerAPI.dll"]
