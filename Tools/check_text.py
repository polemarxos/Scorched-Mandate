#!/usr/bin/env python3
"""Every text key once, and every key that the code asks for exists. Run before each push."""
import re,glob,collections,sys,os
D=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../Assets/Scorched/Scripts/');t=open(D+'Txt.cs').read();K=re.findall(r'\{"([A-Za-z0-9_]+)",\s*new\[\]',t);bad=[k for k,n in collections.Counter(K).items()if n>1];K=set(K);miss=set()
for f in glob.glob(D+'*.cs'):
    if f.endswith(('Txt.cs','/Net.cs')):continue
    miss|={k for k in re.findall(r'\bT\("([A-Za-z0-9_]+)"\)',open(f).read())if k not in K}
d=open(D+'Data.cs').read();miss|={'d_'+k for k in re.findall(r'new Def\{id="(\w+)"',d)if'd_'+k not in K and k not in('house0','house1','tower')}
print('double:',bad,'missing:',sorted(miss));sys.exit(1 if bad or miss else 0)
