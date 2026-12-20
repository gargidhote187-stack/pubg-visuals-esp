param([string]$Configuration = "Release")

dotnet clean pubg-visuals-esp.sln -c $Configuration
dotnet restore pubg-visuals-esp.sln
dotnet build pubg-visuals-esp.sln -c $Configuration --no-restore
dotnet publish src\App\PubgVisuals.App.csproj -c $Configuration -r win-x64 --self-contained false -o publish

Write-Host "Publish written to .\publish" -ForegroundColor Green