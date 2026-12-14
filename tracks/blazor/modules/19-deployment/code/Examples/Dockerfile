# Example: multi-stage image of the application. Build from the code/ folder:
#   docker build -f Examples/Dockerfile -t learn/blazor-19 .
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
# Restore is a separate layer: it is rebuilt only when project files change.
COPY Examples/Examples.csproj Examples/
COPY Solutions/Solutions.csproj Solutions/
RUN dotnet restore Examples/Examples.csproj
COPY Examples/ Examples/
COPY Solutions/ Solutions/
RUN dotnet publish Examples/Examples.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
# A new named volume takes the owner of this folder, so the non-root user can write keys.
RUN mkdir /keys && chown $APP_UID /keys
# The base image already listens on port 8080 and has a non-root user.
USER $APP_UID
ENTRYPOINT ["dotnet", "Examples.dll"]
