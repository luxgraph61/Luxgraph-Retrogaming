#!/usr/bin/env bash
# Compila Escape from Cnossus (Felix Plesoianu / No Time To Play, MIT) a partir do commit 63062fa do repositorio
# notimetoplay/spectral-dungeons (cnossus.bas), com o ZX Basic (Boriel) 1.19.0, rodado direto do tarball da tag
# (Python 3.14, sem instalar). O jogo e do tempo do ZX Basic 1.2; o compilador novo exige que uma funcao usada antes
# de definida seja declarada, entao o unico ajuste e uma linha "declare function subdivideHigh" (patch
# escape-from-cnossus/forward-declaration.patch). O compilador e AGPL-3.0, mas so roda na build; o que entra no .tap
# e o jogo mais a biblioteca de execucao e a stdlib do ZX Basic (print64.bas e rotinas asm de runtime/), MIT salvo
# onde o arquivo diz outra coisa (heap: BSD); ver o LICENSE.txt da pasta do jogo.
#
#   src/FredGames.Bundler/Builds/build-escape-from-cnossus.sh
#
# (opcoes -t -a -B: fita, autostart e loader Basic, como no Glulander)
# Saida: artifacts/build/escape-from-cnossus/cnossus.tap (rodar duas vezes gera o mesmo arquivo)

set -euo pipefail

ZXB=1.19.0
ZXB_SHA256=a1f83353b2b0f95bad129a132ac592bac32bf28e95542e5f65c51287e937dd9b
COMMIT=63062fa0dde31c08c3764b4863a3483dba2512e6
GAME_SHA256=76310e7d94d6cb4aed15298ff33575e161a56de9fa854c67bf71abc12e23cc4b

here="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
root="$(git -C "$here" rev-parse --show-toplevel 2>/dev/null || pwd)"
out="$root/artifacts/build/escape-from-cnossus"
cache="$root/artifacts/build/cache"
zxb="$root/artifacts/tools/zxbasic-$ZXB"

mkdir -p "$cache"
fetch() { [ -f "$2" ] || curl -fsSL --retry 4 "$1" -o "$2"; echo "$3  $2" | shasum -a 256 -c -; }
fetch "https://github.com/boriel-basic/zxbasic/archive/refs/tags/v$ZXB.tar.gz" "$cache/zxbasic-$ZXB.tar.gz" "$ZXB_SHA256"
fetch "https://github.com/notimetoplay/spectral-dungeons/archive/$COMMIT.tar.gz" "$cache/spectral-dungeons-63062fa.tar.gz" "$GAME_SHA256"

if [ ! -f "$zxb/zxbc.py" ]; then
  rm -rf "$zxb" && mkdir -p "$zxb"
  tar -xzf "$cache/zxbasic-$ZXB.tar.gz" -C "$zxb" --strip-components 1
fi

rm -rf "$out" && mkdir -p "$out/game"
tar -xzf "$cache/spectral-dungeons-63062fa.tar.gz" -C "$out/game" --strip-components 1
cd "$out/game"
patch -s -p1 < "$here/escape-from-cnossus/forward-declaration.patch"
python3 -I "$zxb/zxbc.py" -t -a -B cnossus.bas -o "$out/cnossus.tap" >"$out/zxbc.log" 2>&1 || { tail -30 "$out/zxbc.log"; exit 1; }
