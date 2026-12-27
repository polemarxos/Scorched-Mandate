import wave,os,io,numpy as np,subprocess
from piper import PiperVoice,SynthesisConfig
from faster_whisper import WhisperModel
from difflib import SequenceMatcher
import re,unicodedata
E={'start':("Η βάση είναι στις διαταγές σας, διοικητά.","The base is yours, commander."),'attack':("Η βάση μας δέχεται επίθεση.","Our base is under attack."),'attackE':("Χτυπούν τους εργάτες μας.","Our workers are under attack."),'built':("Το κτίριο είναι έτοιμο.","Building complete."),'upgrade':("Η αναβάθμιση ολοκληρώθηκε.","Upgrade complete."),'nomoney':("Δεν φτάνουν τα χρήματα.","Not enough money."),'power':("Δεν φτάνει το ρεύμα.","Our power is low."),'swr':("Το υπερόπλο είναι έτοιμο.","Our superweapon is ready."),'swrE':("Προσοχή. Το υπερόπλο του εχθρού είναι έτοιμο.","Warning. The enemy superweapon is ready."),'swb':("Ο εχθρός έχτισε υπερόπλο.","The enemy has built a superweapon."),'launchE':("Προσοχή! Ο εχθρός εκτόξευσε υπερόπλο.","Warning! The enemy has launched a superweapon."),'launch':("Το υπερόπλο εκτοξεύτηκε.","Superweapon launched."),'rank':("Ανεβήκατε βαθμό. Διαλέξτε νέα δύναμη.","You have been promoted. Choose a new power."),'cap':("Πήραμε τη γεώτρηση.","Oil derrick captured."),'capE':("Ο εχθρός πήρε τη γεώτρηση.","The enemy has taken an oil derrick."),'super':("Το υπερόχημά μας είναι έτοιμο.","Our super vehicle is ready."),'supE':("Ο εχθρός έβγαλε υπερόχημα.","The enemy has built a super vehicle."),'noplace':("Δεν μπορούμε να χτίσουμε εκεί.","We cannot build there."),'win':("Νίκη! Συγχαρητήρια, διοικητά.","Victory! Well done, commander."),'lose':("Ηττηθήκαμε.","We have been defeated.")}
def rd(f):return np.frombuffer(subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','1','-ar','16000','-f','f32le','-'],capture_output=True).stdout,'f4').copy()
no=lambda s:re.sub(r'[^\w ]','',unicodedata.normalize('NFD',s.lower())).replace('\u0301','')
no=lambda s:''.join(c for c in unicodedata.normalize('NFD',s.lower())if c.isalnum())
if __name__=='__main__':
    os.makedirs('eva',exist_ok=True);W=WhisperModel('small',device='cpu',compute_type='int8',cpu_threads=1)
    for li,(lg,v)in enumerate((('el','el_GR-rapunzelina-medium'),('en','en_US-kristin-medium'))):
        V=PiperVoice.load(f'v/{v}.onnx')
        for k,t in E.items():
            best=(0,)
            for q in range(6):
                f=f'eva/t.wav'
                with wave.open(f,'wb')as w:V.synthesize_wav(t[li],w,syn_config=SynthesisConfig(length_scale=.98,noise_scale=.5,noise_w_scale=.6))
                h=' '.join(s.text for s in W.transcribe(rd(f),language=lg)[0]);s=SequenceMatcher(None,no(h),no(t[li])).ratio()
                if s>best[0]:best=(s,h,open(f,'rb').read())
                if s>.97:break
            open(f'eva/{lg}_{k}.wav','wb').write(best[2]);print(lg,k,round(best[0],2),'' if best[0]>.95 else best[1],flush=True)
