"""Leah's three card pictures, state icon and story picture."""
from poses import *
import glob
HOTRES=L.R
LINE=(74,32,22); GOLD,GOLD2,GOLDL,GOLDH=(255,214,84),(246,176,48),(206,128,20),(255,244,168)
W1,W2,W3=(188,120,72),(156,92,54),(120,66,40); F1,F2,F3=(255,247,226),(240,220,186),(214,184,146); M1,M2,M3=(150,158,176),(112,120,146),(78,84,112)
Z=4; RW,RH=307,208                                                                 # the picture area of a card, drawn four times larger

def green():
    """The knotwork behind green cards: what the game's own green cards have in common."""
    s=[]
    for f in sorted(glob.glob(HOTRES+'sglpic/sglpic_card/SglPic_Card_H*C*.png')):
        im=Image.open(f).convert('RGB')
        if im.size==(512,256):
            a=np.asarray(im).astype(np.float32)[24:232,102:409]; q=np.median(np.concatenate([a[:10,:10].reshape(-1,3),a[-10:,-10:].reshape(-1,3)]),0)
            if abs(q-(12,114,78)).max()<24: s.append(a)
    s=np.stack(s); base,light=np.array((10,113,76),np.float32),np.array((36,128,95),np.float32); d=light-base; u=((s-base)@d)/(d@d); off=np.linalg.norm(s-(base+u[...,None]*d),axis=-1)
    u[(off>5)|(u<-.15)|(u>1.2)]=np.nan
    with np.errstate(all='ignore'):
        import warnings; warnings.simplefilter('ignore'); m=np.nanmedian(u,0); r=m[:,::-1]; m=np.where(np.isnan(m),r,m); m=np.where(np.isnan(m),m[::-1],m); m=np.nan_to_num(m,nan=0.)
    return base+m[...,None].clip(0,1)*d

def canvas():
    A=Art(RW*Z,RH*Z,RW*Z/2,RH*Z/2); A.lw=Z*.86; return A
def facets(A,arcs,line=(255,250,220),alpha=.62,w=1.15,only=None):
    """The cards' stained-glass arcs: the tone changes across big circles, with a thin line on each."""
    a=A.a; y,x=np.mgrid[0:A.h,0:A.w].astype(np.float32); k=a[...,3] if only is None else only
    for cx,cy,r,f in arcs:
        d=np.hypot(x-A.o[0]-cx,y-A.o[1]-cy)-r; m=(1/(1+np.exp(d/1.2)))*k; a[...,:3]*=(1+(f-1)*m)[...,None]
        l=np.clip(1-np.abs(d)/(w*Z*.6),0,1)*k*alpha; a[...,:3]=a[...,:3]*(1-l[...,None])+np.array(line)/255*l[...,None]
    np.minimum(a[...,:3],a[...,3:],out=a[...,:3])
def rim(A,col,w):
    """An outline of light round everything drawn so far."""
    q=int(w*Z); k=cv2.dilate(A.a[...,3],cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*q+1,2*q+1))); k=cv2.GaussianBlur(k,(0,0),Z*.4)
    B=Art(A.w,A.h); B.a=np.dstack([np.ones_like(k)*c/255*k for c in col]+[k]).astype(np.float32); A.under(B)
def finish_card(A,name,bg,glow=(196,232,96),strength=.75):
    k=A.a[...,3]; g=np.maximum(cv2.GaussianBlur(k,(0,0),9*Z)*.8,cv2.GaussianBlur(k,(0,0),3.5*Z)*.7).clip(0,1)*strength
    b=cv2.resize(bg,(RW*Z,RH*Z),interpolation=cv2.INTER_CUBIC)/255; b=b*(1-g[...,None]*.62)+np.array(glow)/255*g[...,None]*.62
    o=A.a[...,:3]+b*(1-A.a[...,3:]); o=cv2.resize(o.astype(np.float32),(RW,RH),interpolation=cv2.INTER_AREA)
    f=np.full((256,512,4),255,np.uint8); f[24:232,102:409,:3]=(o*255).clip(0,255); im=Image.fromarray(f); return im

