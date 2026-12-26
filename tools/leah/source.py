"""Leah as the game already has her: the official portrait and its expressions, the material of her battle art."""
from pathlib import Path
import cv2,numpy as np
from PIL import Image,ImageOps
R=(Path(__file__).resolve().parents[2]/'native/Assets/hotres').as_posix()+'/'
def noshadow(a):
    """The portrait without its hard black drop shadow."""
    a=a.copy(); mx=a[...,:3].max(-1).astype(int); blk=((mx<26)&(a[...,3]>8)).astype(np.uint8)
    n,lab,st,_=cv2.connectedComponentsWithStats(blk,connectivity=8)
    near=cv2.dilate((a[...,3]<8).astype(np.uint8),np.ones((3,3)))
    bad=np.zeros_like(blk)
    for i in range(1,n):
        if st[i,4]>10: bad|=(lab==i).astype(np.uint8)
    # its soft border: dark pixels next to it
    ring=cv2.dilate(bad,np.ones((5,5)))&(mx<95).astype(np.uint8)
    k=1-np.maximum(bad,ring).astype(np.float32); k=np.minimum(k,cv2.GaussianBlur(k,(0,0),.7)*1.6-.3).clip(0,1)
    a[...,3]=(a[...,3]*k).astype(np.uint8); return a
def charl(): return noshadow(np.array(ImageOps.mirror(Image.open(R+'sglpic/sglpic_charl/SglPic_CharL_Multiple_H058_S0_X0.png').convert('RGBA'))))
def sign(): return np.array(Image.open(R+'ui/ui_lobby/ui_lobby_activity/Activity_SIGN_Leah.png').convert('RGBA'))
def expr(n): return np.array(ImageOps.mirror(Image.open(R+f'sglpic/sglpic_expression/SglPic_Expression_H058_S0_X0_{n}.png').convert('RGBA')))
