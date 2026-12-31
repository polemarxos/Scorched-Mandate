cd /home/claude/sm; O=/home/claude/photo
t(){ [ -f $O/$1.jpg ] || nice -n 5 python3 photo.py $O/$1.jpg $2 $3 $4 $5 28 "$6" > $O/$1.log 2>&1; }
L='"load":1,"lens":50'
t gr gr mauler_gr 1000 1000 "{$L,\"d\":12.9,\"x\":-0.2,\"gain\":0.36,\"ev\":1.35,\"men\":[[-3.2,10,0.4,\"low\"]]}"
t us us mauler_us 1000 1000 "{$L,\"d\":13.6,\"x\":-0.2,\"gain\":0.30,\"ev\":1.25,\"seed\":8,\"men\":[[-3.0,10,0.35,\"low\"],[-3.9,11.4,0.1,\"low\"]]}"
t cn cn mauler_cn 1000 1000 "{$L,\"d\":12.9,\"x\":-0.4,\"gain\":0.42,\"ev\":1.2,\"seed\":3,\"men\":[[-3.2,10,0.4,\"low\"]]}"
t ru ru mauler_ru 1000 1000 "{$L,\"d\":12.6,\"x\":-0.5,\"a\":0.5,\"gain\":0.55,\"seed\":4,\"men\":[[2.7,9.6,-0.5,\"low\"]]}"
t tr tr mauler_tr 1000 1000 "{$L,\"d\":12.9,\"x\":-0.2,\"gain\":0.36,\"ev\":1.3,\"seed\":9,\"men\":[[-3.2,10,0.4,\"low\"]]}"
t ir ir mauler_ir 1000 1000 "{$L,\"d\":12.9,\"x\":-0.4,\"gain\":0.33,\"ev\":1.2,\"seed\":6,\"men\":[[-3.2,10,0.4,\"low\"]]}"
t il il mauler_il 1000 1000 "{$L,\"d\":13.2,\"x\":-0.2,\"gain\":0.33,\"ev\":1.2,\"seed\":7,\"men\":[[-3.2,10.2,0.4,\"low\"]]}"
t sup_gr gr kerberos 1120 640 '{"ev":1.35,"d":22,"lens":50,"x":0,"gain":0.36,"tz":2.0}'
t sup_us us valkyrie 1120 640 '{"col":["#6f787e","#5a6268","#3c4247"],"pat":1,"d":22,"lens":50,"z":7,"gain":0.30,"tz":7.4,"a":0.7}'
t sup_cn cn colossus 1120 640 '{"d":25,"lens":50,"gain":0.40,"tz":2.7}'
t sup_ru ru leviathan 1120 640 '{"d":21,"lens":50,"gain":0.55,"tz":2.0}'
t sup_tr tr hive 1120 640 '{"col":["#6f787e","#5a6268","#3c4247"],"pat":1,"d":31,"lens":50,"z":10,"gain":0.36,"tz":10.0,"x":1.5,"a":0.35}'
t sup_ir ir zagros 1120 640 '{"d":27,"lens":50,"gain":0.33,"tz":3.0}'
t sup_il il sentinel 1120 640 '{"d":21,"lens":50,"gain":0.33,"tz":2.0,"ev":1.25}'
echo finished > $O/done
