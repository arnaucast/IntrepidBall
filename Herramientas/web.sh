# Genera la versión web en Builds/Web (4-5 min). Antes, para el servidor de prueba "web".
H=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"); mkdir -p "$H/salida"
bash "$H/eval.sh" web | tail -1
for k in $(seq 1 110); do sleep 5; r=$(cat "$H/salida/web.txt"); [ "$r" != pedido ] && [ "$r" != empieza ] && break; [ $k = 6 ] && [ "$r" = pedido ] && { echo "no ha arrancado"; exit 1; }; done
echo "$r" | head -c 600; echo; cat "$H/../Builds/resultado.txt"
