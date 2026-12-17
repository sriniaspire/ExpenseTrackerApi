FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ExpenseTracker/ExpenseTracker.csproj ExpenseTracker/
RUN dotnet restore ExpenseTracker/ExpenseTracker.csproj

COPY ExpenseTracker/ ExpenseTracker/
RUN dotnet publish ExpenseTracker/ExpenseTracker.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=5000
EXPOSE 5000

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ExpenseTracker.dll"]
