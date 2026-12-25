# Manda una orden al editor de Unity abierto:  bash Herramientas/u.sh script eval --timeout 60 --file RUTA.cs
P=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)")
"$LOCALAPPDATA/Unity/bin/unity.exe" command "$@" --caller plugin --skill unity-cli --project-path "$P" 2>&1
