echo "Build.exe Folder"

SET ROOT="%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\"

echo "Set Solution Folder"

SET SOLUTION="."

PATH %PATH%;%SystemRoot%\Microsoft.NET\Framework\v2.0.50727\

echo PATH  

MSbuild.exe PressureExplorer.sln

REM Copy Help File

copy "doc\help\Pressure Explorer Help Projects\PressureExplorerHelp.chm" output\Infrastructure\Shell\bin\Debug\Help\
del "output\Infrastructure\Shell\bin\Debug\Help\RWeb6Help.chm"
ren "output\Infrastructure\Shell\bin\Debug\Help\PressureExplorerHelp.chm" "RWeb6Help.chm"

REM "Run The Application"

cd output\Infrastructure\Shell\bin\Debug
call Shell.exe

pause
