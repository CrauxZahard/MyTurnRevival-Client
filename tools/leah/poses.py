"""Leah's four battle poses, put together from the parts, and their finish for the game."""
from body import *
W,H,OX,OY=1500,1300,250,200
K=1.235; NECK=(508,346); WAIST=(514,505)
ARMS=cut(C,[(402,436),(412,428),(410,411),(424,403),(440,408),(466,410),(470,440),(472,464),(500,467),(530,473),(546,463),(572,459),(566,440),(566,418),(578,406),(580,396),(600,385),(630,374),(650,370),(674,379),(673,395),(685,434),(715,433),(723,440),(719,452),(692,466),(668,478),(645,492),(620,493),(614,506),(590,513),(576,500),(560,500),(530,505),(524,516),(511,528),(496,519),(489,504),(440,503),(420,506),(411,500),(424,482),(404,462)],soft=.6,smooth=False)
ARMS=punch(flat(ARMS))
def hair(A,locks,t):
    for spine,width,dark in locks: lock(A,spine,width,t,dark=dark)
def sash(A,pts,t,back=False):
    for p,q in pts: A.shape(p,CLOTH2 if back else CLOTH,t,CLOTHL,2.6,[(q,CLOTH3 if back else CLOTH2,1.)])
def splash(A,shapes,t=None,ale=True):
    for p,hi in shapes: A.shape(p,ALE if ale else FOAM,t,ALEL if ale else FOAML,2.4,[(hi,(255,232,150) if ale else (255,255,255),.6)] if hi else ())
def drop(A,x,y,r,ang=0,ale=True):
    A.shape([(0,-r*1.7,1),(r*.95,.1*r),(0,r),(-r*.95,.1*r)],ALE if ale else FOAM,T().rot(ang).move(x,y),ALEL if ale else FOAML,2.2,[([(-r*.5,-r*.3),(-r*.1,-r*.4),(-r*.2,r*.4),(-r*.6,r*.3)],(255,238,170) if ale else (255,255,255))])
def waist(A,t):
    """The apron's band over the join of bodice and skirt."""
    A.shape([(462,494),(488,501),(514,503),(540,501),(563,494),(566,510),(541,518),(514,520),(487,518),(460,510)],CLOTH,t,CLOTHL,2.4,[([(455,506),(514,514),(570,506),(570,530),(455,530)],CLOTH2,1.)])
def headpiece(A,n,tu,ang,dx=0,dy=0):
    t=T().scale(K,at=NECK).rot(ang,NECK).move(dx,dy).then(tu); A.piece(punch(head(n)),t); return t
def ht(tu,ang,dx=0,dy=0): return T().scale(K,at=NECK).rot(ang,NECK).move(dx,dy).then(tu)

def mugs(A):
    """Two tankards over the portrait's: those are so dark that they become one black block at the game's size."""
    mug(A,(672,405),-9,.84,handle=1,drip=False); mug(A,(617,419),-9,.98,handle=-1)

def idle():
    A=Art(W,H,OX,OY); tu=T(); th=ht(tu,-2)
    hair(A,[([(456,250),(404,262),(368,306),(350,366),(330,398)],[30,44,36,18,1],1),([(452,264),(420,300),(414,358),(432,412),(424,446)],[34,46,36,18,1],1),([(452,254),(406,272),(376,326),(376,386),(396,438)],[38,66,58,34,2],0)],th); strands(A,[(440,262),(404,282),(382,330),(382,386),(394,426)],[((8,8),.6),((-10,-8),.6)],th)
    sash(A,[([(452,494),(410,506),(366,530),(326,566,1),(384,560,1),(386,592,1),(420,548),(458,516)],[(452,514),(420,524),(384,562),(386,600),(430,560)])],tu)
    leg(A,(546,640),(552,742),(524,862),bend=1,back=False); shoe(A,(524,858),0,k=.96)
    leg(A,(488,640),(498,738),(446,848),bend=1); shoe(A,(446,846),4,front=True,k=.96)
    A.piece(SKIRTIM); torso(A,tu); waist(A,T()); A.piece(RUF_LB,tu); A.piece(RUF_L,tu); A.piece(RUF_R,tu); A.piece(ARMS,tu)
    mugs(A)
    headpiece(A,'Idle',tu,-2); return A

