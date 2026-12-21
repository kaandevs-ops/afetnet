@echo off
setlocal EnableExtensions DisableDelayedExpansion
title Magaza Kontrol - Windows
echo Magaza Kontrol Sistemi
echo.
if not exist "%~dp0MagazaKontrol.exe" goto missing
echo [1] Yapay zeka olmadan baslat - kurulum ve indirme gerekmez
echo [2] Yerel yapay zeka ile baslat - gerekirse Ollama ve modeli indir
echo [0] Cikis
echo.
choice.exe /c 120 /n /m "Seciminiz: "
if errorlevel 255 goto standard
if errorlevel 3 exit /b 0
if errorlevel 2 goto ai
if errorlevel 1 goto standard
exit /b 0

:standard
echo Magaza Kontrol Sistemi aciliyor...
goto run_app

:ai
echo Yerel yapay zeka hazirlaniyor...
echo.
set "MAGAZA_OLLAMA_CACHE=%LOCALAPPDATA%\MagazaKontrol-Ollama"
set "MAGAZA_OLLAMA_EXE="
set "OLLAMA_HOST=127.0.0.1:11434"

call :model_ready
if not errorlevel 1 goto launch

call :server_ready
if not errorlevel 1 goto model

set "MAGAZA_ARCH=%PROCESSOR_ARCHITECTURE%"
if defined PROCESSOR_ARCHITEW6432 set "MAGAZA_ARCH=%PROCESSOR_ARCHITEW6432%"
if /i "%MAGAZA_ARCH%"=="AMD64" goto amd64
if /i "%MAGAZA_ARCH%"=="ARM64" goto arm64
echo Bu islemci icin otomatik Ollama paketi bulunamadi.
goto fallback

:amd64
set "MAGAZA_ARCH=amd64"
set "MAGAZA_OLLAMA_HASH=d52aea2d323bdd324bf66a4b1226844aa5fb665cc5974fbcceceda1ce3d934eb"
goto locate

:arm64
set "MAGAZA_ARCH=arm64"
set "MAGAZA_OLLAMA_HASH=31f3d5b3ed9f291e99f3f2df2430e261da72deb522f7b14978933588936daf0f"

:locate
set "MAGAZA_OLLAMA_HOME=%MAGAZA_OLLAMA_CACHE%\v0.40.10-%MAGAZA_ARCH%"
if exist "%LOCALAPPDATA%\Programs\Ollama\ollama.exe" set "MAGAZA_OLLAMA_EXE=%LOCALAPPDATA%\Programs\Ollama\ollama.exe"
if defined MAGAZA_OLLAMA_EXE goto start_server
for /f "delims=" %%I in ('where.exe ollama.exe 2^>nul') do if not defined MAGAZA_OLLAMA_EXE set "MAGAZA_OLLAMA_EXE=%%I"
if defined MAGAZA_OLLAMA_EXE goto start_server
if exist "%MAGAZA_OLLAMA_HOME%\ollama.exe" set "MAGAZA_OLLAMA_EXE=%MAGAZA_OLLAMA_HOME%\ollama.exe"
if defined MAGAZA_OLLAMA_EXE goto start_server

echo Ollama bulunamadi. Resmi Windows paketi indiriliyor.
echo Ilk kurulumda internet ve birkac GB disk alani gerekir.
if not exist "%MAGAZA_OLLAMA_CACHE%\." mkdir "%MAGAZA_OLLAMA_CACHE%"
if not exist "%MAGAZA_OLLAMA_CACHE%\." goto fallback
set "MAGAZA_OLLAMA_STAGE=%MAGAZA_OLLAMA_CACHE%\kurulum-%RANDOM%-%RANDOM%"
mkdir "%MAGAZA_OLLAMA_STAGE%\files" 2>nul
if errorlevel 1 goto fallback
set "MAGAZA_OLLAMA_ZIP=%MAGAZA_OLLAMA_STAGE%\ollama.zip"
curl.exe --fail --location --retry 2 --retry-delay 2 --connect-timeout 20 --proto "=https" --proto-redir "=https" --output "%MAGAZA_OLLAMA_ZIP%" "https://github.com/ollama/ollama/releases/download/v0.40.10/ollama-windows-%MAGAZA_ARCH%.zip"
if errorlevel 1 goto cleanup_failure

echo Indirilen paketin SHA-256 ozeti dogrulaniyor...
powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; if ((Get-FileHash -LiteralPath $env:MAGAZA_OLLAMA_ZIP -Algorithm SHA256).Hash -ne $env:MAGAZA_OLLAMA_HASH) { exit 1 }; exit 0"
if errorlevel 1 goto cleanup_failure

