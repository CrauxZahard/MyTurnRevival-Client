"""Leah's parts: drawn ones (limbs, sleeves, hands, hair, tray, mug) and the ones cut from her portrait."""
from ink import *; import source as L
SKIN,SKIN2,SKIN3,SKINL=(255,226,206),(249,196,164),(236,166,134),(150,88,66)
CLOTH,CLOTH2,CLOTH3,CLOTHL=(253,248,243),(228,208,202),(202,176,168),(142,106,98)
PINK,PINK2,PINK3,PINKL=(246,160,176),(228,126,146),(204,98,122),(140,62,84)
HAIR,HAIR2,HAIR3,HAIRL=(250,212,132),(234,180,92),(206,142,62),(142,86,38)
WOOD,WOOD2,WOOD3,WOODL=(150,94,62),(118,68,46),(84,46,34),(56,30,26)
BRASS,BRASS2,BRASS3=(226,178,92),(184,128,62),(128,82,44)
IRON,IRON2,IRON3=(132,146,168),(92,104,126),(58,66,86)
FOAM,FOAM2,FOAML=(255,254,246),(233,226,198),(158,140,110)
ALE,ALE2,ALEL=(250,196,76),(226,150,44),(150,88,30)

def leg(A,hip,knee,ankle,bend=1,back=False,sock=.52,thick=1.13):
    """hip -> knee -> ankle; the sock starts at `sock` of the shin. bend: side the calf bulges to (1 = left of the way down)."""
    h,k,a=[np.array(p,float) for p in (hip,knee,ankle)]; f=thick
    base,shade=(SKIN2,SKIN3) if back else (SKIN,SKIN2)
    d1=(k-h)/np.linalg.norm(k-h); n1=np.array((-d1[1],d1[0])); d2=(a-k)/np.linalg.norm(a-k); n2=np.array((-d2[1],d2[0])); l1=np.linalg.norm(k-h); l2=np.linalg.norm(a-k)
    m=(n1+n2)/2; m/=np.linalg.norm(m)
    def side(s):                                                # s=+1: the side n points to
        c=1.25 if s*bend>0 else .9
        return [h+n1*s*31*f, h+d1*l1*.45+n1*s*28*f, k-d1*l1*.12+n1*s*(21 if s*bend<0 else 19)*f, k+m*s*(19.5 if s*bend<0 else 16)*f, k+d2*l2*.28+n2*s*19*c*f, k+d2*l2*.55+n2*s*16*c*f, k+d2*l2*.85+n2*s*11.5*f, a+n2*s*11*f]
    out=side(1)+side(-1)[::-1]
    sh=[]
    dark=[h+n1*31*f,h+d1*l1*.45+n1*28*f,k+m*18*f,k+d2*l2*.28+n2*22*f,k+d2*l2*.6+n2*20*f,a+n2*13*f,a+n2*3*f,k+d2*l2*.5+n2*4*f,k+d2*l2*.12+n2*7*f,k+m*9*f,h+d1*l1*.5+n1*14*f,h+n1*8*f]
    A.shape(out,base,line=SKINL,w=2.6,shades=[(dark,shade,.8),([h+n1*36*f-d1*4,h-n1*36*f-d1*4,h-n1*34*f+d1*30,h+n1*2+d1*38,h+n1*34*f+d1*30],shade,2)])
    if not back: A.shape([k-m*2*f+d1*-9,k-m*12*f-d1*4,k-m*12*f+d2*8,k-m*3*f+d2*12],(255,206,196),shades=())
    s0=k+d2*l2*sock
    sockp=[s0+n2*16.6*(1.12 if bend>0 else .92)*f,s0+d2*(l2*(1-sock))*.55+n2*13*f,a+n2*11.6*f+d2*4,a-n2*11.6*f+d2*4,s0+d2*(l2*(1-sock))*.55-n2*13*f,s0-n2*16.6*(1.12 if bend<0 else .92)*f,s0+d2*4]
    A.shape(sockp,CLOTH2 if back else CLOTH,line=CLOTHL,w=2.4,shades=[([s0+n2*20*f,a+n2*14*f+d2*6,a+n2*3*f+d2*6,s0+n2*6*f],CLOTH3 if back else CLOTH2,.6)])

