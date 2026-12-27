#!/bin/bash
# play.sh RUN SCENARIO : downloads the Linux build once, runs the self-test
B=/home/claude/run/$1; if [ ! -d $B/g ]; then mkdir -p $B/g; id=$(gh api repos/polemarxos/Scorched-Mandate/actions/runs/$1/artifacts --jq '.artifacts[]|select(.name=="linux").id'); gh api repos/polemarxos/Scorched-Mandate/actions/artifacts/$id/zip > $B/a.zip && unzip -qo $B/a.zip -d $B && tar -xzf $B/*.tgz -C $B/g; fi
[ "$2" = get ] && { ls $B/g; exit; }
E=$(find $B/g -maxdepth 1 -type f -name 'ScorchedMandate*' ! -name '*.so' | head -1); chmod +x "$E"; S=$B/$2; mkdir -p $S
LIBGL_ALWAYS_SOFTWARE=1 timeout ${3:-560} xvfb-run -a -s "-screen 0 1600x900x24" "$E" -screen-fullscreen 0 -screen-width ${W:-1600} -screen-height ${H:-900} -force-glcore -autotest $2 -shots $S -logFile $S/player.log; echo "exit $?"
grep -aE "\[Test\]|Exception|rror" $S/player.log | sort | uniq -c | sort -rn | head -${N:-30}; ls $S