def cmug(A,c,ang,k,handle=-1,foam=True,dim=1.0):
    t=T().scale(k*-handle,k).rot(ang).move(*c); q=lambda col:tuple(v*dim for v in col)
    A.shape([(-34,-26),(-58,-30),(-72,-12),(-70,18),(-55,34),(-33,30),(-34,17),(-49,18),(-56,6),(-57,-8),(-50,-17),(-35,-14)],q(W2),t,LINE,2.4,[([(-30,22),(-50,24),(-62,10),(-76,10),(-60,42),(-28,40)],q(W3))])
    A.shape([(-36,-42,1),(0,-37),(36,-42,1),(40,0),(43,42,1),(22,50),(0,52),(-22,50),(-43,42,1),(-40,0)],q(W1),t,LINE,2.6,[([(-50,-50),(-20,-44),(-24,56),(-50,54)],q(W2)),([(17,-44),(50,-50),(52,56),(24,56)],q(W2)),([(30,-44),(52,-50),(54,56),(38,56)],q(W3))])
    for x in (-19,0,19): A.stroke([(x*.94,-38),(x*1.04,0),(x*1.14,51)],LINE,1.5,t)
    for y,h in ((-31,12),(27,13)):
        f=lambda dy,X:[(x,y+dy+7*(1-(x/42)**2)) for x in X]; e=39.5 if y<0 else 43; X=np.linspace(-e,e,16)
        A.shape(np.array(f(0,X)+f(h,X[::-1])),q(M2),t,LINE,2.2,[([(-15,-70),(10,-70),(10,70),(-15,70)],q(M1)),([(23,-70),(60,-70),(60,70),(23,70)],q(M3))],raw=True)
    if foam:
        A.shape([(-40,-38),(-47,-50),(-39,-64),(-25,-64),(-16,-78),(4,-80),(15,-69),(30,-71),(43,-58),(42,-43),(31,-33),(18,-37),(6,-28),(-5,-32),(-9,-22),(-10,0),(-17,8),(-24,0),(-25,-24),(-32,-32)],q(F1),t,LINE,2.4,[([(-50,-46),(-24,-46),(-6,-42),(16,-50),(48,-56),(48,-24),(-50,-10)],q(F2)),([(20,-42),(46,-54),(48,-24),(20,-26)],q(F3)),([(-28,-22),(-21,-22),(-19,12),(-30,12)],q(F3))])
def splash(A,pts,hi,col=GOLD): A.shape(pts,col,None,GOLDL,2.0,[(h,GOLDH if i else GOLD2,.0) for i,h in enumerate(hi)])
def cdrop(A,x,y,r,ang=0): A.shape([(0,-r*1.6),(r*.8,0),(0,r),(-r*.8,0)],GOLD,T().rot(ang).move(x,y),GOLDL,1.6,[([(-r*.5,-r*.4),(-r*.05,-r*.7),(-r*.1,r*.3),(-r*.5,r*.3)],GOLDH)])
def spark(A,x,y,r,col=GOLDH): A.shape([(0,-r,1),(r*.18,-r*.18),(r*.62,0,1),(r*.18,r*.18),(0,r,1),(-r*.18,r*.18),(-r*.62,0,1),(-r*.18,-r*.18)],col,T().move(x,y),GOLDL,1.5)
S=lambda *p:[(x*Z,y*Z)+tuple(r) for x,y,*r in p]

