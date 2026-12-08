FROM mcr.microsoft.com/dotnet/sdk:6.0
WORKDIR /app
COPY NRO_9SAO.csproj ./
RUN dotnet restore NRO_9SAO.csproj
COPY . ./
RUN dotnet build NRO_9SAO.csproj --no-restore -c Release
EXPOSE 14445
CMD ["dotnet", "run", "--project", "NRO_9SAO.csproj", "--no-build", "-c", "Release"]
