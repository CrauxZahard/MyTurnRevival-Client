"""Leah's story picture: a cheer in her own tavern (the lobby's painting)."""
from pictures import *
def paper(w,h,seed=58):
    """Watercolour paper: fine grain plus soft blotches, as in the game's story pictures."""
    r=np.random.default_rng(seed); n=np.zeros((h,w),np.float32)
    for s,k in ((.7,.9),(2.2,1.0),(9,1.1),(40,1.3)):
        q=cv2.GaussianBlur(r.standard_normal((h,w)).astype(np.float32),(0,0),s); n+=k*q/q.std()
    return n/n.std()
def mix(o,k,col): return o*(1-k[...,None])+np.array(col,np.float32)/255*k[...,None]
def guest(A,x,y,k,mugside,seed):
    """A cheering guest, as in the innkeeper's story picture: a dark round-eyed shape with its tankard up."""
    d,h=(44,20,18),(236,140,72); s=mugside; u=T().scale(k).rot(-s*5).move(x,y)
    A.ribbon([(s*40,64),(s*78,30),(s*82,-44)],[30,25,20],d,u); A.ribbon([(-s*40,64),(-s*76,56),(-s*92,6)],[28,23,18],d,u)
    A.shape([(-62,190,1),(-54,70),(-30,36),(30,36),(54,70),(62,190,1)],d,u); A.shape([(-46,-8),(-34,-48),(0,-62),(34,-48),(46,-8),(34,30),(0,42),(-34,30)],d,u)
    for e in (-16,16): A.shape([(e-7,-14),(e,-25),(e+7,-14),(e,-3)],h,u)
    A.shape([(-13,6),(0,3),(13,6),(9,21),(0,26),(-9,21)],h,u)
    q=Art(A.w,A.h,*A.o); q.lw=1.5; cmug(q,u.pt((s*92,-72)),s*10,k*.62,handle=-s,dim=.72); A.over(q)
    A.shape([(s*82-13,-52),(s*82,-60),(s*82+13,-52),(s*82+11,-36),(s*82-11,-36)],d,u)
def bigmug(A):
    """The tankard at the front, cut by the frame."""
    cmug(A,(1010,1420),-13,3.5,handle=1,foam=False)
    r=np.random.default_rng(3); t=T().rot(-13).move(1010,1420); P=[]
    for i in range(46):
        u=r.uniform(-1,1); v=r.uniform(0,1); P.append((u*150*(1-.35*v),-150-v*190*(1-u*u*.7),r.uniform(26,58)*(1-.4*v)))
    A.shape([(-150,-140),(-160,-200),(-90,-260),(0,-290),(90,-260),(160,-200),(150,-140),(0,-120)],(240,196,96),t,LINE,2.4)
    for x,y,q in sorted(P,key=lambda p:p[1]):
        c=[(x+q*cos(a),y+q*sin(a)) for a in np.linspace(0,2*pi,12,endpoint=False)]; A.shape(c,(255,240,170),t,(232,178,82),1.0,[([(x-q,y+q*.25),(x+q*.3,y+q*.3),(x+q,y-q*.5),(x+q*1.2,y+q*1.2),(x-q,y+q*1.2)],(250,214,120))])
