FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

COPY Csv-Metric-Processor.slnx .
COPY Directory.Build.props .
COPY Directory.Packages.props .


COPY src/ src/
COPY tests/ tests/


RUN dotnet restore Csv-Metric-Processor.slnx

COPY . .

WORKDIR /app/src/Csv-Metric-Processor
RUN dotnet publish Csv-Metric-Processor.csproj -c Release -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Csv-Metric-Processor.dll"]
