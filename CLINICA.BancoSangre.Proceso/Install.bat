@echo off

SET PROG="CLINICA.BancoSangre.Proceso.exe"
SET FIRSTPART="C:\Windows\Microsoft.NET\Framework\v"
SET SECONDPART="\InstallUtil.exe"
SET DOTNETVER="4.0.30319"
  IF EXIST %FIRSTPART%%DOTNETVER%%SECONDPART% GOTO install
GOTO fail
:install
  ECHO Found .NET Framework version %DOTNETVER%
  ECHO Installing service %PROG%
  %FIRSTPART%%DOTNETVER%%SECONDPART% %PROG%
  GOTO end
:fail
  echo FAILURE -- Could not find .NET Framework install
:param_error
  echo USAGE: Install.bat [install type (I or U)] [application (.exe)]
:end
  ECHO DONE!!!
  Pause