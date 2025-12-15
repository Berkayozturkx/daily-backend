FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["NoteApp.Api/NoteApp.Api.csproj", "NoteApp.Api/"]
COPY ["NoteApp.Application/NoteApp.Application.csproj", "NoteApp.Application/"]
COPY ["NoteApp.Domain/NoteApp.Domain.csproj", "NoteApp.Domain/"]
COPY ["NoteApp.Infrastructure/NoteApp.Infrastructure.csproj", "NoteApp.Infrastructure/"]
COPY ["NoteApp.LogWorker/NoteApp.LogWorker.csproj", "NoteApp.LogWorker/"]

RUN dotnet restore "NoteApp.Api/NoteApp.Api.csproj"

COPY . .
WORKDIR "/src/NoteApp.Api"
RUN dotnet build "NoteApp.Api.csproj" -c Release -o /app/build
FROM build AS publish
RUN dotnet publish "NoteApp.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NoteApp.Api.dll"]
