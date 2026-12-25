# Un jugador automático recorre un nivel:  BOT=nivel1 bash Herramientas/jugar.sh nombre Escena segundos "ruta"
# Deja en Herramientas/salida: nombre.txt (registro), nombreN.png (fotos) y v.jpg (todas juntas).
H=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"); O=$H/salida; mkdir -p "$O"; cd "$O"
rm -f $1.txt $1[0-9]*.png v.jpg; cp "$H/bots/${BOT:-nivel1}.txt" r_$1.cs; echo "return Bot.Ir(\"$4\", @\"$O/$1.txt\", 1f, \"$1\");" >> r_$1.cs
echo "UnityEditor.SceneManagement.EditorSceneManager.OpenScene(\"Assets/_Juego/Escenas/$2.unity\"); return \"abierta\";" > r_ab.cs
bash "$H/u.sh" script eval --file "$O/r_ab.cs" --timeout 40 | tail -1; bash "$H/u.sh" editor.playmode start --timeout 60 | tail -1
for k in $(seq 1 8); do r=$(bash "$H/u.sh" script eval --file "$O/r_$1.cs" --timeout 40 | tail -2); echo "$r" | grep -q "en marcha" && break; sleep 1; done; echo "$r" | cut -c1-500
echo "$r" | grep -q "en marcha" || { bash "$H/u.sh" editor.playmode stop | tail -1; exit 1; }
for k in $(seq 1 $3); do sleep 1; grep -q FIN $1.txt 2>/dev/null && break; done; grep -v "paso ir" $1.txt | cut -c1-130 | tail -45
bash "$H/u.sh" editor.playmode stop | tail -1; bash "$H/u.sh" console status | grep counts
n=$(ls $1[0-9]*.png 2>/dev/null | wc -l); [ $n -gt 0 ] && python "$H/hoja.py" v.jpg $n $(ls $1[0-9]*.png | sort -V)
