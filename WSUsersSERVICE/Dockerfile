FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["WSUsersSERVICE/WSUsersSERVICE.csproj", "WSUsersSERVICE/"]
RUN dotnet restore "WSUsersSERVICE/WSUsersSERVICE.csproj"
COPY . .
WORKDIR "/src/WSUsersSERVICE"
RUN dotnet build "WSUsersSERVICE.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "WSUsersSERVICE.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WSUsersSERVICE.dll"]