@echo off
chcp 65001 >nul
cd /d "%~dp0"

echo ==================================================
echo  YMH 219 - ML.NET Goruntu Siniflandirici Baslatiliyor
echo ==================================================

where dotnet >nul 2>&1
if %errorlevel% neq 0 (
    echo [HATA] .NET SDK bulunamadi. Lutfen .NET 8 SDK kurun.
    pause
    exit /b 1
)

dotnet run --project "YMH219.ImageClassifier\YMH219.ImageClassifier.csproj" --no-restore
if %errorlevel% neq 0 (
    echo Paketler geri yukleniyor ve yeniden baslatiliyor...
    dotnet run --project "YMH219.ImageClassifier\YMH219.ImageClassifier.csproj"
    if %errorlevel% neq 0 (
        echo [HATA] Uygulama baslatilamadi.
        pause
        exit /b 1
    )
)
