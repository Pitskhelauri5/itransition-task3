FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY itransition-task3.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish itransition-task3.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "itransition-task3.dll"]