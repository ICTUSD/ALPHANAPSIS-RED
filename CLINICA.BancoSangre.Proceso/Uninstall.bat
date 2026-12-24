@echo off

SET PROG="CLINICA.BancoSangre.Proceso.exe"
SET FIRSTPART="C:\Windows\Microsoft.NET\Framework\v"
SET SECONDPART="\InstallUtil.exe"
SET DOTNETVER="4.0.30319"
SET UNINSTALL="/u"
  IF EXIST %FIRSTPART%%DOTNETVER%%SECONDPART% GOTO install
GOTO fail
:install
  ECHO Found .NET Framework version %DOTNETVER%
  ECHO Uninstalling service %PROG%
  %FIRSTPART%%DOTNETVER%%SECONDPART% %UNINSTALL% %PROG%
  GOTO end
:fail
  echo FAILURE -- Could not find .NET Framework install
:param_error
  echo USAGE: Uninstall.bat [install type (I or U)] [application (.exe)]
:end
  ECHO DONE!!!
  Pause