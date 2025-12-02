FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files (use solution-root build context)
COPY ["PTITJS.PharmacyManagement.sln", "./"]
COPY ["PTITJS.PharmacyManagement.WebAPI/PTITJS.PharmacyManagement.WebAPI.csproj", "PTITJS.PharmacyManagement.WebAPI/"]
COPY ["PTITJS.PharmacyManagement.Application/PTITJS.PharmacyManagement.Application.csproj", "PTITJS.PharmacyManagement.Application/"]
COPY ["PTITJS.PharmacyManagement.Infrastructure/PTITJS.PharmacyManagement.Infrastructure.csproj", "PTITJS.PharmacyManagement.Infrastructure/"]
COPY ["PTITJS.PharmacyManagement.Domain/PTITJS.PharmacyManagement.Domain.csproj", "PTITJS.PharmacyManagement.Domain/"]
RUN dotnet restore "PTITJS.PharmacyManagement.sln"

# Copy remaining source and publish WebAPI
COPY . .
RUN dotnet publish "PTITJS.PharmacyManagement.WebAPI/PTITJS.PharmacyManagement.WebAPI.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "PTITJS.PharmacyManagement.WebAPI.dll"]
