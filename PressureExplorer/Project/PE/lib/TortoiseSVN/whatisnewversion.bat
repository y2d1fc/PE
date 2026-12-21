REM %1 is a %(SolutionDir) of VS2005

echo Set the path of the Subversion tools: SUBWCREV.EXE

PATH %ProgramFiles%\TortoiseSVN\bin

set SUBWCREV=subwcrev.exe

echo Set the path of template file

set VERTEMPLATEH=%2WhatIsNew\whatisnewtemplate.html

echo Set the path of the created file

set VERSIONH=%2WhatIsNew\whatisnew.html

echo Modify the created file with the new Version Number from Subversion

REM %SUBWCREV% %2 %VERTEMPLATEH% %VERSIONH%

echo Succeed change the version of assembly
