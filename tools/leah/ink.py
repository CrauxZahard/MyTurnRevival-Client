"""Drawing kit: smooth outlined shapes with cel shades, tapered locks and limbs, cut-out picture pieces, all through one affine transform.
Units: pixels of the hero's big portrait (CharL). Vector shapes are drawn SS times larger and scaled down."""
import cv2, numpy as np
from math import cos, sin, radians, hypot, atan2, degrees, pi
from PIL import Image
SS = 3

class T:
    """Affine transform, composed left to right: T().rot(a, pivot).move(dx, dy)."""
    def __init__(s, m=None): s.m = np.eye(3) if m is None else m
    def _(s, m): return T(np.array(m, float) @ s.m)
    def move(s, dx, dy): return s._([[1,0,dx],[0,1,dy],[0,0,1]])
    def scale(s, k, ky=None, at=(0,0)):
        ky = k if ky is None else ky; x,y = at
        return s._([[k,0,x-k*x],[0,ky,y-ky*y],[0,0,1]])
    def rot(s, deg, at=(0,0)):
        c,n = cos(radians(deg)), sin(radians(deg)); x,y = at
        return s._([[c,-n,x-c*x+n*y],[n,c,y-n*x-c*y],[0,0,1]])
    def then(s, o): return T(o.m @ s.m)
    def __call__(s, pts):
        p = np.asarray([q[:2] for q in pts], float)
        return p @ s.m[:2,:2].T + s.m[:2,2]
    def pt(s, p): return tuple(s([p])[0])

def bone(a, b):
    """Frame with x along a->b, origin at a."""
    return T().rot(degrees(atan2(b[1]-a[1], b[0]-a[0]))).move(*a)

def spline(pts, closed=True, n=14):
    """Catmull-Rom through the points; a point given as (x, y, 1) is a corner."""
    P = [np.array(p[:2], float) for p in pts]; C = [len(p) > 2 and p[2] for p in pts]; N = len(P); out = []
    for i in range(N if closed else N-1):
        j = (i+1) % N; p1, p2 = P[i], P[j]; d = np.linalg.norm(p2-p1)
        p0 = P[i-1] if (closed or i > 0) else p1; p3 = P[(j+1) % N] if (closed or j < N-1) else p2
        def tan(a, b, c):                                   # centripetal-like: tangents scaled by the segment, no overshoot
            v = c-a; l = np.linalg.norm(v); return v/l*d if l > 1e-6 else v*0
        m1 = (p2-p1)*0.9 if C[i] else tan(p0,p1,p2)*0.9; m2 = (p2-p1)*0.9 if C[j] else tan(p1,p2,p3)*0.9
        for t in np.linspace(0,1,n,endpoint=False):
            h = t*t*(3-2*t); out.append((2*t**3-3*t*t+1)*p1+(t**3-2*t*t+t)*m1+h*p2+(t**3-t*t)*m2)
    if not closed: out.append(P[-1])
    return np.array(out)

