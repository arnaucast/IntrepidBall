# Compila. Si no dice nada, ha ido bien.
P=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)")
"$LOCALAPPDATA/Unity/bin/unity.exe" recompile --timeout 110 --project-path "$P" 2>&1 | grep -iE "error|ok|success|complet" | sort -u | head -30
