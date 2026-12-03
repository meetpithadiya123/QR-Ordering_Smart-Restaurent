# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies first for better layer caching
COPY ["Smart_restaurent/Smart_restaurent.csproj", "Smart_restaurent/"]
RUN dotnet restore "Smart_restaurent/Smart_restaurent.csproj"

# Copy the rest of the repository and publish
COPY . .
WORKDIR /src/Smart_restaurent
RUN dotnet publish "Smart_restaurent.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

# Install fontconfig, freetype, and system fonts required by QuestPDF (Skia) on Linux
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        fontconfig \
        libfontconfig1 \
        libfreetype6 \
        fonts-dejavu-core \
    && rm -rf /var/lib/apt/lists/*

# Render runs containers on port 8080 by default
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Smart_restaurent.dll"]
