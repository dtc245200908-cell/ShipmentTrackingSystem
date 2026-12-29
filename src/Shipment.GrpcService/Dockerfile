FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore "src/Shipment.GrpcService/Shipment.GrpcService.csproj"
RUN dotnet publish "src/Shipment.GrpcService/Shipment.GrpcService.csproj" -c Release -o /app/publish --no-restore /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

EXPOSE 5264

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Shipment.GrpcService.dll"]