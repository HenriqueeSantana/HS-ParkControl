@echo off
chcp 65001 > nul
echo ============================================
echo   Gerando executavel do HS ParkControl...
echo ============================================
echo.

dotnet publish "HS ParkControl.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o "publish"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo [ERRO] Nao foi possivel gerar o executavel.
    echo Verifique se o .NET 11 SDK esta instalado ou publique pelo Visual Studio.
    pause
    exit /b 1
)

echo.
echo [OK] Executavel gerado com sucesso na pasta "publish"!
echo.
start "" "publish"
pause
