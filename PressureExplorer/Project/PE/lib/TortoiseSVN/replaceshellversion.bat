REM Script to replace the version number of the Shell.exe

echo Set the path of the Subversion tools: SUBWCREV.EXE

PATH %ProgramFiles%\TortoiseSVN\bin

set SUBWCREV=subwcrev.exe

echo Set the path of template file

set VERTEMPLATEH=%2AssemblyVersionInfoTemplate.cs

echo Set the path of the created file

set VERSIONH=%2AssemblyVersionInfo.cs

echo Set root folder

cd %1
cd ..\..

echo %CD%

echo Modify the created file with the new Version Number from Subversion. The Version Number is last commited revision in the root folder

REM %SUBWCREV% . %VERTEMPLATEH% %VERSIONH%

echo Succeed change the version of assembly