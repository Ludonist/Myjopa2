@echo off
REM =====================================================================
REM  CS2 smart map compile - CPU stages locally + GPU bake if possible
REM  Fill in the 4 paths below, save, then double-click.
REM  Works without any extra tools: needs only CS2 + Workshop Tools.
REM =====================================================================

REM 1) resourcecompiler.exe (comes with Workshop Tools):
set "RC=C:\Program Files (x86)\Steam\steamapps\common\Counter-Strike Global Offensive\game\bin\win64\resourcecompiler.exe"

REM 2) your .vmap (inside content\csgo_addons\<addon>\maps\):
set "MAP=C:\Program Files (x86)\Steam\steamapps\common\Counter-Strike Global Offensive\content\csgo_addons\my_addon\maps\hns_miami_port.vmap"

REM 3) output root (the game\ folder of your CS2 install):
set "OUT=C:\Program Files (x86)\Steam\steamapps\common\Counter-Strike Global Offensive\game\csgo_addons\my_addon"

REM 4) threads = number of CPU cores (i5-3570 - 4):
set "THREADS=4"

set "NAME="
for %%F in ("%MAP%") do set "NAME=%%~nF"

if not exist "%RC%" (echo [!] resourcecompiler.exe not found - fix the RC path & goto :end)
if not exist "%MAP%" (echo [!] .vmap not found - fix the MAP path & goto :end)

echo ============ Stage 1/2: world / physics / vis / nav (CPU) ============
"%RC%" -threads %THREADS% -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i "%MAP%" -noassert -world -phys -vis -nav -retail -breakpad -nop4 -outroot "%OUT%"
if errorlevel 1 goto :err

echo.
echo ============ Stage 2/2: lighting bake (GPU; needs RTX 20xx+ / RX 6xxx+) ============
"%RC%" -threads %THREADS% -fshallow -maxtextureres 256 -dxlevel 110 -quiet -unbufferedio -i "%MAP%" -noassert -bakelighting -lightmapMaxResolution 2048 -lightmapDoWeld -lightmapVRadQuality 1 -lightmapLocalCompile -retail -breakpad -nop4 -outroot "%OUT%"
if errorlevel 1 goto :err

echo.
echo ============ DONE ============
echo Map package: %OUT%\%NAME%.vpk
goto :end

:err
echo.
echo [X] Compile FAILED - read the messages above.
echo     If stage 2 failed with a ray-tracing / DXR error, your GPU cannot bake lightmaps.
echo     GTX 10xx and older have no RT cores. Bake stage 2 on any RTX machine instead:
echo     rent ~0.1-0.3 USD/hour on vast.ai, install CS2+Workshop Tools there, copy the
echo     addon folder and run this same .bat. Or compile with -nolightmaps for playtests.

:end
echo.
pause
