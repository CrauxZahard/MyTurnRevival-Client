// Revival rewrite of the game's "Custom/UIBlur" from its compiled GLES3 programs (2.1 shaders.bundle).
// Same properties and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// 5-tap blur (centre + 4 diagonals at _BlurRadius texels) of _MainTex, sampled in screen space: uv = (clip.xy + clip.w) * 0.5
// (no divide by w, no _ProjectionParams flip: the original computes it exactly so), times _Color, averaged. Opaque (Blend Off).
// Note: like the original, no y-flip handling; if the source is a D3D render texture sampled upside down, that is the original
// GLES behaviour carried over unchanged.
Shader "Custom/UIBlur" {
	Properties {
		[HideInInspector] _MainTex ("Main Texture", 2D) = "white" {}
		_Color ("Color", Color) = (0.9,0.9,0.95,1)
		_BlurRadius ("Blur Radius", Range(0, 30)) = 1.5
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Opaque" }
		Cull Off
		ZWrite Off
		ZTest Off
		Blend Off

		Pass {
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			half _BlurRadius;
			half4 _Color;

			struct appdata { float4 vertex : POSITION; };
			struct v2f {
				float4 pos : SV_POSITION;
				half2 uv0 : TEXCOORD0; half2 uv1 : TEXCOORD1; half2 uv2 : TEXCOORD2; half2 uv3 : TEXCOORD3; half2 uv4 : TEXCOORD4;
			};

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				float2 uv = o.pos.xy * 0.5 + o.pos.w * 0.5;
				float2 d = _MainTex_TexelSize.xy * _BlurRadius;
				o.uv0 = uv;
				o.uv1 = uv + d;
				o.uv2 = uv + d * float2(-1, 1);
				o.uv3 = uv + d * float2(1, -1);
				o.uv4 = uv - d;
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv1) * _Color;
				c = tex2D(_MainTex, i.uv0) * _Color + c;
				c = tex2D(_MainTex, i.uv2) * _Color + c;
				c = tex2D(_MainTex, i.uv3) * _Color + c;
				c = tex2D(_MainTex, i.uv4) * _Color + c;
				return c * 0.2;
			}
			ENDCG
		}
	}
}