def card1(bg):
    """House Ale: the full tankard, ale leaping out of it."""
    A=canvas()
    splash(A,S((-20,-20),(4,-52),(22,-78),(56,-94),(96,-86),(118,-58),(112,-26),(90,-8),(66,-12),(58,-28),(70,-40),(86,-38),(90,-52),(76,-62),(60,-54),(52,-36),(56,-14),(44,10),(10,14)),
           [S((30,-20),(48,-50),(66,-70),(90,-64),(100,-46),(92,-24),(74,-16),(60,-24),(70,6),(130,0),(130,-80),(96,-74),(66,-80),(40,-60),(16,-20)),S((26,-66),(56,-86),(88,-80),(70,-79),(46,-66),(28,-44))])
    for p in (S((14,-46),(34,-70),(64,-86)),S((104,-66),(112,-46),(100,-22))): A.stroke(p,(255,252,226),1.6,None,(0,0))
    B=canvas(); cmug(B,(-20*Z,24*Z),-11,1.22*Z); facets(B,[(-120*Z,-60*Z,132*Z,1.1),(50*Z,110*Z,96*Z,.88),(-170*Z,90*Z,120*Z,.94)]); rim(B,(255,232,120),2.0); A.over(B)
    for x,y,r,a in ((104,16,6.5,160),(78,20,4.5,190),(134,-84,5,40),(-88,-60,5,-20),(-110,-34,3.6,-40),(128,0,3.4,150)): cdrop(A,x*Z,y*Z,r*Z,a)
    for x,y,r in ((-116,52,8),(98,62,11),(-60,-88,7)): spark(A,x*Z,y*Z,r*Z)
    return finish_card(A,'C1',bg)
def card2(bg):
    """Tray Bash: the serving tray at the moment it lands."""
    A=canvas()
    # swing of the tray: tapering crescents behind it
    for (x0,y0,rx,ry,a0,a1,w,c) in ((-10,34,132,104,188,292,22,GOLD),(-10,40,108,84,192,284,12,GOLDH),(-8,30,152,124,200,276,6,GOLD2)):
        u=np.radians(np.linspace(a0,a1,60)); k=np.sin(np.linspace(0,1,60)**1.7*pi/1.0*.5)**1.0*w/2; o=np.stack([x0+(rx+k)*np.cos(u),y0+(ry+k)*np.sin(u)],1); i=np.stack([x0+(rx-k)*np.cos(u),y0+(ry-k)*np.sin(u)],1)
        A.shape(np.concatenate([o,i[::-1]])*Z,c,None,GOLDL,1.6,raw=True)
    # impact star
    n=11; rng=np.random.default_rng(4); p=[]
    for i in range(n*2): u=2*pi*i/(n*2)-.2; r=(74+rng.uniform(-10,12)) if i%2==0 else 40; p.append((62*Z+r*cos(u)*Z,-14*Z+r*sin(u)*Z*.92,1))
    A.shape(p,GOLD,None,GOLDL,2.4,[([(62*Z+(x-62*Z)*.62,-14*Z+(y+14*Z)*.62,1) for x,y,_ in p],GOLDH)])
    B=canvas(); t=T().rot(24).move(16*Z,6*Z); e=lambda k,dx=0,m=1.:[(dx*Z+40*k*m*Z*cos(u),82*k*Z*sin(u)) for u in np.linspace(0,2*pi,72,endpoint=False)]
    B.shape(np.array(e(1,-9)),W3,t,LINE,2.6,raw=True); B.shape(np.array(e(1)),(232,176,84),t,LINE,2.6,[(np.array(e(1,14)),(196,132,56),0,True)],raw=True)
    k=B.shape(np.array(e(.84)),W2,t,LINE,2.0,[(np.array(e(.84,7)),W1,0,True)],raw=True)
    for x in (-20,-7,6,19): B.stroke([(x*Z,-72*Z),((x+1.5)*Z,0),(x*Z,72*Z)],W3,1.6,t,(1,1),k)
    B.shape(np.array([(8*Z*cos(u)*1.6,16*Z*sin(u)*1.6) for u in np.linspace(0,2*pi,40)]),(232,176,84),t,LINE,1.8,raw=True)
    B.shape([(0,-13*Z),(5*Z,-3*Z),(4*Z,9*Z),(0,14*Z),(-4*Z,9*Z),(-5*Z,-3*Z)],W2,t,LINE,1.4)
    facets(B,[(-90*Z,-90*Z,130*Z,1.1),(110*Z,60*Z,110*Z,.88)]); rim(B,(255,240,150),2.0); A.over(B)
    for x,y,r,a in ((-96,66,5,120),(-70,86,4,100)): cdrop(A,x*Z,y*Z,r*Z,a)
    for x,y,r in ((128,60,9),(-124,-66,8),(112,-84,7)): spark(A,x*Z,y*Z,r*Z)
    return finish_card(A,'C2',bg)
