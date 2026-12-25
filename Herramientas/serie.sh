# Juega varias rutas seguidas:  bash Herramientas/serie.sh Escena "ruta1:segundos ruta2:segundos"
# Cada ruta deja sus fotos juntas en salida/v_RUTA.jpg
H=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)
for r in $2; do n=${r%%:*}; echo "=== $n"; BOT=${BOT:-nivel3} bash "$H/jugar.sh" $n $1 ${r##*:} "$(cat "$H/rutas/$n.txt")" | cut -c1-110 | tail -${LINEAS:-24}; cp "$H/salida/v.jpg" "$H/salida/v_$n.jpg"; done
