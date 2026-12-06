@echo off
setlocal
cd /d "%~dp0"

set PORT=8777
set PYEXE=

for %%P in (py python python3) do (
  if not defined PYEXE (
    where %%P >nul 2>nul && set PYEXE=%%P
  )
)
if not defined PYEXE (
  if exist "C:\Users\ASUS\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe" (
    set "PYEXE=C:\Users\ASUS\.dsh\dsh-runtimes\dsh-primary-runtime\dependencies\python\python.exe"
  )
)
if not defined PYEXE (
  echo [x] 没找到 Python，无法启动本地浏览服务。
  echo     任选其一：安装 Python，或把 out 目录丢给任何静态 web 服务器。
  pause
  exit /b 1
)

echo 来自星尘 · PC 资源浏览器
echo   http://127.0.0.1:%PORT%/viewer/
echo   关闭本窗口即停止服务。
echo.

start "" /min cmd /c "timeout /t 2 >nul & start "" "http://127.0.0.1:%PORT%/viewer/""
"%PYEXE%" "%~dp0work\serve.py" %PORT%