def card3(bg):
    """Round on the House: three tankards meet."""
    A=canvas()
    for a,l,w in ((-90,92,6),(-116,84,5),(-64,84,5),(-142,88,5),(-38,88,5),(-166,104,4),(-14,104,4)):
        u=radians(a); d=np.array((cos(u),sin(u))); n=np.array((-d[1],d[0])); c=np.array((0,-4.)); P=[c+d*34+n*w*.9,c+d*l*.8+n*w*.42,c+d*l,c+d*l*.8-n*w*.42,c+d*34-n*w*.9]
        A.shape([(x*Z,y*Z) for x,y in P],GOLD,None,GOLDL,1.8); 
        if w>4: e=c+d*(l+11); A.shape([((e[0]+4.4*cos(v))*Z,(e[1]+4.4*sin(v))*Z) for v in np.linspace(0,2*pi,10,endpoint=False)],GOLD,None,GOLDL,1.6)
    splash(A,S((-40,-6),(-42,-34),(-27,-32),(-16,-58),(-4,-38),(10,-66),(20,-36),(34,-46),(42,-10),(0,10)),[S((-46,0),(-12,-26),(46,-8),(40,14),(-40,14)),S((-18,-32),(-14,-46),(-4,-32),(9,-52),(14,-26),(-12,-20))])
    B=canvas(); cmug(B,(0,26*Z),0,.86*Z,dim=.9); C1=canvas(); cmug(C1,(-55*Z,38*Z),19,.98*Z,handle=-1); C2=canvas(); cmug(C2,(55*Z,38*Z),-19,.98*Z,handle=1)
    for q in (C1,C2): B.over(q)
    facets(B,[(-110*Z,-60*Z,124*Z,1.1),(110*Z,120*Z,118*Z,.88)]); rim(B,(255,232,120),2.2); A.over(B)
    for x,y,r in ((-128,-70,8),(130,-66,8)): spark(A,x*Z,y*Z,r*Z)
    return finish_card(A,'C3',bg)
def icon():
    """The state icon: a golden tankard glyph with a thick black line, 128 px, like the game's own state icons."""
    n=512; A=Art(n,n,n/2,n/2); K=(255,255,255); B=(0,0,0)
    def pic(only_line=False):
        A.shape([(-104,-40),(-176,-56),(-206,-6),(-200,66),(-160,112),(-100,104),(-104,60),(-142,62),(-158,36),(-158,0),(-144,-14),(-104,0)],K,None,B,26)
        A.shape([(-112,-70,1),(112,-70,1),(126,150,1),(60,166),(-60,166),(-126,150,1)],K,None,B,26)
        for x in (-42,42): A.stroke([(x*.94,-20),(x*1.08,120)],B,20)
    pic(); m=A.a.copy(); y=np.mgrid[0:n,0:n][0].astype(np.float32); u=((y-150)/290).clip(0,1)[...,None]; g=np.array((255,224,112))*(1-u)+np.array((190,112,28))*u; m[...,:3]*=g/255
    F=Art(n,n,n/2,n/2); F.shape([(-122,-60),(-150,-96),(-122,-140),(-76,-140),(-44,-184),(20,-186),(56,-152),(108,-154),(146,-112),(128,-62),(84,-44),(36,-56),(4,-30),(-30,-44),(-46,30),(-78,34),(-90,-36)],K,None,B,26); f=F.a; v=((y-70)/160).clip(0,1)[...,None]; f[...,:3]*=(np.array((255,255,255))*(1-v)+np.array((226,206,170))*v)/255
    a=f+m*(1-f[...,3:]); k=cv2.GaussianBlur(a[...,3],(0,0),9); s=np.roll(np.roll(k,8,0),4,1)*.55; o=np.zeros_like(a); o[...,3]=s; a=a+o*(1-a[...,3:])
    a=cv2.warpAffine(a,np.float32([[.94,0,28],[0,.94,20]]),(n,n)); a=cv2.resize(a,(128,128),interpolation=cv2.INTER_AREA); return Image.fromarray((np.dstack([a[...,:3]/np.maximum(a[...,3:],1e-4),a[...,3:]]).clip(0,1)*255).astype(np.uint8))

