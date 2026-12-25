# Hikâye ve soygun konuşmalarını seslendirir (Chatterbox Multilingual, MIT). Sesler tamamen yapaydır: modelin kendi sesi perde/boy değiştirilip örnek yapılır, gerçek kişi sesi kullanılmaz.
# Kullanım: ort/Scripts/python.exe -X utf8 seslendir.py ornek | uret [en_cok] ; çıktı: Assets/NeonHorizon/Resources/NeonHorizon/Ses/Konus/<fnv1a>.ogg
import os,re,sys,io,time,random
H='E:/NEON_HORIZON_STUDIO/TOOLS/seslendirme'; os.environ.setdefault('HF_HOME',H+'/hf'); os.environ['HF_HUB_DISABLE_SYMLINKS']='1'; os.environ['HF_HUB_DISABLE_TELEMETRY']='1'; os.environ['HF_HUB_DISABLE_XET']='1'
import numpy as np, soundfile as sf
K=os.path.dirname(os.path.dirname(os.path.abspath(__file__))); M=K+'/Assets/NeonHorizon/Resources/NeonHorizon/Metin/'; C=K+'/Assets/NeonHorizon/Resources/NeonHorizon/Ses/Konus/'
# ad: (perde katsayısı, abartı, cfg)
SES={'Defne':(1.10,.55,.5),'Lara':(1.20,.65,.45),'Kerem':(.86,.6,.45),'Kaptan':(.76,.45,.5),'Rıza Kaptan':(.72,.4,.5),'Müdür Sönmez':(.82,.35,.55),'Bant':(.80,.4,.5),'İşçi':(.90,.5,.5),'Çırak':(.96,.6,.45),'Yazılımcı':(.92,.45,.5)}
def fnv(s):
    h=2166136261
    for b in s.encode('utf-8'): h=((h^b)*16777619)&0xffffffff
    return '%08x'%h
def satirlar():
    o=[]
    for f in ('hikaye','soygun'):
        for l in io.open(M+f+'.txt',encoding='utf-8'):
            m=re.match(r'^(?:\[[^\]]*\] )?([^|:?#]+): (.+)$',l.strip())
            if m and m.group(1) in SES: o.append((m.group(1),m.group(2).strip()))
    return o
def temiz(t): return re.sub(r'\s+',' ',re.sub(r'^\([^)]*\)\s*','',t).replace('"','').replace('...',',')).strip(' ,')
def sade(t): return re.sub(r'[^a-zçğıöşü0-9 ]','',t.replace('İ','i').replace('I','ı').lower()).split()
BIR=['','bir','iki','üç','dört','beş','altı','yedi','sekiz','dokuz']; ON=['','on','yirmi','otuz','kırk','elli','altmış','yetmiş','seksen','doksan']
def sayi(n): return 'sıfır' if n==0 else ' '.join(q for q in ((sayi(n//1000) if n>1999 else '')+' bin' if n>999 else '',(BIR[n//100%10] if n//100%10>1 else '')+' yüz' if n//100%10 else '',ON[n//10%10],BIR[n%10]) if q).strip()
def yazi(t): return re.sub(r'\d{1,6}',lambda m:' '+sayi(int(m.group()))+' ',t)
def fark(a,b):
    d=list(range(len(b)+1))
    for i,x in enumerate(a,1):
        p,d[0]=d[0],i
        for j,y in enumerate(b,1): p,d[j]=d[j],min(d[j]+1,d[j-1]+1,p+(x!=y))
    return d[-1]/max(1,len(a))
def boy(x,k):
    n=int(len(x)/k); return np.interp(np.linspace(0,len(x)-1,n),np.arange(len(x)),x).astype(np.float32)
def telsiz(x,sr):
    F=np.fft.rfft(x); f=np.fft.rfftfreq(len(x),1/sr); F*=1/(1+(380/np.maximum(f,1))**6)*1/(1+(f/2900)**8); y=np.tanh(np.fft.irfft(F,len(x))*3.2)*.5; return (y+np.random.randn(len(y))*.004).astype(np.float32)
def kur():
    import torch
    from chatterbox.mtl_tts import ChatterboxMultilingualTTS
    return torch,ChatterboxMultilingualTTS.from_pretrained(device='cuda' if torch.cuda.is_available() else 'cpu')
if __name__=='__main__':
    ne=sys.argv[1]; os.makedirs(H+'/ornek',exist_ok=True); os.makedirs(C,exist_ok=True); torch,m=kur(); print('model hazır',m.sr,flush=True)
    kok=H+'/ornek/kok.wav'
    if not os.path.exists(kok):
        torch.manual_seed(7); w=m.generate('Akşam vapuru kaçırınca iskelede çay içtim. Rüzgâr denizden esiyordu, martılar susmuştu. Şehir uzaktan bakınca hâlâ güzel, ama yaklaşınca sesini duyuyorsun.',language_id='tr',exaggeration=.5,cfg_weight=.5); sf.write(kok,w.squeeze().cpu().numpy(),m.sr)
    x,sr=sf.read(kok)
    for a,(k,_,_) in SES.items():
        p=H+'/ornek/'+fnv(a)+'.wav'
        if not os.path.exists(p): sf.write(p,boy(x,k),sr)
    if ne=='ornek': sys.exit()
    from faster_whisper import WhisperModel
    wh=WhisperModel('small',device='cpu',compute_type='int8',cpu_threads=6,download_root=H+'/hf/whisper'); L=satirlar(); n=int(sys.argv[2]) if len(sys.argv)>2 else 999; rap=io.open(H+'/rapor.txt','a',encoding='utf-8')
    for a,t in L:
        cik=C+fnv(t)+'.ogg'
        if os.path.exists(cik): continue
        if n<=0: break
        n-=1; en=None; tt=temiz(t); t0=time.time()
        for d in range(4):
            torch.manual_seed(100+d*17); k,ab,cf=SES[a]; w=m.generate(tt,language_id='tr',audio_prompt_path=H+'/ornek/'+fnv(a)+'.wav',exaggeration=ab,cfg_weight=cf,temperature=.7).squeeze().cpu().numpy(); sf.write(H+'/ornek/son.wav',w,m.sr)
            s,_=wh.transcribe(H+'/ornek/son.wav',language='tr'); du=yazi(' '.join(q.text for q in s)); f=fark(sade(tt),sade(du)); hiz=len(tt)/(len(w)/m.sr); f2=f+(.3 if hiz<7 or hiz>24 else 0)
            if en is None or f2<en[0]: en=(f2,w,du,hiz)
            if f2<.13: break
        f2,w,du,hiz=en; w=w/max(1e-4,np.abs(w).max())*.89
        if 'elsiz' in t[:14] or a=='Bant': w=telsiz(w,m.sr)
        ok=f2<=.34
        if ok: sf.write(cik,w,m.sr,format='OGG',subtype='VORBIS')
        rap.write(f"{'TAMAM' if ok else 'KALDI'} {f2:.2f} {hiz:.0f} {a} | {tt} | {du}\n"); rap.flush(); print('ok' if ok else 'KALDI',round(f2,2),a,round(time.time()-t0),'sn',flush=True)
