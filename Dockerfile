FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DogTrainer.csproj ./
RUN dotnet restore DogTrainer.csproj

COPY . .
RUN dotnet publish DogTrainer.csproj -c Release --no-restore -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

ENV ASPNETCORE_HTTP_PORTS=10000
EXPOSE 10000

COPY --from=build /app/publish/ ./
USER $APP_UID
ENTRYPOINT ["dotnet", "DogTrainer.dll"]
