@echo off
set "BATDIR=%~dp0"
set "TFM=net48"

rem ##################################################
rem ## Parse arguments

:ARGS
set TARGET=""
set CONFIG=Debug
set BUILD=YES
set RUN=NO
set BADARG=""
set RUNARGS=
:NEXTARG
    if "%~1"=="" goto :ENDARGS
    if "%RUN%"=="YES" goto :ADDRUN

    set BADARG=BAD
    if "%~1"=="solution"  set BADARG=OK & set TARGET=SLN
    if "%~1"=="gitdb"     set BADARG=OK & set TARGET=GITDB
    if "%~1"=="restore"   set BADARG=OK & set TARGET=RESTORE

    if "%~1"=="-debug"    set BADARG=OK & set CONFIG=Debug
    if "%~1"=="-nobuild"  set BADARG=OK & set BUILD=NO
    if "%~1"=="-release"  set BADARG=OK & set CONFIG=Release
    if "%~1"=="-run"      set BADARG=OK & set RUN=YES

    if %BADARG%==BAD goto :USAGE
    shift
    goto :NEXTARG

:ADDRUN
    set "RUNARGS=%RUNARGS% %1"
    shift
    goto :NEXTARG

:ENDARGS
    if "%TARGET%"=="GITDB"    goto :GITDB
    if "%TARGET%"=="RESTORE"  goto :RESTORE
    if "%TARGET%"=="SLN"      goto :SLN

:USAGE

echo Usage: build command options
echo restore    Restore all NuGet packages
echo solution   Build the solution
echo gitdb      Build gitdb
echo.
echo -debug     Use Debug configuration (default)
echo -nobuild   Skip the build phase
echo -release   Use Release configuration
echo -run       Run the target after compilation, passing it the rest of the arguments

if not %BADARG%==BAD exit /b 1
echo.
echo Unknown parameter "%~1"
exit /b 1

rem ##################################################
rem ## Common actions

:BUILD
    if "%BUILD%"=="NO" exit /b 0
    echo.
    echo dotnet build "%PROJ%" -c %CONFIG%
         dotnet build "%PROJ%" -c %CONFIG%
    exit /b %ERRORLEVEL%

:RUN
    if not exist "%RUNEXE%" (
        echo "%RUNEXE%" does not exist, it needs to be built first
        exit /b 1
    )
    "%RUNEXE%" %RUNARGS%
    exit /b %ERRORLEVEL%

rem ##################################################
rem ## Pseudo targets

:RESTORE
    dotnet restore "%BATDIR%standing-data.sln"
    exit /b %ERRORLEVEL%

rem ##################################################
rem ## Build targets

:GITDB
    set "PROJ=%BATDIR%gitdb\gitdb.csproj"
    set "RUNEXE=%BATDIR%gitdb\bin\%CONFIG%\%TFM%\gitdb.exe"
    call :BUILD
    if ERRORLEVEL 1 exit /b %ERRORLEVEL%
    if "%RUN%"=="YES" call :RUN
    exit /b %ERRORLEVEL%

:SLN
    set "PROJ=%BATDIR%standing-data.sln"
    call :BUILD
    if ERRORLEVEL 1 exit /b %ERRORLEVEL%
    if "%RUN%"=="YES" echo The run option doesn't make sense for the solution, ignoring it
    exit /b %ERRORLEVEL%
