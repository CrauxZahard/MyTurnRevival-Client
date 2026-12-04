// Revival port of the game's "FX/Dissolution_Blend", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge alpha-blended dissolve: threshold = vertex alpha * _N_mask against _T_mask.r; the band between mask and
// mask + _N_BY_KD glows with _C_BYcolor * _N_BY_QD; rgb = _DiffuseTexture.rgb * _ColorAlpha.rgb * vertex rgb + glow,
// alpha = coverage * tex alpha * _ColorAlpha.a, coverage being 0 outside, 1 inside and 2 in the edge band (as compiled).
// The forward-base lighting variants are dropped (the effect uses no lighting). CustomEditor "ShaderForgeMaterialInspector"
// is dropped (ShaderForge is not in the project).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Dissolution_Blend" {
	Properties {
		[HDR] _ColorAlpha ("Color&Alpha", Color) = (1,1,1,1)
		_DiffuseTexture ("Diffuse Texture", 2D) = "white" {}
		_N_mask ("N_mask", Float) = 0.3
		_T_mask ("T_mask", 2D) = "white" {}
		[HDR] _C_BYcolor ("C_BYcolor", Color) = (1,0,0,1)
		_N_BY_QD ("N_BY_QD", Float) = 3
		_N_BY_KD ("N_BY_KD", Float) = 0.01
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Blend SrcAlpha OneMinusSrcAlpha
			Cull Off
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _DiffuseTexture, _T_mask;
			float4 _T_mask_ST, _DiffuseTexture_ST;
			float4 _ColorAlpha, _C_BYcolor;
			float _N_mask, _N_BY_KD, _N_BY_QD;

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
				float mask = tex2D(_T_mask, TRANSFORM_TEX(i.uv, _T_mask)).r;
				float threshold = i.color.a * _N_mask;
				// ShaderForge If nodes as compiled: 1 when threshold >= value, else 0
				float outer = step(mask + _N_BY_KD, threshold);
				float inner = step(mask, threshold);
				float edge = inner - outer;
				float body = edge + inner;
				float3 glow = edge * _C_BYcolor.rgb * _N_BY_QD;
				float4 d = tex2D(_DiffuseTexture, TRANSFORM_TEX(i.uv, _DiffuseTexture));
				float3 rgb = (d.rgb * _ColorAlpha.rgb) * i.color.rgb + glow;
				return float4(rgb, body * d.a * _ColorAlpha.a);
			}
			ENDCG
		}
	}
}
