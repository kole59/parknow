FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish "ParkNow.WebAPI/ParkNow.WebAPI.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 5121
ENV ASPNETCORE_URLS=http://+:5121
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ParkNow.WebAPI.dll"]
