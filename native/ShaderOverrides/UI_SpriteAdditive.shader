// Revival rewrite of the game's "UI/SpriteAdditive" from its compiled GLES3 programs (2.1 shaders.bundle).
// Same properties and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// rgb = (main.rgb + overlay.rgb) * overlay.a, alpha = main.a; both textures sampled with _MainTex_ST UVs. The vertex colour is
// passed through but unused, and there is no stencil / clip rect, as in the original.
Shader "UI/SpriteAdditive" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_OverlayTex ("Overlay Texture", 2D) = "white" {}
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
		Cull Off
		Lighting Off
		ZWrite Off
		ZTest [unity_GUIZTestMode]
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _OverlayTex;
			float4 _MainTex_ST;

			struct appdata { float4 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.color = v.color;
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				half4 m = tex2D(_MainTex, i.uv);
				half4 o = tex2D(_OverlayTex, i.uv);
				return half4(o.a * (m.rgb + o.rgb), m.a);
			}
			ENDCG
		}
	}
}
