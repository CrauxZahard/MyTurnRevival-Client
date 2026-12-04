// Revival port of the game's "Effect/add_h", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge additive overlay: rgb = 2 * _MainTex.rgb * _TintColor.rgb * _MainTex.a * vertex rgb * vertex alpha, alpha 1,
// Blend One One, ZTest Always (draws over everything). Render states from the original bundle (_states.json).
Shader "Effect/add_h" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_TintColor ("Color", Color) = (0.5,0.5,0.5,1)
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Overlay" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "Queue"="Overlay" "RenderType"="Transparent" }
			Blend One One
			ZTest Always
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float4 _TintColor;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float4 tex = tex2D(_MainTex, TRANSFORM_TEX(i.uv, _MainTex));
				float3 c = tex.rgb * _TintColor.rgb * tex.a * i.color.rgb * i.color.a;
				return float4(c + c, 1.0);
			}
			ENDCG
		}
	}
}