echo Ollama kullanici klasorune cikartiliyor...
tar.exe -xf "%MAGAZA_OLLAMA_ZIP%" -C "%MAGAZA_OLLAMA_STAGE%\files"
if errorlevel 1 goto cleanup_failure
if not exist "%MAGAZA_OLLAMA_STAGE%\files\ollama.exe" goto cleanup_failure
if exist "%MAGAZA_OLLAMA_HOME%\ollama.exe" goto installed
if exist "%MAGAZA_OLLAMA_HOME%\." goto cleanup_failure
move "%MAGAZA_OLLAMA_STAGE%\files" "%MAGAZA_OLLAMA_HOME%" >nul
if not exist "%MAGAZA_OLLAMA_HOME%\ollama.exe" goto cleanup_failure

:installed
set "MAGAZA_OLLAMA_EXE=%MAGAZA_OLLAMA_HOME%\ollama.exe"
rmdir /s /q "%MAGAZA_OLLAMA_STAGE%" 2>nul
set "MAGAZA_OLLAMA_STAGE="

:start_server
call :server_ready
if not errorlevel 1 goto model
if not exist "%MAGAZA_OLLAMA_CACHE%\." mkdir "%MAGAZA_OLLAMA_CACHE%"
if not exist "%MAGAZA_OLLAMA_CACHE%\." goto fallback
echo Yerel Ollama hizmeti baslatiliyor...
start "" /b "%MAGAZA_OLLAMA_EXE%" serve >"%MAGAZA_OLLAMA_CACHE%\server.log" 2>&1
set /a MAGAZA_TRIES=0

:wait_server
call :server_ready
if not errorlevel 1 goto model
set /a MAGAZA_TRIES+=1 >nul
if %MAGAZA_TRIES% GEQ 30 goto fallback
timeout /t 2 /nobreak >nul
goto wait_server

:model
call :model_ready
if not errorlevel 1 goto launch
echo Yerel dil modeli indiriliyor: Qwen2.5 1.5B (yaklasik 986 MB).
if not defined MAGAZA_OLLAMA_EXE goto api_pull
"%MAGAZA_OLLAMA_EXE%" pull qwen2.5:1.5b
if errorlevel 1 goto fallback
goto verify

:api_pull
powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; $body=@{model='qwen2.5:1.5b';stream=$false} | ConvertTo-Json -Compress; $r=Invoke-RestMethod -Uri 'http://127.0.0.1:11434/api/pull' -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 0; if ($r.status -ne 'success') {exit 1}; exit 0"
if errorlevel 1 goto fallback

:verify
call :model_ready
if errorlevel 1 goto fallback

:launch
echo Yerel model hazir. Magaza Kontrol aciliyor...
goto run_app

:cleanup_failure
rmdir /s /q "%MAGAZA_OLLAMA_STAGE%" 2>nul

:fallback
echo.
echo Yerel yapay zeka bu bilgisayarda hazirlanamadi.
echo Internet baglantisini, disk alanini ve varsa Ollama hata kaydini kontrol edin.
echo Magaza Kontrol aciliyor. Kurulum tekrar bu baslaticidan denenebilir.
echo.

:run_app
pushd "%~dp0"
"%~dp0MagazaKontrol.exe"
set "APP_EXIT=%ERRORLEVEL%"
popd
if not "%APP_EXIT%"=="0" pause
exit /b %APP_EXIT%

:missing
echo MagazaKontrol.exe bulunamadi. ZIP dosyasinin tamamini cikartin.
pause
exit /b 1

:server_ready
powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; try { $r=Invoke-RestMethod -Uri 'http://127.0.0.1:11434/api/tags' -TimeoutSec 2; if ($null -ne $r.PSObject.Properties['models']) {exit 0} } catch {}; exit 1" >nul 2>&1
exit /b %ERRORLEVEL%

:model_ready
powershell.exe -NoLogo -NoProfile -NonInteractive -Command "$ErrorActionPreference='Stop'; try { $r=Invoke-RestMethod -Uri 'http://127.0.0.1:11434/api/tags' -TimeoutSec 2; foreach($m in $r.models) { if ($m.name -in @('qwen2.5:1.5b','llama3.1:8b') -and $m.size -gt 0 -and -not $m.remote_host -and -not $m.remote_model) {exit 0} } } catch {}; exit 1" >nul 2>&1
exit /b %ERRORLEVEL%
