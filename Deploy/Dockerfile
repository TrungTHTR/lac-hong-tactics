FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Rooms/Rooms.csproj Rooms/packages.lock.json Rooms/
RUN dotnet restore Rooms --locked-mode
COPY Assets/Domain/ Assets/Domain/
COPY Rooms/*.cs Rooms/
RUN dotnet publish Rooms -c Release -r linux-arm64 --no-self-contained --no-restore -o /out

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
ENV LACHONG_DATA=/data DOTNET_EnableDiagnostics=0
RUN mkdir /data && chown app:app /data
COPY --from=build /out/ ./
COPY Deploy/runtime/ Build/
COPY Web/ Build/
USER app
ENTRYPOINT ["dotnet","Rooms.dll"]
