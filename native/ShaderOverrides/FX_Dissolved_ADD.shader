// Revival port of the game's "FX/Dissolved ADD", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge cutout dissolve: discards where _node_5286.r + _Power - vertex alpha - 0.5 < 0; the surviving pixels are a flat
// vertex rgb * _node_1703.rgb (the texture only drives the cutout), alpha 1. AlphaTest queue, depth writes on, as exported.
// The forward-base lighting variants are dropped (the effect uses no lighting). CustomEditor "ShaderForgeMaterialInspector"
// is dropped (ShaderForge is not in the project).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Dissolved ADD" {
	Properties {
		_node_5286 ("node_5286", 2D) = "white" {}
		_Power ("贴图亮度", Range(0, 2)) = 0
		[HDR] _node_1703 ("node_1703", Color) = (0.5,0.5,0.5,1)
	}
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "Queue"="AlphaTest" "RenderType"="TransparentCutout" "ShadowSupport"="True" }
			Blend One One
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _node_5286;
			float4 _node_5286_ST;
			float _Power;
			float4 _node_1703;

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
				float t = tex2D(_node_5286, TRANSFORM_TEX(i.uv, _node_5286)).r;
				clip(t + _Power - i.color.a - 0.5);
				return float4(i.color.rgb * _node_1703.rgb, 1.0);
			}
			ENDCG
		}
	}
}
