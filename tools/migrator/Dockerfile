FROM mcr.microsoft.com/dotnet/sdk:8.0

WORKDIR /src

# Install dotnet-ef into /dotnet/tools so it's available in the final image
RUN dotnet tool install --tool-path /dotnet/tools dotnet-ef --version 8.* || true
ENV PATH="/dotnet/tools:${PATH}"

# Keep entrypoint open so compose run can pass commands
ENTRYPOINT ["pwsh", "-Command"]
