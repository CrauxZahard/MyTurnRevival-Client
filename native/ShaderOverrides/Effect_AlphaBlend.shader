// Revival port of the game's "Effect/AlphaBlend", ported from the original's compiled GLES3 programs (2.1 shaders.bundle,
// extracted per keyword variant by tools/shader_source.py into work/shader_src/Effect_AlphaBlend).
// Alpha-blended particle: color = 2 * vertex color * _TintColor * _MainTex, rgb * _GlowScale,
// alpha = saturate(alpha) * _AlphaScale. Keyword features as in the original's variants:
//   _USEUVTRAIL_ON      main UV = saturate(uv + TEXCOORD1.xy); with _USEUVANI_ON both apply, trail first (no original
//                       variant has both, so that order is unverified)
//   _USEUVANI_ON        main UV scrolls by _Time.y * (_SpeedU, _SpeedV)
//   _USEUVDISTORTION_ON main UV += _UVNoiseTex.rg (scrolled by _NoiseScroll.xy) * _Distortion * _NoiseScroll.zw
//   _USEMASK_ON         rgb *= _Mask.rgb, alpha = saturate(_Mask.r * alpha * _Mask.a) (mask scrolls by _MaskSpeedU/V)
//   _USEDISSOLVE_ON     smoothstep dissolve on _DissolveTex.r, threshold (1 - TEXCOORD0.z) * _Dissolve, width
//                       _DissolveWidth; with _USEHARDEDGE_ON a hard cut (alpha * _EdgeColor.a where it survives) plus
//                       _RampTex(frac(-s)) * _EdgeGlow * _EdgeColor.rgb added to the color
//   _USEUIMASKCLIP_ON   alpha *= world-space _ClipRect test
//   _USEDYE_ON          rgb replaced by _ramp at the levels-remapped luminance of the final color (with _USEHARDEDGE_ON
//                       the luminance includes the edge glow: no original variant has both, unverified)
// SOFTPARTICLES_ON and _USERECEIVEFOG_ON variants were identical to the plain ones in the original (no depth fade and
// no fog keywords compiled), so they are dropped; the properties stay. Render states (ColorMask RGB, property-driven
// Stencil and Cull) from the original bundle (_states.json).
Shader "Effect/AlphaBlend" {
	Properties {
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_GlowScale ("Glow Scale", Float) = 1
		_AlphaScale ("Alpha Scale", Float) = 1
		_MainTex ("Particle Texture", 2D) = "white" {}
		[Toggle] _UseUvTrail ("======UV条带======", Float) = 0
		[Toggle] _UseUvAni ("======UV滚动======", Float) = 0
		_SpeedU ("SpeedU", Float) = 0
		_SpeedV ("SpeedV", Float) = 0
		[Toggle] _UseUvDistortion ("======UV扰乱======", Float) = 0
		_UVNoiseTex ("NoiseTex", 2D) = "black" {}
		_Distortion ("Distortion", Float) = 0
		_NoiseScroll ("NoiseScroll", Vector) = (0,0,1,1)
		[Toggle] _UseMask ("======Mask======", Float) = 0
		_Mask ("Mask", 2D) = "white" {}
		_MaskSpeedU ("MaskSpeedU", Float) = 0
		_MaskSpeedV ("MaskSpeedV", Float) = 0
		[Toggle] _UseDissolve ("======溶解======", Float) = 0
		_DissolveTex ("DissolveTex( R Channel )", 2D) = "white" {}
		_DissolveSpeedU ("DissolveSpeedU", Float) = 0
		_DissolveSpeedV ("DissolveSpeedU", Float) = 0
		_Dissolve ("Dissolve", Range(0, 1.01)) = 0
		_DissolveWidth ("DissolveWidth", Range(0, 1)) = 0
		[Toggle] _UseHardEdge ("-------------->硬边溶解", Float) = 0
		_RampTex ("RampTex", 2D) = "white" {}
		_EdgeColor ("Edge Color", Color) = (1,1,1,1)
		_EdgeGlow ("Edge Glow", Float) = 1
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		[Toggle] _UseUIMaskClip ("======UI裁切======", Float) = 0
		_ClipRect ("Clip rect", Vector) = (-1,-1,1,1)
		[Toggle] _UseDye ("======染色======", Float) = 0
		_ramp ("ramp", 2D) = "white" {}
		_min_levels ("min_levels", Range(-1, 1)) = 0
		_max_levels ("max_levels", Range(-1, 1)) = 0
		_mid_levels ("mid_levels", Range(-1, 1)) = 0
		[Toggle] _UseReceiveFog ("======接收雾效======", Float) = 0
		[Enum(Two Sided,0,Back,1,Front,2)] _RenderFaces ("Render Faces", Float) = 0
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "PreviewType"="Plane" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Tags { "IgnoreProjector"="True" "PreviewType"="Plane" "Queue"="Transparent" "RenderType"="Transparent" }
			Stencil {
				Ref [_Stencil]
				Comp [_StencilComp]
				Pass [_StencilOp]
				ReadMask [_StencilReadMask]
				WriteMask [_StencilWriteMask]
			}
			Blend SrcAlpha OneMinusSrcAlpha
			ColorMask RGB
			ZWrite Off
			ZTest LEqual
			Cull [_RenderFaces]
			Lighting Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#pragma multi_compile_local _ _USEUVTRAIL_ON
			#pragma multi_compile_local _ _USEUVANI_ON
			#pragma multi_compile_local _ _USEUVDISTORTION_ON
			#pragma multi_compile_local _ _USEMASK_ON
			#pragma multi_compile_local _ _USEDISSOLVE_ON
			#pragma multi_compile_local _ _USEHARDEDGE_ON
			#pragma multi_compile_local _ _USEUIMASKCLIP_ON
			#pragma multi_compile_local _ _USEDYE_ON
			#include "UnityCG.cginc"

			sampler2D _MainTex, _UVNoiseTex, _Mask, _DissolveTex, _RampTex, _ramp;
			float4 _MainTex_ST, _UVNoiseTex_ST, _Mask_ST, _DissolveTex_ST, _ramp_ST;
			float4 _TintColor, _EdgeColor, _NoiseScroll, _ClipRect;
			float _GlowScale, _AlphaScale, _SpeedU, _SpeedV, _Distortion, _MaskSpeedU, _MaskSpeedV;
			float _DissolveSpeedU, _DissolveSpeedV, _Dissolve, _DissolveWidth, _EdgeGlow;
			float _min_levels, _max_levels, _mid_levels;

			struct appdata { float4 vertex : POSITION; float4 color : COLOR; float4 uv : TEXCOORD0; float2 uv1 : TEXCOORD1; };
			struct v2f {
				float4 pos : SV_POSITION; float4 color : COLOR;
				float4 uv : TEXCOORD0;      // xy main UV (tiled), zw custom data
				float2 uv1 : TEXCOORD1;     // trail offset
				float2 uvMask : TEXCOORD2;
				float2 uvNoise : TEXCOORD3;
				float2 uvDis : TEXCOORD4;
				float4 world : TEXCOORD5;
			};

			v2f vert (appdata v) {
				v2f o;
				o.world = mul(unity_ObjectToWorld, v.vertex);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.color = v.color * _TintColor;
				o.uv.xy = TRANSFORM_TEX(v.uv.xy, _MainTex);
				o.uv.zw = v.uv.zw;
				o.uv1 = v.uv1;
				o.uvMask = TRANSFORM_TEX(v.uv.xy, _Mask);
				o.uvNoise = TRANSFORM_TEX(v.uv.xy, _UVNoiseTex);
				o.uvDis = v.uv.xy * _DissolveTex_ST.xy + (_Time.y * float2(_DissolveSpeedU, _DissolveSpeedV) + _DissolveTex_ST.zw);
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float2 uv = i.uv.xy;
				#if _USEUVTRAIL_ON
					uv = saturate(uv + i.uv1);
				#endif
				#if _USEUVANI_ON
					uv = _Time.y * float2(_SpeedU, _SpeedV) + uv;
				#endif
				#if _USEUVDISTORTION_ON
					float2 n = tex2D(_UVNoiseTex, _Time.y * _NoiseScroll.xy + i.uvNoise).rg * _Distortion;
					uv = n * _NoiseScroll.zw + uv;
				#endif

				float4 col = (i.color + i.color) * tex2D(_MainTex, uv);
				float3 rgb = col.rgb * _GlowScale;
				float a = saturate(col.a) * _AlphaScale;

				#if _USEMASK_ON
					float4 m = tex2D(_Mask, _Time.y * float2(_MaskSpeedU, _MaskSpeedV) + i.uvMask);
					a = saturate(m.a * (m.r * a));
					rgb = m.rgb * rgb;
				#endif

				#if _USEDISSOLVE_ON
					float d = (1.0 - i.uv.z) * _Dissolve;
					float lo = d * (_DissolveWidth + 1.0) - _DissolveWidth;
					float s = saturate((1.0 / (d * (_DissolveWidth + 1.0) - lo)) * (tex2D(_DissolveTex, i.uvDis).r - lo));
					s = min(s * s * (s * -2.0 + 3.0), 1.0);
					#if _USEHARDEDGE_ON
						float e = frac(-s);
						a = ((0.0 < s ? 1.0 : 0.0) * _EdgeColor.a) * a;
						float3 edge = (0.0 < e ? 1.0 : 0.0) * tex2D(_RampTex, float2(e, 0.5)).rgb * _EdgeGlow * _EdgeColor.rgb;
						rgb += edge;
					#else
						a = s * a;
					#endif
				#endif

				#if _USEUIMASKCLIP_ON
					float4 inside = float4(step(_ClipRect.xy, i.world.xy), step(i.world.xy, _ClipRect.zw));
					a = (inside.y * inside.w) * (inside.x * inside.z) * a;
				#endif

				#if _USEDYE_ON
					float lum = dot(rgb, float3(0.300000012, 0.589999974, 0.109999999));
					float lvLo = _mid_levels + _min_levels;
					float lvHi = _mid_levels + _max_levels;
					float2 rUV = float2(saturate((lum - lvLo) / (lvHi - lvLo + 1.0)), 1.0);
					rgb = tex2D(_ramp, TRANSFORM_TEX(rUV, _ramp)).rgb;
				#endif

				return float4(rgb, a);
			}
			ENDCG
		}
	}
}
