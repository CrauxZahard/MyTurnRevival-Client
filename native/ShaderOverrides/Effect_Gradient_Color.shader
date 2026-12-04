// Revival port of the game's "Effect/Gradient_Color", from the original's GLES2 code (2.1 shaders.bundle; this shader
// only had GLES2 programs, its lighting keyword variants DIRECTIONAL/LIGHTPROBE_SH/SHADOWS_SCREEN/VERTEXLIGHT_ON were
// all identical and unlit, so they are dropped). Alpha blended: color = _MainTex * vertex color * _TintColor, rgb
// masked by _Mask.rgb, alpha = 2 * alpha * _Mask.a; rgb = lerp(2 * color, height gradient, _Gradient_color), where the
// gradient goes from _Color_btm to _Color_top (each premultiplied by its alpha) by
// saturate((worldY + _Horizon - objectY) * _Fade). _Cutoff is declared but unused, as in the original.
// Render states from the original bundle (_states.json).
Shader "Effect/Gradient_Color" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		[HDR] _TintColor ("Color", Color) = (0.5,0.5,0.5,0.5)
		_Mask ("Mask", 2D) = "white" {}
		[HDR] _Color_top ("Color_top", Color) = (0.5,0.5,0.5,1)
		[HDR] _Color_btm ("Color_btm", Color) = (0.5,0.5,0.5,1)
		_Gradient_color ("Gradient_color", Range(0, 1)) = 0
		_Horizon ("Horizon", Float) = 999999
		_Fade ("Fade", Float) = 1
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _Mask;
			float4 _MainTex_ST, _Mask_ST;
			float4 _TintColor, _Color_top, _Color_btm;
			float _Horizon, _Fade, _Gradient_color;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 worldPos : TEXCOORD1; float4 color : COLOR; };

			v2f vert (appdata v) {
				v2f o;
				o.worldPos = mul(unity_ObjectToWorld, v.vertex);
				o.pos = mul(UNITY_MATRIX_VP, float4(o.worldPos.xyz, 1.0));
				o.uv = v.uv;
				o.color = v.color;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float h = saturate((i.worldPos.y + _Horizon - unity_ObjectToWorld[1].w) * _Fade);
				float3 btm = _Color_btm.a * _Color_btm.rgb;
				float3 grad = h * (_Color_top.rgb * _Color_top.a - btm) + btm;
				float4 col = tex2D(_MainTex, TRANSFORM_TEX(i.uv, _MainTex)) * i.color * _TintColor;
				float4 mask = tex2D(_Mask, TRANSFORM_TEX(i.uv, _Mask));
				col.rgb *= mask.rgb;
				float3 rgb = _Gradient_color * (-col.rgb * 2.0 + grad) + (col.rgb + col.rgb);
				return float4(rgb, dot(float2(col.a, col.a), float2(mask.a, mask.a)));
			}
			ENDCG
		}
	}
}
