# İndirilen mp3'leri oyuna hazırlar: mono, 44100, sessizlik kesme, ses eşitleme, döngü dikişi, adım ayırma -> ogg
#   py -3.12 Araclar/sesisle.py <mp3 klasörü> <Resources/NeonHorizon/Ses> liste.txt     satır: ad|tür(vur,dongu,adim)|en çok sn|tepe
import sys,os,json; sys.path.insert(0,'H:/NeonHorizonDosyaları/py')
import numpy as np, soundfile as sf
from scipy.signal import resample_poly,butter,sosfilt
from math import gcd
SR=44100; G,C,L=sys.argv[1:4]
def oku(y):
    a,s=sf.read(y,always_2d=True); a=a.mean(1)
    if s!=SR: g=gcd(s,SR); a=resample_poly(a,SR//g,s//g)
    return sosfilt(butter(2,35,'hp',fs=SR,output='sos'),a)
def zarf(a,n=441): k=len(a)//n; return np.sqrt((a[:k*n].reshape(k,n)**2).mean(1)+1e-12)
def sin(a,bas=.002,son=.03):
    a=a.copy(); i=int(bas*SR); j=min(int(son*SR),len(a)//3); a[:i]*=np.linspace(0,1,i); a[-j:]*=np.linspace(1,0,j)**2; return a
def yaz(ad,a,tepe):
    a=a/max(np.abs(a).max(),1e-6)*tepe; y=os.path.join(C,ad+'.ogg')
    with sf.SoundFile(y,'w',SR,1,format='OGG',subtype='VORBIS') as f:
        for i in range(0,len(a),SR): f.write(a[i:i+SR].astype(np.float32))
    e=zarf(a); print('%-14s %5.1f sn rms %.3f  %d KB'%(ad,len(a)/SR,np.sqrt((a**2).mean()),os.path.getsize(y)//1024))
for l in open(L,encoding='utf-8'):
    if not l.strip(): continue
    ad,tur,cok,tepe=l.strip().split('|'); cok=float(cok); tepe=float(tepe); y=os.path.join(G,ad+'.mp3')
    if not os.path.exists(y): print('YOK',ad); continue
    a=oku(y); e=zarf(a)
    if tur=='vur':
        i=max(0,int(np.argmax(e>e.max()*.12))-1); a=a[i*441:]; e=e[i:]; s=np.nonzero(e>e.max()*.012)[0][-1]+3; a=a[:min(s*441,int(cok*SR))]; yaz(ad,sin(a,.001,.12),tepe)
    elif tur=='dongu':   # en düzgün parçayı seç, başı sona 1,5 sn karıştır
        n=int(cok*SR); d=int(1.5*SR); n=min(n,len(a)-d-1)
        if n<SR*2: d=int(.25*SR); n=len(a)-d-1
        en=None
        for b in range(0,max(1,len(a)-n-d),SR):
            z=zarf(a[b:b+n+d],4410); u=z.std()/z.mean()+(z.max()/z.mean())*.15
            if en is None or u<en[0]: en=(u,b)
        p=a[en[1]:en[1]+n+d]; w=np.linspace(0,1,d); g=p[:n].copy(); g[:d]=p[:d]*np.sqrt(w)+p[n:n+d]*np.sqrt(1-w)
        r=np.sqrt((g**2).mean()); g=np.tanh(g/r*.13/.8)*.8; yaz(ad,g,min(tepe,np.abs(g).max()))
    else:   # adim: tek tek adımlar, en benzer yükseklikteki 6 tanesi
        t=e.max()*.28; P=[]; son=-99
        for i in range(1,len(e)-1):
            if e[i]>t and e[i]>=e[i-1] and e[i]>=e[i+1] and i-son>22: P.append(i); son=i
        P=[i for i in P if i>4 and i+30<len(e)]; m=np.median([e[i] for i in P]) if P else 0; P=sorted(sorted(P,key=lambda i:abs(e[i]-m))[:6])
        for k,i in enumerate(P):
            j=i
            while j>i-9 and e[j-1]<e[j]: j-=1
            q=a[max(0,j-1)*441:max(0,j-1)*441+int(cok*SR)]; yaz(ad+str(k),sin(q,.002,.12),tepe)
        if len(P)<4: print('AZ ADIM',ad,len(P))
