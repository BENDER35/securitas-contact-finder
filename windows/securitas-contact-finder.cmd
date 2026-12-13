@echo off
rem Lanzador Windows para Securitas Contact Finder (delega en el .ps1 de esta carpeta)
setlocal
powershell -ExecutionPolicy Bypass -File "%~dp0securitas-contact-finder.ps1" %*
exit /b %ERRORLEVEL%
