import re,sys,subprocess,glob,os
S=sys.argv[1]; U='C:/Program Files/Unity/Hub/Editor/6000.7.1f1/Editor/Data/DotNetSdk/'; csc=glob.glob(U+'sdk/*/Roslyn/bincore/csc.dll')[0]
def d(ad,ek,yeni):
    x=open(ad+'.csproj',encoding='utf-8-sig').read(); src=[a.replace('\\','/') for a in re.findall(r'<Compile Include="([^"]+)"',x)]; src=[a for a in src if os.path.exists(a)]+[y for y in yeni if y not in src]
    src=[(S+'/yeni/'+os.path.basename(a)) if os.path.exists(S+'/yeni/'+os.path.basename(a)) else a for a in src]
    ref=[a for a in re.findall(r'<HintPath>([^<]+)</HintPath>',x) if os.path.exists(a)]+glob.glob('Library/ScriptAssemblies/*.dll'); ad2=set(); r2=[]
    for a in ref+ek:
        b=os.path.basename(a)
        if b in ad2 or b.startswith('Assembly-CSharp') and a not in ek: continue
        ad2.add(b); r2.append(a)
    de=re.search(r'<DefineConstants>([^<]+)',x)[1]; o=f'{S}/der/{ad}.dll'
    open(f'{S}/der/{ad}.rsp','w',encoding='utf-8').write('\n'.join(['-nologo','-nostdlib+','-noconfig','-target:library','-langversion:9.0','-unsafe+','-warn:0',f'-out:"{o}"','-define:'+de]+[f'-r:"{a}"' for a in r2]+[f'"{a}"' for a in src]))
    p=subprocess.run([U+'dotnet.exe',csc,'@'+f'{S}/der/{ad}.rsp'],capture_output=True,text=True,errors='replace'); h=[l for l in p.stdout.splitlines() if 'error' in l]; print(ad,'kaynak',len(src),'hata',len(h)); print('\n'.join(l[:230] for l in h[:8])); return o
os.makedirs(S+'/der',exist_ok=True); G='Assets/NeonHorizon/'; o=d('Assembly-CSharp',[],[a.replace('\\','/') for a in glob.glob(G+'Scripts/*.cs')]); d('Assembly-CSharp-Editor',[o],[a.replace('\\','/') for a in glob.glob(G+'Editor/*.cs')])