def atk():
    """Tray bash: a long step forward, the tray swung flat out in front of her."""
    A=Art(W,H,OX,OY); tu=T().rot(17,WAIST); th=ht(tu,-12)
    hair(A,[([(450,250),(396,236),(344,244),(296,222)],[26,38,26,1],1),([(450,272),(404,302),(352,318),(300,356)],[30,42,30,1],1),([(450,258),(392,264),(332,284),(256,280)],[36,64,48,2],0)],th); strands(A,[(436,260),(392,266),(334,284),(280,284)],[((0,10),.7),((0,-12),.7)],th)
    sash(A,[([(462,490),(410,478),(356,486),(296,470,1),(326,508,1),(290,536,1),(364,530),(416,522),(462,512)],[(462,506),(410,502),(330,508),(286,544),(420,534)])],T())
    # far arm thrown back for balance
    leg(A,(480,634),(420,724),(318,800),bend=-1,back=True); shoe(A,(318,800),34,k=.96,dark=.1)
    leg(A,(556,630),(648,706),(640,836),bend=1); shoe(A,(640,834),0,k=.96)
    sk=warp(SKIRTIM,lambda x,y:(x+np.clip((y-505)/185,0,1.3)**1.4*62,y+np.clip((470-x)/150,0,1)*np.clip((y-505)/185,0,1.2)*46-np.clip((x-540)/150,0,1)*np.clip((y-505)/185,0,1.2)*8))
    A.piece(sk,T())
    S2=tu.pt((452,372)); 
    puff(A,S2,(368,398)); forearm(A,(368,398),(292,354)); palm(A,(292,354),208,flip=True,k=1.05); bow(A,T().rot(-15).move(424,382),.95)
    # striking arm, tray in the hand, in front
    S1=tu.pt((584,376)); E1=(700,404); W1=(772,378)
    torso(A,tu); waist(A,T()); A.piece(RUF_LB,tu); A.piece(RUF_L,tu)
    puff(A,S1,E1); bow(A,T().rot(5).move((S1[0]*.72+E1[0]*.28),(S1[1]*.72+E1[1]*.28)),.95)
    A.piece(RUF_R,tu)
    tray(A,(824,356),44,112,14,under=False,thick=0)
    forearm(A,E1,W1); fist(A,W1,-18,k=1.12)
    headpiece(A,'Angry',tu,-12); return A
def cast():
    """Cheers: a hop, the full tankard raised high."""
    A=Art(W,H,OX,OY); tu=T().rot(-5,WAIST); th=ht(tu,3)
    hair(A,[([(450,252),(400,226),(350,230),(306,262)],[28,40,26,1],1),([(452,268),(416,302),(398,352),(412,404)],[28,40,28,1],1),([(450,258),(392,254),(346,294),(334,356),(356,408)],[36,64,56,32,2],0)],th); strands(A,[(434,256),(392,264),(354,300),(342,354),(354,394)],[((8,8),.6),((-8,-10),.6)],th)
    sash(A,[([(458,492),(414,484),(364,452),(312,440,1),(336,476,1),(304,500,1),(372,510),(420,520),(460,514)],[(460,506),(414,500),(340,478),(300,508),(420,532)])],T())
    leg(A,(478,640),(446,730),(360,772),bend=1,back=True); shoe(A,(362,770),62,k=.96,dark=.1)
    leg(A,(546,640),(572,742),(548,868),bend=1); shoe(A,(548,866),16,k=.96)
    sk=warp(SKIRTIM,lambda x,y:(x+np.clip((y-505)/185,0,1.3)**1.4*24,y+np.clip(np.abs(x-520)-30,0,160)/160*np.clip((y-505)/185,0,1.2)*44))
    A.piece(sk,T())
    S1=tu.pt((584,376)); E1=(664,322); W1=(684,236)
    mug(A,(752,186),12,1.12,handle=-1)
    puff(A,S1,E1,back=False); 
    forearm(A,E1,W1); fist(A,W1,-74,k=1.12)
    torso(A,tu); waist(A,T()); A.piece(RUF_LB,tu); A.piece(RUF_R,tu)
    S2=tu.pt((446,384)); E2=(372,452); W2=(396,532)
    A.piece(RUF_L,tu); puff(A,S2,E2); tray(A,(352,566),92,84,-24,under=True); forearm(A,E2,W2); fist(A,W2,70,k=1.1); A.piece(RUF_L,tu); bow(A,T().rot(30).move(424,404),.95)
    headpiece(A,'Happy',tu,3); return A
