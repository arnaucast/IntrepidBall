# Manda un paso al Blender en directo y espera su respuesta:  bash Herramientas/vivo.sh archivo.py [segundos]
C=$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)/salida/cola; n=p$(date +%s%N); cp "$1" "$C/$n.t"; mv "$C/$n.t" "$C/$n.py"
for k in $(seq 1 $(( ${2:-60} * 4 ))); do [ -f "$C/$n.log" ] && { cat "$C/$n.log"; exit; }; sleep .25; done; echo "SIN RESPUESTA"
