import wave,os
from piper import PiperVoice,SynthesisConfig
from faster_whisper import WhisperModel
from difflib import SequenceMatcher
from eva import rd,no
from lines import L
import glob
V=PiperVoice.load(glob.glob('v/fa*amir*.onnx')[0]);W=WhisperModel('small',device='cpu',compute_type='int8',cpu_threads=1);lg,*S=L['ir']
for si,s in enumerate(S):
    for i,x in enumerate(s):
        b=(-1,)
        for q in range(4):
            f='cb/t.wav'
            with wave.open(f,'wb')as w:V.synthesize_wav(x,w,syn_config=SynthesisConfig(length_scale=.88,noise_scale=.75,noise_w_scale=.8))
            h=' '.join(z.text for z in W.transcribe(rd(f),language='fa')[0]);r=SequenceMatcher(None,no(h),no(x)).ratio()
            if r>b[0]:b=(r,h,open(f,'rb').read())
            if r>.9:break
        open(f'cb/ir_{"soa"[si]}{i+1}_0.wav','wb').write(b[2]);print(si,i,round(b[0],2),b[1] if b[0]<.9 else '',flush=True)
os.remove('cb/t.wav')
