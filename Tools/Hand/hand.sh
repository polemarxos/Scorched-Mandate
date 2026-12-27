#!/bin/bash
# hand.sh RUN SCRIPT PAUSE BOOT
B=/home/claude/run/$1; O=$B/hand_$2; mkdir -p $O; E=$B/g/ScorchedMandate; chmod +x $E
xvfb-run -a -s "-screen 0 960x540x24" bash -c "LIBGL_ALWAYS_SOFTWARE=1 $E -screen-fullscreen 0 -screen-width 960 -screen-height 540 -force-glcore -gfx 0 -logFile $O/player.log & P=\$!; sleep $4; python3 /home/claude/sm/hand.py $O $3 /home/claude/sm/$2.py; kill \$P"
grep -aE "Exception|NullRef" $O/player.log | sort | uniq -c | head; ls $O