def hit():
    """Knocked back behind her tray."""
    A=Art(W,H,OX,OY); tu=T().rot(-13,WAIST); th=ht(tu,18)
    hair(A,[([(452,250),(400,232),(346,258),(326,310)],[26,40,28,1],1),([(450,266),(414,290),(404,340),(434,382)],[28,38,26,1],1),([(450,256),(396,248),(352,284),(350,342),(388,384)],[34,60,54,30,2],0)],th); strands(A,[(434,254),(396,258),(362,290),(358,340),(382,372)],[((8,8),.6),((-8,-10),.6)],th)
    sash(A,[([(462,490),(424,500),(396,540),(352,560,1),(396,574,1),(396,606,1),(436,566),(466,516)],[(462,510),(430,530),(396,576),(400,610),(440,570)])],T())
    leg(A,(486,640),(454,732),(392,846),bend=1,back=True); shoe(A,(392,844),6,k=.96,dark=.1)
    leg(A,(548,636),(606,716),(662,824),bend=1); shoe(A,(662,822),-20,k=.96)
    sk=warp(SKIRTIM,lambda x,y:(x-np.clip((y-505)/185,0,1.3)**1.4*40,y+np.clip((x-540)/150,0,1)*np.clip((y-505)/185,0,1.2)*50))
    A.piece(sk,T())
    torso(A,tu); waist(A,T()); A.piece(RUF_LB,tu)
    S1=tu.pt((584,376)); S2=tu.pt((446,384))
    puff(A,S1,(640,420)); A.piece(RUF_R,tu)
    headpiece(A,'Sad',tu,18)
    tray(A,(610,436),66,112,10,under=True)
    puff(A,S2,(470,468)); forearm(A,(470,468),(566,476)); fist(A,(566,476),4,k=1.1); A.piece(RUF_L,tu); bow(A,T().rot(-10).move(438,408),.95)
    return A

INK=(50,36,44)
def grade(b):
    """The heroes' palette is a little deeper and less candy-coloured than the portrait's."""
    al=np.maximum(b[...,3:],1e-4); c=np.clip(b[...,:3]/al,0,1); l=(c*np.array((.3,.59,.11))).sum(-1,keepdims=True); c=l+(c-l)*.90
    c=c**1.13*.965; sh=np.clip((.62-l)/.62,0,1); c=c*(1-sh*np.array((.10,.10,.02))); o=b.copy(); o[...,:3]=np.clip(c,0,1)*b[...,3:]; return o
def finish(A,out=2,line=1.25,scale=.243):
    """Down to the game's size (out x 96 pixels per unit) with the dark line round the figure."""
    a=A.a; f=scale*out; h,w=round(a.shape[0]*f),round(a.shape[1]*f); b=cv2.resize(a,(w,h),interpolation=cv2.INTER_AREA); b=grade(b)
    al=b[...,3]; r=line*out/2*1.35; n=int(np.ceil(r))*2+1; big=cv2.resize(a[...,3],(w*4,h*4),interpolation=cv2.INTER_AREA); q=int(round(line*out*4*.62)); kern=cv2.getStructuringElement(cv2.MORPH_ELLIPSE,(2*q+1,2*q+1))
    rim=cv2.resize(cv2.dilate((big>.5).astype(np.float32),kern),(w,h),interpolation=cv2.INTER_AREA)
    c=np.zeros_like(b); c[...,3]=rim*.92; c[...,:3]=np.array(INK)/255*rim[...,None]*.92
    c=b+c*(1-al[...,None]); o=np.clip(np.dstack([c[...,:3]/np.maximum(c[...,3:],1e-4),c[...,3:]])*255,0,255).astype(np.uint8); return Image.fromarray(o)
P=dict(Idle=idle,Atk=atk,Cast=cast,Hit=hit)
