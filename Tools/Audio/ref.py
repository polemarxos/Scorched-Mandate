import wave,subprocess
from piper import PiperVoice,SynthesisConfig
T={'us':('en_US-norman-medium','The convoy left the harbor before sunrise. We kept the radio quiet, watched the hills, and waited for the signal to move forward.'),'ru':('ru_RU-dmitri-medium','Колонна вышла до рассвета. Мы молчали, смотрели на холмы и ждали сигнала к движению вперёд.'),'gr':('en_US-joe-medium','The convoy left the harbor before sunrise. We kept the radio quiet, watched the hills, and waited for the signal to move forward.'),'tr':('ru_RU-denis-medium','Колонна вышла до рассвета. Мы молчали, смотрели на холмы и ждали сигнала к движению вперёд.'),'il':('fa_IR-amir-medium','کاروان پیش از طلوع آفتاب حرکت کرد. ما ساکت ماندیم و منتظر علامت حرکت شدیم. هوا سرد بود و جاده خالی.')}
for k,(v,t)in T.items():
    V=PiperVoice.load(f'v/{v}.onnx')
    with wave.open(f'ref_{k}.wav','wb')as w:V.synthesize_wav(t,w)
