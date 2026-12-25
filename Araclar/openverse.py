# Openverse ses kütüphanesi (üyeliksiz, açık API). Yalnız CC0 sonuç alır.
#   py -3.12 Araclar/openverse.py ara liste.txt sonuc.json     liste satırı: ad|arama|enaz sn|ençok sn
#   py -3.12 Araclar/openverse.py indir secim.txt klasor       secim satırı: ad|freesound no
import sys,json,time,re,os,urllib.request,urllib.parse
UA={'User-Agent':'sound-search/1.0'}
def al(u,n=30_000_000):
    for i in range(4):
        try:
            with urllib.request.urlopen(urllib.request.Request(u,headers=UA),timeout=30) as r: return r.read(n)
        except urllib.error.HTTPError as e:
            if e.code!=429 or i==3: raise
            time.sleep(20)
def ara(q,en,cok,adet=6):
    j=json.loads(al('https://api.openverse.org/v1/audio/?'+urllib.parse.urlencode(dict(q=q,license='cc0',source='freesound',page_size=20)))); L=[]
    for r in j['results']:
        s=(r.get('duration') or 0)/1000
        if r['license']=='cc0' and en<=s<=cok and not r.get('mature'): L.append(dict(no=int(r['foreign_landing_url'].rstrip('/').split('/')[-1]),ad=r['title'],sn=round(s,1),url=r['url'],sayfa=r['foreign_landing_url'],kim=r['creator']))
    return L[:adet]
if sys.argv[1]=='ara':
    S=json.load(open(sys.argv[3],encoding='utf-8')) if os.path.exists(sys.argv[3]) else {}
    for l in open(sys.argv[2],encoding='utf-8'):
        if not l.strip(): continue
        ad,q,a,b=l.strip().split('|')
        try: S[ad]=ara(q,float(a),float(b))
        except Exception as e: print('HATA',ad,str(e)[:80]); continue
        print(ad+': '+' ; '.join('%d %s %.1f'%(r['no'],r['ad'][:34],r['sn']) for r in S[ad])); time.sleep(3.2)
        json.dump(S,open(sys.argv[3],'w',encoding='utf-8'),ensure_ascii=False,indent=0)
else:
    js,sec,kl=sys.argv[2:5]; H={r['no']:r for L in json.load(open(js,encoding='utf-8')).values() for r in L}; os.makedirs(kl,exist_ok=True); K=open(os.path.join(kl,'KAYNAK.txt'),'a',encoding='utf-8')
    for l in open(sec,encoding='utf-8'):
        if not l.strip(): continue
        ad,no=l.strip().split('|'); r=H[int(no)]; y=os.path.join(kl,ad+'.mp3')
        if os.path.exists(y): continue
        try: s=al(r['sayfa']).decode('utf-8','ignore'); ok='publicdomain/zero' in s   # lisans ses sayfasından da doğrulanır
        except Exception as e: print('SAYFA AÇILMADI',ad,no,str(e)[:60]); continue
        if not ok: print('CC0 DEĞİL, ATLANDI',ad,no); continue
        b=al(r['url'])
        if not(b[:3]==b'ID3' or b[:1]==b'\xff'): print('MP3 DEĞİL',ad); continue
        open(y,'wb').write(b); K.write('%s | %s | %s | %s | CC0 1.0\n'%(ad,r['ad'],r['kim'],r['sayfa'])); K.flush(); print('OK',ad,no,len(b)//1024,'KB'); time.sleep(1)
