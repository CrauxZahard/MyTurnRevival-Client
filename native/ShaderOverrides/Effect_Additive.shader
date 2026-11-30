// Revival rewrite of the game's "Effect/Additive" (the original's source is lost; AssetRipper only kept the property list).
// Same properties, so ripped materials work unchanged. Implemented: tint/glow, UV scroll, UV distortion, mask, dissolve
// (soft + hard edge with ramp), UI stencil + clip rect, fog flag ignored. Not implemented: dye/levels (_UseDye), UV trail.
Shader "Effect/Additive" {
	Properties {
		[HDR] _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_GlowScale ("Glow Scale", Float) = 1
		_MainTex ("Particle Texture", 2D) = "white" {}
		[Toggle] _UseUvTrail ("UV trail", Float) = 0
		[Toggle] _UseUvAni ("UV scroll", Float) = 0
		_SpeedU ("SpeedU", Float) = 0
		_SpeedV ("SpeedV", Float) = 0
		[Toggle] _UseUvDistortion ("UV distortion", Float) = 0
		_UVNoiseTex ("NoiseTex", 2D) = "black" {}
		_Distortion ("Distortion", Float) = 0
		_NoiseScroll ("NoiseScroll", Vector) = (0,0,1,1)
		[Toggle] _UseMask ("Mask", Float) = 0
		_Mask ("Mask ( R Channel )", 2D) = "white" {}
		_MaskSpeedU ("MaskSpeedU", Float) = 0
		_MaskSpeedV ("MaskSpeedV", Float) = 0
		[Toggle] _UseDissolve ("Dissolve", Float) = 0
		_DissolveTex ("DissolveTex( R Channel )", 2D) = "white" {}
		_DissolveSpeedU ("DissolveSpeedU", Float) = 0
		_DissolveSpeedV ("DissolveSpeedV", Float) = 0
		_Dissolve ("Dissolve", Range(0, 1.01)) = 0
		_DissolveWidth ("DissolveWidth", Range(0, 1)) = 0
		[Toggle] _UseHardEdge ("Hard edge", Float) = 0
		[NoScaleOffset] _RampTex ("RampTex", 2D) = "white" {}
		[HDR] _EdgeColor ("Edge Color", Color) = (1,1,1,1)
		_EdgeGlow ("Edge Glow", Float) = 1
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		[Toggle] _UseUIMaskClip ("UI clip", Float) = 0
		_ClipRect ("Clip rect", Vector) = (-1,-1,1,1)
		[Toggle] _UseDye ("Dye", Float) = 0
		_ramp ("ramp", 2D) = "white" {}
		_min_levels ("min_levels", Range(-1, 1)) = 0
		_max_levels ("max_levels", Range(-1, 1)) = 0
		_mid_levels ("mid_levels", Range(-1, 1)) = 0
		[Toggle] _UseReceiveFog ("Fog", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
		Stencil {
			Ref [_Stencil]
			Comp [_StencilComp]
			Pass [_StencilOp]
			ReadMask [_StencilReadMask]
			WriteMask [_StencilWriteMask]
		}
		Blend SrcAlpha One
		ColorMask RGB
		Cull Off Lighting Off ZWrite Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"
			#include "UnityUI.cginc"

			sampler2D _MainTex, _UVNoiseTex, _Mask, _DissolveTex, _RampTex;
			float4 _MainTex_ST, _UVNoiseTex_ST, _Mask_ST, _DissolveTex_ST;
			half4 _TintColor, _EdgeColor;
			float _GlowScale, _UseUvAni, _SpeedU, _SpeedV, _UseUvDistortion, _Distortion, _UseMask, _MaskSpeedU, _MaskSpeedV;
			float _UseDissolve, _DissolveSpeedU, _DissolveSpeedV, _Dissolve, _DissolveWidth, _UseHardEdge, _EdgeGlow;
			float _UseUIMaskClip;
			float4 _NoiseScroll, _ClipRect;

			struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float4 uv : TEXCOORD0; };
			struct v2f {
				float4 pos : SV_POSITION; fixed4 color : COLOR;
				float2 uv : TEXCOORD0; float2 uvNoise : TEXCOORD1; float2 uvMask : TEXCOORD2; float2 uvDis : TEXCOORD3;
				float4 world : TEXCOORD4;
			};

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.world = v.vertex;
				o.color = v.color;
				float t = _Time.y;
				o.uv = TRANSFORM_TEX(v.uv.xy, _MainTex) + _UseUvAni * float2(_SpeedU, _SpeedV) * t;
				o.uvNoise = TRANSFORM_TEX(v.uv.xy, _UVNoiseTex) + _NoiseScroll.xy * t;
				o.uvMask = TRANSFORM_TEX(v.uv.xy, _Mask) + float2(_MaskSpeedU, _MaskSpeedV) * t;
				o.uvDis = TRANSFORM_TEX(v.uv.xy, _DissolveTex) + float2(_DissolveSpeedU, _DissolveSpeedV) * t;
				return o;
			}

			fixed4 frag (v2f i) : SV_Target {
				float2 uv = i.uv;
				if (_UseUvDistortion > 0.5) {
					float2 n = tex2D(_UVNoiseTex, i.uvNoise).rg * _NoiseScroll.zw;
					uv += (n - 0.5 * _NoiseScroll.zw) * _Distortion;
				}
				fixed4 col = 2.0 * i.color * _TintColor * tex2D(_MainTex, uv);
				col.rgb *= _GlowScale;
				if (_UseMask > 0.5) col.a *= tex2D(_Mask, i.uvMask).r;
				if (_UseDissolve > 0.5) {
					float d = tex2D(_DissolveTex, i.uvDis).r - _Dissolve;
					if (_UseHardEdge > 0.5) {
						clip(d);
						float e = saturate(1 - d / max(_DissolveWidth, 1e-4));
						col.rgb += tex2D(_RampTex, float2(e, 0.5)).rgb * _EdgeColor.rgb * _EdgeGlow * step(d, _DissolveWidth);
					} else {
						col.a *= saturate(d / max(_DissolveWidth, 1e-4));
					}
				}
				if (_UseUIMaskClip > 0.5) col.a *= UnityGet2DClipping(i.world.xy, _ClipRect);
				return col;
			}
			ENDCG
		}
	}
}