class Art:
    lw = 1.0                                                    # line width factor for big pictures
    def __init__(s, w, h, ox=0, oy=0):
        s.w, s.h, s.o = w, h, np.array((ox,oy), float); s.a = np.zeros((h,w,4), np.float32)      # premultiplied, 0..1
    def _box(s, p, m):
        x0,y0 = np.floor(p.min(0)-m).astype(int); x1,y1 = np.ceil(p.max(0)+m).astype(int)
        return max(0,x0),max(0,y0),min(s.w,x1),min(s.h,y1)
    def _mask(s, box, draw):
        x0,y0,x1,y1 = box; k = np.zeros(((y1-y0)*SS,(x1-x0)*SS), np.uint8); draw(k, lambda p: np.round((p-(x0,y0))*SS*16).astype(np.int32))
        return cv2.resize(k,(x1-x0,y1-y0),interpolation=cv2.INTER_AREA).astype(np.float32)/255
    def _put(s, box, rgb, k):
        x0,y0,x1,y1 = box; d = s.a[y0:y1,x0:x1]; k = k[...,None]
        d[...,:3] = d[...,:3]*(1-k)+np.asarray(rgb,np.float32)/255*k; d[...,3:] = d[...,3:]*(1-k)+k
    def shape(s, pts, fill, t=None, line=None, w=2.2, shades=(), closed=True, raw=False, clip=None):
        """A filled outline. shades: (points, colour[, softness]) painted inside it, then the ink line on its edge."""
        w = w*s.lw; t = t or T(); p = t(pts if raw else spline(pts))+s.o; box = s._box(p, w+3)
        if box[2] <= box[0] or box[3] <= box[1]: return None
        k = s._mask(box, lambda m,f: cv2.fillPoly(m,[f(p)],255,cv2.LINE_AA,4))
        if clip is not None: k = k*clip[box[1]:box[3],box[0]:box[2]]
        s._put(box, fill, k)
        for sh in shades:
            q = t(sh[0] if len(sh) > 3 and sh[3] else spline(sh[0]))+s.o
            kk = s._mask(box, lambda m,f: cv2.fillPoly(m,[f(q)],255,cv2.LINE_AA,4))
            if len(sh) > 2 and sh[2]: kk = cv2.GaussianBlur(kk,(0,0),sh[2])
            s._put(box, sh[1], kk*k)
        if line is not None:
            kl = s._mask(box, lambda m,f: cv2.polylines(m,[f(p)],True,255,max(1,round(w*SS)),cv2.LINE_AA,4))
            if clip is not None: kl = kl*clip[box[1]:box[3],box[0]:box[2]]
            s._put(box, line, kl)
        full = np.zeros((s.h,s.w),np.float32); full[box[1]:box[3],box[0]:box[2]] = k; return full
    def stroke(s, pts, colour, w=2.0, t=None, taper=(1,1), clip=None, alpha=1.0):
        """An open line, thinner towards the ends given by taper (0 = to a point)."""
        w = w*s.lw; t = t or T(); p = t(spline(pts,False))+s.o; n = len(p); u = np.linspace(0,1,n)
        ww = w*np.minimum(1, np.minimum(taper[0]+(1-taper[0])*u/0.35, taper[1]+(1-taper[1])*(1-u)/0.35)); box = s._box(p,w+3)
        if box[2] <= box[0] or box[3] <= box[1]: return
        d = np.gradient(p,axis=0); d /= np.maximum(np.linalg.norm(d,axis=1,keepdims=True),1e-6); nrm = np.stack([-d[:,1],d[:,0]],1)*ww[:,None]/2
        poly = np.concatenate([p+nrm,(p-nrm)[::-1]])
        k = s._mask(box, lambda m,f: cv2.fillPoly(m,[f(poly)],255,cv2.LINE_AA,4))*alpha
        if clip is not None: k = k*clip[box[1]:box[3],box[0]:box[2]]
        s._put(box, colour, k)
    def ribbon(s, spine, width, fill, t=None, line=None, w=2.0, shades=()):
        """A lock / limb: a spine with a width at each point. shades: (from, to, colour) across the width, -1..1 (left..right of the way)."""
        t = t or T(); c = spline(spine,False); u = np.linspace(0,len(spine)-1,len(c)); ww = np.interp(u,range(len(width)),width)
        # smooth the width along the spine
        k = cv2.GaussianBlur(ww.reshape(1,-1).astype(np.float32),(0,0),4,borderType=cv2.BORDER_REPLICATE)[0]; k[0],k[-1]=ww[0],ww[-1]
        d = np.gradient(c,axis=0); d /= np.maximum(np.linalg.norm(d,axis=1,keepdims=True),1e-6); nr = np.stack([-d[:,1],d[:,0]],1)
        at = lambda f: c+nr*(k/2*f)[:,None]
        poly = np.concatenate([at(1),at(-1)[::-1]])
        return s.shape(poly, fill, t, line, w, [(np.concatenate([at(b),at(a)[::-1]]),col,sf,True) for a,b,col,sf in [(q+(0,))[:4] for q in shades]], raw=True)
    def piece(s, im, t=None):
        """A cut-out picture (RGBA array 0..255, straight alpha)."""
        t = t or T(); a = im.astype(np.float32)/255; a = np.dstack([a[...,:3]*a[...,3:],a[...,3:]])
        m = T(t.m).move(*s.o).m
        k = np.sqrt(abs(np.linalg.det(m[:2,:2])))
        b = cv2.warpAffine(a,m[:2],(s.w,s.h),flags=cv2.INTER_CUBIC if k>=1 else cv2.INTER_LINEAR); b = np.clip(b,0,1); b[...,:3]=np.minimum(b[...,:3],b[...,3:])
        s.a = b+s.a*(1-b[...,3:]); return b[...,3]
    def under(s, o): s.a = s.a+o.a*(1-s.a[...,3:])
    def over(s, o): s.a = o.a+s.a*(1-o.a[...,3:])
    def image(s):
        a = s.a; return np.clip(np.dstack([a[...,:3]/np.maximum(a[...,3:],1e-4),a[...,3:]])*255,0,255).astype(np.uint8)

def cut(im, *polys, soft=0.8, smooth=True):
    """The part of a picture inside the outlines."""
    k = np.zeros(im.shape[:2],np.uint8)
    for p in polys: cv2.fillPoly(k,[np.round((spline(p) if smooth else np.asarray(p,float))*16).astype(np.int32)],255,cv2.LINE_AA,4)
    k = cv2.GaussianBlur(k.astype(np.float32)/255,(0,0),soft) if soft else k.astype(np.float32)/255
    o = im.copy(); o[...,3] = (o[...,3]*k).astype(np.uint8); return o
