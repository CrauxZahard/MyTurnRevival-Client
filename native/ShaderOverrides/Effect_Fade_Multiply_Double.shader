// Revival port of the game's "Effect/Fade_Multiply_Double", ported from the original's compiled GLES3 programs (2.1 shaders.bundle,
// extracted per keyword variant by tools/shader_source.py into work/shader_src/Effect_Fade_Multiply_Double). Nothing left out.
// Height fade: fade = saturate((worldY + _Horizon - objectY) * _Fade_int + (2 * mask.r * mask.a - 1) * _mask_int), with
// _Fade_mask sampled in world XY scrolled by _Time.y * (_MaskOffs_U, _MaskOffs_V); color = vertex color * _TintColor *
// _MainTex, with a pow(x + 0.5, _Saturation) - 0.5 contrast curve. Multiply-double (Blend DstColor SrcColor, alpha 1): output = 0.5 + 2 * alpha * fade * (2 * curve(color) - 0.5), so 0.5 is neutral.
// _USEDYE_ON replaces the texture color by the _ramp lookup of its luminance (levels-remapped).
// Render states from the original bundle (_states.json).
Shader "Effect/Fade_Multiply_Double" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_TintColor ("Color", Color) = (0.5,0.5,0.5,0.5)
		_Saturation ("Saturation", Float) = 1
		_Horizon ("Horizon", Float) = 999999
		_Fade_int ("Fade_int", Float) = 1
		_Fade_mask ("Fade_mask", 2D) = "white" {}
		_mask_int ("mask_int", Float) = 1
		_MaskOffs_U ("MaskOffs_U", Float) = 0
		_MaskOffs_V ("MaskOffs_V", Float) = 0
		[Toggle] _UseDye ("======Dye======", Float) = 0
		_ramp ("ramp", 2D) = "white" {}
		_min_levels ("min_levels", Range(-1, 1)) = 0
		_max_levels ("max_levels", Range(-1, 1)) = 0
		_mid_levels ("mid_levels", Range(-1, 1)) = 0
		[Enum(Two Sided,0,Back,1,Front,2)] _RenderFaces ("Render Faces", Float) = 0
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "PreviewType"="Plane" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "PreviewType"="Plane" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend DstColor SrcColor
			ZWrite Off
			ZTest LEqual
			Cull [_RenderFaces]
			Lighting Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#pragma multi_compile_local _ _USEDYE_ON
			#include "UnityCG.cginc"

			sampler2D _MainTex, _Fade_mask, _ramp;
			float4 _MainTex_ST, _Fade_mask_ST, _ramp_ST;
			float4 _TintColor;
			float _Horizon, _Fade_int, _mask_int, _MaskOffs_U, _MaskOffs_V, _Saturation;
			float _min_levels, _max_levels, _mid_levels;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 worldPos : TEXCOORD1; float4 color : COLOR; };

			v2f vert (appdata v) {
				v2f o;
				o.worldPos = mul(unity_ObjectToWorld, v.vertex);
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				return o;
			}

			float fade (float4 worldPos) {
				float2 mUV = float2(_MaskOffs_U, _MaskOffs_V) * _Time.y + worldPos.xy;
				float2 m = tex2D(_Fade_mask, TRANSFORM_TEX(mUV, _Fade_mask)).ra;
				float mask = (dot(m.xx, m.yy) - 1.0) * _mask_int;
				return saturate((worldPos.y + _Horizon - unity_ObjectToWorld[1].w) * _Fade_int + mask);
			}

			float4 frag (v2f i) : SV_Target {
				float4 tex = tex2D(_MainTex, TRANSFORM_TEX(i.uv, _MainTex));
				#if _USEDYE_ON
					float lum = dot(tex.rgb, float3(0.300000012, 0.589999974, 0.109999999));
					float lo = _mid_levels + _min_levels;
					float hi = _mid_levels + _max_levels;
					float2 rUV = float2(saturate((lum - lo) / (hi - lo + 1.0)), 1.0);
					float3 rgb = tex2D(_ramp, TRANSFORM_TEX(rUV, _ramp)).rgb * i.color.rgb * _TintColor.rgb;
					float a = tex.a * i.color.a * _TintColor.a;
				#else
					float4 col = tex * i.color;
					float3 rgb = col.rgb * _TintColor.rgb;
					float a = col.a * _TintColor.a;
				#endif
				float f = fade(i.worldPos);
				float3 c = (exp2(log2(rgb + 0.5) * _Saturation) - 0.5) * 2.0 - 0.5;
				float k = dot(float2(a, a), float2(f, f));
				return float4(k * c + 0.5, 1.0);
			}
			ENDCG
		}
	}
}
