FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5001

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Assessment.DataProcessor/Assessment.DataProcessor.csproj", "Assessment.DataProcessor/"]
RUN dotnet restore "Assessment.DataProcessor/Assessment.DataProcessor.csproj"
COPY . .
WORKDIR "/src/Assessment.DataProcessor"
RUN dotnet build "Assessment.DataProcessor.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Assessment.DataProcessor.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:5001
ENTRYPOINT ["dotnet", "Assessment.DataProcessor.dll"]
