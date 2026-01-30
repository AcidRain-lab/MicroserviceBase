# 1. Базовый образ для запуска приложения
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080

# 2. Образ со всеми инструментами для сборки (SDK)
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Копируем файл проекта из папки src/Main.Web
COPY ["src/Main.Web/Main.Web.csproj", "src/Main.Web/"]

# Восстанавливаем зависимости
RUN dotnet restore "src/Main.Web/Main.Web.csproj"

# Копируем абсолютно все файлы решения в контейнер
COPY . .

# Переходим в папку проекта для сборки
WORKDIR "/src/src/Main.Web"
RUN dotnet build "Main.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 3. Публикация (создание готовых файлов для запуска)
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Main.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 4. Финальный этап: копируем файлы и запускаем
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Main.Web.dll"]