FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["UserSubscribtions/UserSubscribtions.csproj", "UserSubscribtions/"]
COPY ["Common/Common.csproj", "Common/"]
COPY ["UserSubscribtions.Domain/UserSubscribtions.Domain.csproj", "UserSubscribtions.Domain/"]
COPY ["UserSubscriptions.Application/UserSubscriptions.Application.csproj", "UserSubscriptions.Application/"]
COPY ["UserSubscriptions.Infrastructure/UserSubscriptions.Infrastructure.csproj", "UserSubscriptions.Infrastructure/"]
RUN dotnet restore "UserSubscribtions/UserSubscribtions.csproj"

COPY . .
WORKDIR "/src/UserSubscribtions"
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80
ENTRYPOINT ["dotnet", "UserSubscribtions.dll"]