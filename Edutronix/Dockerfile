FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER root
WORKDIR /app
EXPOSE 5019
EXPOSE 1883

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Edutronix/Edutronix.csproj", "Edutronix/"]
COPY ["DataAccess/DataAccess.csproj", "DataAccess/"]
COPY ["DataModel/DataModel.csproj", "DataModel/"]
RUN dotnet restore "./Edutronix/Edutronix.csproj"
COPY . .
WORKDIR "/src/Edutronix"
RUN dotnet build "./Edutronix.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Edutronix.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
USER root
RUN apt-get update && apt-get install -y \
    libfontconfig1 \
    libfreetype6 \
    libpng16-16 \
    libjpeg-turbo8 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Edutronix.dll"]