FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ChatOpenAITest/ChatOpenAITest.csproj ChatOpenAITest/
RUN dotnet restore ChatOpenAITest/ChatOpenAITest.csproj

COPY ChatOpenAITest/ ChatOpenAITest/
RUN dotnet publish ChatOpenAITest/ChatOpenAITest.csproj \
	--configuration Release \
	--output /app/publish \
	--no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "ChatOpenAITest.dll"]
