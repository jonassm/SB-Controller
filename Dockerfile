# syntax=docker/dockerfile:1
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS publish
WORKDIR /src

COPY Core/Core.csproj Core/
COPY Backend/Backend.csproj Backend/
COPY SB-Controller/SB-Controller.csproj SB-Controller/
RUN dotnet restore Backend/Backend.csproj \
    && dotnet restore SB-Controller/SB-Controller.csproj

COPY Core/ Core/
COPY Backend/ Backend/
COPY SB-Controller/ SB-Controller/
RUN dotnet publish Backend/Backend.csproj -c Release --no-restore -p:UseAppHost=false -o /publish/backend \
    && dotnet publish SB-Controller/SB-Controller.csproj -c Release --no-restore -p:UseAppHost=false -o /publish/frontend

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ENV TZ=Europe/Copenhagen
WORKDIR /app/frontend
COPY --from=publish /publish/backend/ /app/backend/
COPY --from=publish /publish/frontend/ ./

COPY --chmod=755 <<'START' /usr/local/bin/start-sb-controller
#!/bin/bash
set -e

: "${DB_CONNECTION:?Set DB_CONNECTION to the MongoDB connection string}"

processes=()
stop_apps() {
    kill "${processes[@]}" 2>/dev/null || true
    wait "${processes[@]}" || true
}
trap stop_apps EXIT
trap 'exit 143' TERM
trap 'exit 130' INT

(
    cd /app/backend
    exec dotnet Backend.dll --urls http://127.0.0.1:5062
) &
processes+=("$!")

# The frontend loads inventory from the API on its first request.
until ( : > /dev/tcp/127.0.0.1/5062 ) 2>/dev/null; do
    kill -0 "${processes[0]}" 2>/dev/null || exit 1
    sleep 0.2
done

dotnet SB-Controller.dll --urls "http://0.0.0.0:${PORT:-10000}" &
processes+=("$!")
wait -n "${processes[@]}"
START

USER app
EXPOSE 10000
CMD ["/usr/local/bin/start-sb-controller"]
