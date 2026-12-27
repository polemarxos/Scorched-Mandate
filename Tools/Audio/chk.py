import glob,os
from eva import rd,no
from lines import L
from difflib import SequenceMatcher
from faster_whisper import WhisperModel
W=WhisperModel('small',device='cpu',compute_type='int8',cpu_threads=1)
for f in sorted(glob.glob('cb/??_??_0.wav')):
    n,k,_=os.path.basename(f).split('_')
    if n=='ir':continue
    x=L[n][1+'soa'.index(k[0])][int(k[1])-1];h=' '.join(s.text for s in W.transcribe(rd(f),language=L[n][0])[0]);r=SequenceMatcher(None,no(h),no(x)).ratio()
    print(n,k,round(r,2),'' if r>.8 else x+' | '+h)