_c=L.charl(); 
SHOE_F=cut(_c,[(396,886),(404,884),(424,900),(446,902),(470,898),(476,906),(462,936),(456,956),(452,968),(450,1000),(446,1024),(402,1024),(398,1000),(402,960),(396,955),(406,942),(398,920)],soft=.6)
SHOE_S=cut(_c,[(468,920),(482,918),(500,934),(522,934),(528,926),(532,944),(530,952),(552,974),(566,988),(574,1000),(574,1022),(520,1026),(504,1012),(486,1002),(482,975),(476,968),(470,944)],soft=.6)
def solid(im):
    """Only the biggest connected part of a cut piece."""
    m=(im[...,3]>90).astype(np.uint8); m=cv2.morphologyEx(m,cv2.MORPH_OPEN,np.ones((5,5),np.uint8)); n,l,st,_=cv2.connectedComponentsWithStats(m,connectivity=4)
    k=1+int(np.argmax(st[1:,4])); keep=cv2.dilate((l==k).astype(np.uint8),np.ones((3,3),np.uint8)); im=im.copy(); im[...,3]=im[...,3]*keep; return im
SHOE_F,SHOE_S=solid(SHOE_F),solid(SHOE_S)
def shoe(A,ankle,ang=0,front=False,flip=False,k=1.0,dark=0):
    im,p=(SHOE_F,(436,908)) if front else (SHOE_S,(508,934))
    im=im.copy()
    if dark: im[...,:3]=(im[...,:3]*np.array((1-dark,1-dark*1.25,1-dark*1.1))).clip(0,255).astype(np.uint8)
    t=T().move(-p[0],-p[1]).scale(-k if flip else k,k).rot(ang).move(*ankle); A.piece(im,t)

def fist(A,wrist,ang,flip=False,k=1.0,back=False):
    """A closed hand round a handle that runs across it. Frame: wrist at 0, fingers to +x; the handle passes at x = 24."""
    t=T().scale(k,-k if flip else k).rot(ang).move(*wrist); b,s=(SKIN2,SKIN3) if back else (SKIN,SKIN2)
    A.shape([(-6,-11),(8,-15),(24,-19),(37,-15),(41,-3),(39,10),(30,18),(12,16),(-6,11)],b,t,SKINL,2.4,[([(-8,4),(14,8),(30,8),(42,2),(42,22),(-8,20)],s,.6)])
    for y in (-8,0,8): A.stroke([(22,y-1),(31,y-2),(39,y)],SKINL,1.6,t,(0,1))
    A.shape([(4,-13),(15,-20),(28,-20),(31,-14),(24,-9),(12,-7)],b,t,SKINL,2.0)
def palm(A,wrist,ang,flip=False,k=1.0,back=False,spread=1.0):
    """An open hand, fingers to +x, thumb up (-y)."""
    t=T().scale(k,-k if flip else k).rot(ang).move(*wrist); b,s=(SKIN2,SKIN3) if back else (SKIN,SKIN2)
    fingers=[(15,-7,-20,25),(18,-2,-7,29),(17,4,6,27),(13,9,20,22)]
    for x,y,a,l in fingers[::-1]:
        q=T().rot(a*spread).move(x,y).then(t); A.ribbon([(-4,0),(l*.5,-1),(l,0)],[9.5,8.6,5.4],b,q,SKINL,2.0,[(.1,1,s)])
    A.shape([(-6,-10),(6,-13),(20,-12),(25,0),(21,13),(8,14),(-6,10)],b,t,None,0,[([(-8,3),(10,6),(22,8),(20,18),(-8,16)],s,.6)])
    A.stroke([(-6,-10),(6,-13),(13,-13)],SKINL,2.0,t); A.stroke([(-6,10),(8,14),(16,13.5)],SKINL,2.0,t)
    A.ribbon([(4,-8),(12,-18),(21,-24)],[11,9.5,6],b,t,SKINL,2.0,[(.2,1,s)]); A.shape([(0,-9),(8,-11),(14,-8),(8,-2),(0,-3)],b,t)

def forearm(A,E,W,back=False,cuff=True,k=1.17):
    b,s=(SKIN2,SKIN3) if back else (SKIN,SKIN2); E,W=np.array(E,float),np.array(W,float); t=bone(E,W); l=np.linalg.norm(W-E)
    A.shape([(-6,-13*k),(l*.3,-14.5*k),(l*.75,-11*k),(l+2,-9.5*k),(l+2,9.5*k),(l*.75,11*k),(l*.3,14.5*k),(-6,13*k)],b,t,SKINL,2.4,[([(-10,3),(l*.4,5),(l+4,3),(l+4,18),(-10,20)],s,.7)])
    if cuff:
        c,c2=(CLOTH2,CLOTH3) if back else (CLOTH,CLOTH2)
        A.shape([(l-20,-14*k,1),(l-10,-15.5*k),(l+3,-18*k,1),(l+5,0),(l+3,18*k,1),(l-10,15.5*k),(l-20,14*k,1),(l-22,0)],c,t,CLOTHL,2.4,[([(l-26,4),(l+10,4),(l+10,22),(l-26,22)],c2,.6)])
        A.stroke([(l-1.5,-16*k),(l+.5,0),(l-1.5,16*k)],PINK2,3.4,t)
