FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY NRO_9SAO.csproj ./
RUN dotnet restore NRO_9SAO.csproj
COPY . ./
RUN dotnet publish NRO_9SAO.csproj --no-restore -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/runtime:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish ./
EXPOSE 14445
CMD ["dotnet", "NRO_9SAO.dll"]
