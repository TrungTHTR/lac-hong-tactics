@echo off
cd /d "%~dp0"
python Tools\serve.py --open
if errorlevel 1 pause