def story():
    W,H=1200,1560
    b=Image.open(HOTRES+'sglpic/sglpic_bg/SglPic_Bg_Lobby_Arena_PVP.png').convert('RGB').crop((118,0,672,720)).resize((W,H),Image.BICUBIC); b=np.asarray(b).astype(np.uint8)
    for _ in range(2): b=cv2.bilateralFilter(b,9,18,5)
    b=b.astype(np.float32)/255; b=np.clip(b+(b-cv2.GaussianBlur(b,(0,0),5))*1.6,0,1)                      # the room, crisper: the original is out of focus
    b=np.clip(b*1.55,0,1)**1.08
    y,x=np.mgrid[0:H,0:W].astype(np.float32)
    glow=np.exp(-(((x-660)/520)**2+((y-640)/560)**2)); b=b*(np.array((.50,.50,.62),np.float32)+glow[...,None]*np.array((.62,.62,.46),np.float32)); b=mix(b,(glow*.13),(255,206,130))
    # light rays from the lamps above
    for x0,w,a in ((250,150,.10),(560,230,.13),(940,170,.10)):
        c=x0+(y*.24); k=np.clip(1-np.abs(x-c)/(w*(.35+y/H)),0,1)**.8*np.clip(1-y/1200,0,1)*a; b=mix(b,k,(255,226,150))
    # Leah, cheering
    A=cast(); f=finish(A,1/.243*1.34,1.05*.42,.243); f=np.asarray(f).astype(np.float32)/255; bb=Image.fromarray((f[...,3]*255).astype(np.uint8)).getbbox(); f=f[bb[1]:bb[3],bb[0]:bb[2]]; fh,fw=f.shape[:2]
    X,Y=(W-fw)//2-6,1330-fh; L_=np.zeros((H,W,4),np.float32); L_[Y:Y+fh,X:X+fw]=f; k=L_[...,3]
    halo=cv2.GaussianBlur(cv2.dilate(k,np.ones((9,9))),(0,0),26); b=mix(b,halo*.42,(255,222,140)); sh=cv2.GaussianBlur(np.exp(-(((x-X-fw*.52)/250)**2+((y-1330)/30)**2)),(0,0),6); b=b*(1-.5*sh[...,None])
    c=L_[...,:3]; g=cv2.GaussianBlur(k,(0,0),16); rim=np.clip((g-np.roll(np.roll(g,26,0),-20,1))*1.7,0,1)*k; shade=np.clip((np.roll(np.roll(g,-30,0),24,1)*-1+g)*1.5,0,1)*k
    c=np.clip(c**1.22*1.04,0,1); c=c*(1-shade[...,None]*np.array((.22,.34,.34))); c=1-(1-c)*(1-rim[...,None]*np.array((.42,.30,.10))); b=b*(1-k[...,None])+c*k[...,None]
    # ale in the air, guests in front
    F=Art(W,H); F.lw=2.4
    M=(X+fw-86,Y+58)
    for a,l,w in ((-150,92,5),(-122,112,7),(-92,120,8),(-62,112,7),(-30,96,6),(4,86,5)):
        d=np.array((cos(radians(a)),sin(radians(a)))); m=np.array((-d[1],d[0])); c=np.array(M,float)
        F.shape([c+d*70+m*w*.6,c+d*l+m*w,c+d*(l+w),c+d*l-m*w,c+d*70-m*w*.6],GOLD,None,GOLDL,1.4)
    r=np.random.default_rng(12)
    for px,py,rr,a in ((M[0]+150,M[1]+50,13,120),(M[0]+126,M[1]-66,12,60),(M[0]-128,M[1]-64,12,-50),(M[0]+50,M[1]-158,13,20),(M[0]+120,M[1]+130,9,150),(M[0]-44,M[1]-170,10,-15)): cdrop(F,px,py,rr,a)
    b=b*(1-F.a[...,3:])+F.a[...,:3]
    G=Art(W,H); G.lw=1.6
    for a in ((40,1240,.95,1,1),(250,1330,1.1,1,3),(60,1450,1.35,1,2),(560,1500,1.2,1,4),(330,1530,1.4,-1,5)): guest(G,*a)
    G0=Art(W,H); G0.lw=2.6; bigmug(G0)
    gk=G.a[...,3]; gr=np.clip((gk-np.roll(cv2.GaussianBlur(gk,(0,0),3),9,0))*1.0,0,1); ga=G.a.copy(); ga[...,:3]=1-(1-ga[...,:3])*(1-gr[...,None]*np.array((.78,.46,.16))); b=b*(1-gk[...,None])+ga[...,:3]*gk[...,None] if False else b*(1-gk[...,None])+np.minimum(ga[...,:3],gk[...,None])
    mk=G0.a[...,3]; mg=np.clip((mk-np.roll(np.roll(cv2.GaussianBlur(mk,(0,0),9),16,0),14,1)),0,1); mc=G0.a.copy(); mc[...,:3]*=np.array((.92,.86,.86)); mc[...,:3]=np.minimum(1-(1-mc[...,:3])*(1-mg[...,None]*np.array((.5,.34,.1))),mk[...,None])
    b=mix(b,cv2.GaussianBlur(mk,(0,0),24)*.35,(40,18,16)); b=b*(1-mk[...,None])+mc[...,:3]
    for _ in range(64):                                                             # bubbles and sparks of light
        px,py,rr=r.uniform(20,W-20),r.uniform(60,H-160),r.uniform(3,13); d=np.hypot(x-px,y-py); k1=(1/(1+np.exp(np.clip((d-rr)/1.1,-50,50))))*r.uniform(.35,.8); b=mix(b,k1,(255,232,150)) if cv2.dilate(k,np.ones((25,25)))[int(py),int(px)]<.1 and mk[int(py),int(px)]<.1 else b
    n=paper(W,H); m=b.mean(-1,keepdims=True); b=b*(1+n[...,None]*.052*(1.25-m)); v=1-.42*np.clip(np.hypot((x-600)/900,(y-700)/1080)-.42,0,1); b=b*v[...,None]
    b=np.clip(b,0,1); l=(b@np.array((.3,.59,.11),np.float32))[...,None]; b=l+(b-l)*1.08
    o=cv2.resize(b.clip(0,1).astype(np.float32),(600,780),interpolation=cv2.INTER_AREA); im=Image.fromarray((o*255).astype(np.uint8)); return im
