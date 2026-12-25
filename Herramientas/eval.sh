# Ejecuta un .cs de esta carpeta en Unity:  bash Herramientas/eval.sh construir_nivel1
H=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)")
bash "$H/u.sh" script eval --timeout 110 --file "$H/$1.cs" | grep -v hint
