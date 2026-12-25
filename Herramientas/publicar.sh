# Sube Builds/Web a GitHub Pages y comprueba que lo publicado es igual:  bash Herramientas/publicar.sh "mensaje"
set -e
R=$(cygpath -m "$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"); P=$R/Herramientas/salida/pag; U=https://arnaucast.github.io/IntrepidBall
[ -f "$R/Builds/Web/index.html" ] || { echo "Falta Builds/Web"; exit 1; }
cd "$R"; git fetch -q origin; git worktree add -q --detach "$P" origin/gh-pages; cd "$P"
git rm -rq --ignore-unmatch .; cp -r "$R/Builds/Web/." .; touch .nojekyll; git add -A 2>/dev/null
git commit -q -m "${1:-Versión web}"; git push -q origin HEAD:gh-pages
for k in $(seq 1 40); do [ "$(curl -s "$U/index.html?x=$RANDOM" | md5sum)" = "$(git show HEAD:index.html | md5sum)" ] && break; sleep 6; done
for f in index.html Build/*; do [ "$(curl -s "$U/$f" | md5sum)" = "$(git show HEAD:$f | md5sum)" ] && echo "igual $f" || echo "DISTINTO $f"; done
cd "$R"; git worktree remove --force "$P"