def puff(A,S,E,back=False,k=1.0):
    """Upper arm S->E: skin, then the puffed sleeve with its ribbon, frill at the elbow."""
    b,s=(SKIN2,SKIN3) if back else (SKIN,SKIN2); c,c2,c3=(CLOTH2,CLOTH3,(180,152,146)) if back else (CLOTH,CLOTH2,CLOTH3)
    S,E=np.array(S,float),np.array(E,float); t=bone(S,E); l=np.linalg.norm(E-S)
    A.shape([(-4,-16*k),(l*.5,-14*k),(l*.5,14*k),(-4,16*k)],b,t,SKINL,2.4,[([(-6,2),(l*.6,2),(l*.6,20),(-6,20)],s,.8)])
    # frill at the elbow, then the puff over it
    A.shape([(l*.86,-15*k),(l*1.02,-22*k,1),(l*1.06,-11*k),(l*1.02,-5*k,1),(l*1.08,3*k),(l*1.02,9*k,1),(l*1.05,17*k),(l*.99,23*k,1),(l*.86,15*k)],c,t,CLOTHL,2.2,[([(l*.8,2),(l*1.1,2),(l*1.1,28),(l*.8,28)],c2,.6)])
    A.shape([(l*.24,-15*k),(l*.40,-29*k),(l*.62,-33*k),(l*.84,-25*k),(l*.93,-12*k),(l*.94,12*k),(l*.84,25*k),(l*.62,33*k),(l*.40,29*k),(l*.24,15*k)],c,t,CLOTHL,2.6,
            [([(l*.2,6*k),(l*.5,14*k),(l*.75,8*k),(l*.97,0),(l*.97,40*k),(l*.2,40*k)],c2,1.0),([(l*.8,-4*k),(l*.96,-14*k),(l*.96,20*k),(l*.8,14*k)],c2,1.0),([(l*.3,24*k),(l*.6,25*k),(l*.86,16*k),(l*.86,40*k),(l*.3,40*k)],c3,1.0)])
    A.stroke([(l*.36,-14*k),(l*.5,-16*k),(l*.62,-13*k)],c3,1.8,t,(0,0)); A.stroke([(l*.72,-8*k),(l*.84,-9*k),(l*.92,-6*k)],c3,1.8,t,(0,.6)); A.stroke([(l*.70,8*k),(l*.83,7*k),(l*.92,4*k)],c3,1.8,t,(0,.6))
    A.shape([(l*.19,-18*k,1),(l*.27,-18*k,1),(l*.29,0),(l*.27,18*k,1),(l*.19,18*k,1),(l*.21,0)],PINK2 if not back else PINK3,t,PINKL,2.0)
def bow(A,t,k=1.0):
    for s in (1,-1):
        A.ribbon([(0,0),(5*s,12),(9*s,27)],[5,7,9],PINK2,T().scale(k).then(t),PINKL,1.8)
        A.shape([(0,-2),(9*s,-11),(20*s,-12),(21*s,-2),(17*s,5),(7*s,3)],PINK,T().scale(k).then(t),PINKL,1.8,[([(0,0),(10*s,-2),(21*s,0),(18*s,8),(4*s,6)],PINK2,.4)])
    A.shape([(-4,-5),(4,-5),(5,4),(-5,4)],PINK2,T().scale(k).then(t),PINKL,1.8)

def lock(A,spine,width,t=None,light=True,dark=False):
    b,s=(HAIR2,HAIR3) if dark else (HAIR,HAIR2)
    m=A.ribbon(spine,width,b,t,HAIRL,2.2,[(.25,1,s,.4)]+([(-.62,-.3,(255,234,176),.8)] if light and not dark else []))

def strands(A,spine,offs,t):
    """Thin dark strand lines that follow a lock."""
    for (dx,dy),a in offs: 
        n=len(spine); A.stroke([(x+dx*(1-i/n*a),y+dy*(1-i/n*a)) for i,(x,y) in enumerate(spine)][:],HAIR3,1.9,t,(.2,0))
