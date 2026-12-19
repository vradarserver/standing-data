@echo off

set "BATDIR=%~dp0"

set "PROG=%~1"
shift
if "%PROG%"=="" goto :BADARGS

set CONFIG=-debug
if "%~1"=="-release" (
    set CONFIG=-release
    shift
)

set RUNARGS=
:NEXTARG
    if "%~1"=="" goto :ENDARGS
    set "RUNARGS=%RUNARGS% %1"
    shift
    goto :NEXTARG
:ENDARGS

if "%PROG%"=="gitdb" goto :GITDB

:BADARGS
echo Usage: run [program] [-release] (args to program)
echo gitdb      Generate the repository's data files from the SQLite extract
echo.
echo -release   Run the Release build instead of the Debug build
exit /b 1

:GITDB
call "%BATDIR%build.bat" gitdb %CONFIG% -nobuild -run %RUNARGS%
exit /b %ERRORLEVEL%
