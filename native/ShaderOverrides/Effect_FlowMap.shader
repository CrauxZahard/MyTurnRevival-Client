// Revival port of the game's "Effect/Flow Map", from the original's GLES3 code (2.1 shaders.bundle).
// Two-phase flow-map scrolling at a fixed rate (_Time.y / 4; _Speed scales the flow offset, not the rate), additive,
// no vertex colour: rgb = tex.rgb * _Color.rgb * _Color.a, a = tex.a * _Color.a * _Color.a.
// Render states and tags as the original (its tags sit on the pass, so the subshader has none; FallBack "Diffuse"). Everything reproduced.
Shader "Effect/Flow Map" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FlowMap ("Flow Map", 2D) = "grey" {}
		_Speed ("Speed", Float) = 0.2
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader {
		Pass {
			Tags { "IgnoreProjector"="True" "PreviewType"="Plane" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend One One
			Cull Back
			ZWrite On
			ZTest LEqual

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex, _FlowMap;
			float4 _MainTex_ST, _FlowMap_ST;
			float _Speed;
			float4 _Color;

			struct appdata { float4 vertex : POSITION; float4 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv.xy;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float2 flow = (tex2D(_FlowMap, TRANSFORM_TEX(i.uv, _FlowMap)).xy * 2.0 - 1.0) * _Speed;
				float2 uv = TRANSFORM_TEX(i.uv, _MainTex);
				float p0 = frac(_Time.y * 0.25);
				float4 a = tex2D(_MainTex, -flow * p0 + uv);
				float p1 = frac(_Time.y * 0.25 + 0.5);
				float4 b = tex2D(_MainTex, -flow * p1 + uv);
				float w = abs((0.5 - p1) * 2.0);
				float4 c = w * (a - b) + b;
				float4 col = float4(c.rgb, _Color.a) * _Color;
				return float4(_Color.a, _Color.a, _Color.a, c.a) * col;
			}
			ENDCG
		}
	}
	FallBack "Diffuse"
}
