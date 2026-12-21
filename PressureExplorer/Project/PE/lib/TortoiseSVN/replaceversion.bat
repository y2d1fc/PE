REM %1 is a %(SolutionDir) of VS2005

echo Set the path of the Subversion tools: SUBWCREV.EXE

PATH %ProgramFiles%\TortoiseSVN\bin

set SUBWCREV=subwcrev.exe

echo Set the path of template file

set VERTEMPLATEH=%2AssemblyVersionInfoTemplate.cs

echo Set the path of the created file

set VERSIONH=%2AssemblyVersionInfo.cs

echo Modify the created file with the new Version Number from Subversion

REM %SUBWCREV% %2 %VERTEMPLATEH% %VERSIONH%

echo Succeed change the version of assembly