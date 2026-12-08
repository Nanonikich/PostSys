@echo off
REM Переход в каталог src
cd /d "%~dp0src"

REM Применение всех миграций до актуальной модели
"C:\Program Files\dotnet\dotnet.exe" ef database update --project "postSys.dal.prj\postSys.dal.csproj" --startup-project "postSys.service.prj\postSys.service.csproj" --context PostSys.Dal.Persistence.WriteDbContext --configuration Debug

IF %ERRORLEVEL% NEQ 0 (
    echo Миграции завершены с ошибками.
    @pause
) ELSE (
    echo Миграции успешно применены.
    @pause
)