# ---- pieces of her skill effects -----------------------------------------------------------------------------------------------------
def _square(draw,n=512,lw=4.0):
    A=Art(n,n,n/2,n/2); A.lw=lw; draw(A); return Image.fromarray(A.image())
def fx_mug(): return _square(lambda A: cmug(A,(26,44),-8,3.3))
def fx_bubble():
    """A fleck of foam: a few bubbles of different size sticking together."""
    def draw(A):
        for x,y,r in ((62,-88,60),(-44,34,112),(92,30,44),(118,-34,20)):
            c=[(x+r*cos(u),y+r*sin(u)) for u in np.linspace(0,2*pi,16,endpoint=False)]
            A.shape(c,(255,250,234),None,(196,146,78),2.6,[([(x-r*1.1,y+r*.35),(x+r*.2,y+r*.55),(x+r*1.1,y-r*.5),(x+r*1.3,y+r*1.3),(x-r*1.1,y+r*1.3)],(242,214,156))])
            A.shape([(x-r*.6,y-r*.36),(x-r*.34,y-r*.68),(x-r*.18,y-r*.56),(x-r*.46,y-r*.24)],(255,255,255))
    return _square(draw)
def fx_column(im):
    """The light over the team: soft at its long sides (the original's bright rims show as hard edges in gold)."""
    a=np.array(im.convert('RGBA')).astype(np.float32); h=a.shape[0]; ys=np.where(a[...,3].max(1)>8)[0]; k=np.abs((np.arange(h)-(ys[0]+ys[-1])/2)/((ys[-1]-ys[0])/2))
    a[...,3]=np.median(a[ys[0]+3:ys[-1]-2,:,3],0)[None]*(np.cos(np.clip(k,0,1)*pi/2)**1.5)[:,None]; a[...,:3]=255
    return Image.fromarray(a.clip(0,255).astype(np.uint8))
def fx_drop(): return _square(lambda A: A.shape([(0,-210,1),(104,20),(78,128),(0,164),(-78,128),(-104,20)],GOLD,None,GOLDL,2.6,[([(20,-190),(140,20),(100,150),(-20,190),(40,60)],GOLD2),([(-64,20),(-36,-30),(-24,40),(-44,86)],GOLDH)]))
def fx_comet():
    """A flung gulp of ale, head to the left."""
    return _square(lambda A: A.shape([(-150,-10),(-110,-74),(-40,-84),(60,-44),(230,18,1),(90,38),(-10,66),(-90,72),(-144,40)],GOLD,None,GOLDL,2.4,[([(-160,20),(-40,30),(230,14),(60,90),(-160,100)],GOLD2),([(-128,-12),(-96,-52),(-40,-60),(20,-38),(-60,-30),(-110,8)],GOLDH)]))
def fx_burst(n=512):
    """A round of golden light with rays, for the floor under a cheer."""
    y,x=np.mgrid[0:n,0:n].astype(np.float32)-n/2; r=np.hypot(x,y)/(n/2); a=np.arctan2(y,x); q=np.random.default_rng(58); w=np.zeros_like(r)
    for _ in range(26): c,s,l=q.uniform(-pi,pi),q.uniform(.03,.09),q.uniform(.55,1); d=np.abs((a-c+pi)%(2*pi)-pi); w=np.maximum(w,np.exp(-(d/s)**2)*np.clip(1-r/l,0,1)**.7)
    k=np.clip(np.exp(-(r/.42)**2)*.9+w*.8,0,1)*np.clip((1-r)/.1,0,1); hot=np.clip(1-r/.5,0,1)[...,None]
    return Image.fromarray(np.dstack([np.array((255,214,110))*(1-hot)+np.array((255,250,226))*hot,k*255]).astype(np.uint8))
