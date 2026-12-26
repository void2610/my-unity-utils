#!/bin/bash
# GameControllerBridge.m から、Apple silicon と Intel の両方で動く dylib を作る
set -euo pipefail
cd "$(dirname "$0")"
out=../libGameControllerBridge.dylib
clang -dynamiclib -fobjc-arc -fvisibility=hidden -O2 -Wall -arch arm64 -arch x86_64 -mmacosx-version-min=12.0 \
  -framework Foundation -framework GameController -framework IOKit \
  -install_name @rpath/libGameControllerBridge.dylib -o "$out" GameControllerBridge.m
codesign --force --sign - "$out"
lipo -archs "$out"
nm -gU "$out" | grep GameControllerBridge | sort -u
