# Étape 1 : Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build-env
WORKDIR /app

# Copier les fichiers .csproj et restaurer les dépendances
COPY *.csproj ./
RUN dotnet restore

# Copier le reste du code
COPY . ./
RUN dotnet publish -c Release -o out

# Étape 2 : Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build-env /app/out .

# Numero de port ou l'app va ecouter dans le container
ENV ASPNETCORE_URLS=http://+:81
EXPOSE 81

ENTRYPOINT ["dotnet", "CommandsService.dll"]
