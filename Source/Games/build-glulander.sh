#!/usr/bin/env bash
# Compila o Glulander (Vasco Costa, GPL-3.0) a partir do commit 51a8b30 do repositorio vascocosta/glulander
# (src/glulander.bas), com o ZX Basic (Boriel) 1.19.0, rodado direto do tarball da tag (Python 3.14, sem instalar),
# com as opcoes do script "build" do autor: --org 30000 -t -a -B (fita, autostart, loader Basic). Unica mudanca no
# jogo (glulander/no-screen-rom.patch): o jogo le o que ha em cada celula com SCREEN$, que o ZX Basic faz chamando a
# rotina da ROM da Sinclair; na ROM livre do nosso player (OpenSE) essa rotina estraga os atributos e a tela fica
# preta. O patch troca SCREEN$ por uma consulta a matriz current_level, que ja guarda os mesmos caracteres. O compilador e AGPL-3.0, mas so roda na build; o que entra no .tap e o jogo (GPL-3.0) mais a biblioteca de
# execucao e a stdlib do ZX Basic (screen.bas, string.bas e rotinas asm de runtime/), MIT salvo onde o arquivo diz
# outra coisa (heap: BSD); ver o LICENSE.txt da pasta do jogo.
#
#   src/FredGames.Bundler/Builds/build-glulander.sh
#
# Saida: artifacts/build/glulander/glulander.tap (rodar duas vezes gera o mesmo arquivo)

set -euo pipefail

ZXB=1.19.0
ZXB_SHA256=a1f83353b2b0f95bad129a132ac592bac32bf28e95542e5f65c51287e937dd9b
COMMIT=51a8b30325eaba706d01aac1cb4907f622da8e4f
GAME_SHA256=8b825fe14b4deda783e9a0ab7e2f1300edef982b65a5268f7c42e18a0ef72826

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
root="$(git -C "$here" rev-parse --show-toplevel 2>/dev/null || pwd)"
out="$root/artifacts/build/glulander"
cache="$root/artifacts/build/cache"
zxb="$root/artifacts/tools/zxbasic-$ZXB"

mkdir -p "$cache"
fetch() { [ -f "$2" ] || curl -fsSL --retry 4 "$1" -o "$2"; echo "$3  $2" | shasum -a 256 -c -; }
fetch "https://github.com/boriel-basic/zxbasic/archive/refs/tags/v$ZXB.tar.gz" "$cache/zxbasic-$ZXB.tar.gz" "$ZXB_SHA256"
fetch "https://github.com/vascocosta/glulander/archive/$COMMIT.tar.gz" "$cache/glulander-51a8b30.tar.gz" "$GAME_SHA256"

if [ ! -f "$zxb/zxbc.py" ]; then
  rm -rf "$zxb" && mkdir -p "$zxb"
  tar -xzf "$cache/zxbasic-$ZXB.tar.gz" -C "$zxb" --strip-components 1
fi

rm -rf "$out" && mkdir -p "$out/game"
tar -xzf "$cache/glulander-51a8b30.tar.gz" -C "$out/game" --strip-components 1
cd "$out/game"
patch -s -p1 < "$here/glulander/no-screen-rom.patch"
python3 -I "$zxb/zxbc.py" --org 30000 -t -a -B src/glulander.bas -o "$out/glulander.tap" >"$out/zxbc.log" 2>&1 || { tail -30 "$out/zxbc.log"; exit 1; }
