del ChangeDirIcon.exe

csc.exe ^
/win32manifest:app.manifest ^
/win32icon:folder-star.ico ^
/t:winexe ^
/out:ChangeDirIcon.exe ^
Main.cs ^
IconMaker.cs ^
TaskDialog.cs ^
Win32API.cs

pause