def tray(A,c,rx,ry,ang,under=False,thick=9):
    """A round wooden tray seen at a slant."""
    t=T().rot(ang).move(*c); e=lambda kx,ky,dy=0,n=48,a0=0,a1=2*pi:[(rx*kx*cos(u),ry*ky*sin(u)+dy) for u in np.linspace(a0,a1,n,endpoint=a1-a0<6)]
    A.shape(np.array(e(1,1,thick)),BRASS3,t,WOODL,2.8,raw=True)
    A.shape(np.array(e(1,1)),BRASS,t,WOODL,2.6,[([(-rx*1.2,ry*.1),(rx*1.2,-ry*.25),(rx*1.2,ry*1.2),(-rx*1.2,ry*1.2)],BRASS2,1.)],raw=True)
    A.shape(np.array(e(.86,.82,1)),WOOD2 if not under else WOOD,t,WOOD3,2.4,[(np.array(e(.86,.82,ry*.22)),(134,80,54) if not under else (166,108,72),1.0,True)],raw=True)
    k=A.shape(np.array(e(.8,.75,1)),(134,80,54) if not under else (160,102,68),t,None,0,raw=True)
    for y in (-.42,-.12,.2,.5): A.stroke([(-rx*.7,ry*y),(-rx*.2,ry*(y+.06)),(rx*.3,ry*(y-.03)),(rx*.7,ry*(y+.03))],WOOD2 if not under else WOOD2,1.8,t,(0,0),k)
    A.stroke([(rx*.93*cos(u),ry*.9*sin(u)) for u in np.linspace(pi*1.08,pi*1.6,9)],(255,236,176),3.0,t,(0,0))

def mug(A,c,ang,k=1.0,foam=True,drip=True,handle=-1,back=False):
    """A tankard; c = middle of its body. The handle is on the side `handle` (-1 left)."""
    t=T().scale(k*-handle,k).rot(ang).move(*c)
    A.shape([(-30,-24),(-52,-26),(-60,-10),(-58,14),(-48,26),(-29,24),(-29,13),(-42,13),(-47,4),(-47,-9),(-42,-15),(-30,-14)],WOOD2,t,WOODL,2.6,[([(-30,18),(-48,18),(-56,8),(-62,16),(-48,30),(-28,28)],WOOD3,.6)])
    body=[(-33,-36,1),(0,-32),(33,-36,1),(37,0),(39,34,1),(20,41),(0,43),(-20,41),(-39,34,1),(-37,0)]
    m=A.shape(body,WOOD,t,WOODL,2.8,[([(-40,-40),(-20,-34),(-24,44),(-44,40)],WOOD2,.6),([(16,-36),(40,-40),(44,40),(22,44)],WOOD2,.6),([(28,-36),(44,-38),(48,40),(34,42)],WOOD3,.6)])
    for x in (-20,-4,14): A.stroke([(x*.92,-34),(x*1.02,0),(x*1.1,42)],WOOD3,2.0,t,(1,1),m)
    for y,h in ((-30,11),(24,12)):
        f=lambda dy,q:[(x,y+dy+6*(1-(x/38)**2)) for x in q]
        X=np.linspace(-37.5 if y<0 else -40,37.5 if y<0 else 40,16); p=np.array(f(0,X)+f(h,X[::-1]))
        A.shape(p,IRON2,t,WOODL,2.4,[([(-14,-60),(8,-60),(8,60),(-14,60)],IRON,1.0),([(20,-60),(50,-60),(50,60),(20,60)],IRON3,1.0)],raw=True)
    if foam:
        pts=[(-37,-33),(-42,-44),(-34,-55),(-22,-56),(-14,-66),(4,-68),(14,-60),(27,-61),(38,-50),(38,-38),(28,-29),(16,-32),(4,-24),(-8,-30)]
        if drip: pts=pts[:-1]+[(-6,-29),(-10,-22),(-11,4),(-17,10),(-23,4),(-24,-22),(-30,-29)]
        A.shape(pts,FOAM,t,FOAML,2.4,[([(-44,-38),(-22,-38),(-4,-36),(16,-42),(42,-46),(42,-22),(-44,-18)],FOAM2,1.2),([(-26,-20),(-20,-20),(-18,12),(-28,12)],FOAM2,.6)])
        for x,y,r in ((-22,-46,2.6),(2,-56,3),(18,-48,2.4),(-6,-43,2)): A.shape([(x-r,y),(x,y-r),(x+r,y),(x,y+r)],FOAM2,t)
