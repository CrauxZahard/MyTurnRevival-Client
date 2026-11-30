// Revival rewrite of the game's "Effect/Flow Map" (original source lost; same properties). Two-phase flow-map scrolling,
// additive (its textures are glows on black; alpha blending showed the black as dark bands on the login screen).
Shader "Effect/Flow Map" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FlowMap ("Flow Map", 2D) = "grey" {}
		_Speed ("Speed", Float) = 0.2
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		Blend SrcAlpha One
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			sampler2D _MainTex, _FlowMap;
			float4 _MainTex_ST;
			float _Speed;
			fixed4 _Color;
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvFlow : TEXCOORD1; fixed4 color : COLOR; };
			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.uvFlow = v.uv;
				o.color = v.color;
				return o;
			}
			fixed4 frag (v2f i) : SV_Target {
				float2 flow = tex2D(_FlowMap, i.uvFlow).rg * 2 - 1;
				float t = _Time.y * _Speed;
				float p0 = frac(t), p1 = frac(t + 0.5);
				fixed4 a = tex2D(_MainTex, i.uv - flow * p0);
				fixed4 b = tex2D(_MainTex, i.uv - flow * p1);
				float w = abs(0.5 - p0) * 2;
				return lerp(a, b, w) * _Color * i.color;
			}
			ENDCG
		}
	}
}
