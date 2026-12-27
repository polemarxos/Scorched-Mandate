import torch,time,soundfile as sf,os,sys
from chatterbox.mtl_tts import ChatterboxMultilingualTTS as M
from lines import L
torch.set_num_threads(2);m=M.from_pretrained(device='cpu');os.makedirs('cb',exist_ok=True)
for q in range(1):
    for n in('tr','gr','il','ru','cn','us'):
        lg,*S=L[n];m.prepare_conditionals(f'ref_{n}.wav',exaggeration=.75)
        for si,s in enumerate(S):
            for i,x in enumerate(s):
                f=f'cb/{n}_{"soa"[si]}{i+1}_{q}.wav'
                if os.path.exists(f):continue
                t=time.time();torch.manual_seed(q*100+i)
                try:w=m.generate(x,language_id=lg,exaggeration=.75,cfg_weight=.4,temperature=.7)
                except Exception as e:print(f,e,flush=True);continue
                sf.write(f,w.squeeze().cpu().numpy(),m.sr);print(f,round(w.shape[-1]/m.sr,2),'s in',round(time.time()-t),flush=True)
