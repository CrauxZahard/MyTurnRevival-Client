// Revival port of the game's "FX/Dissolution_Add", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge additive dissolve: threshold = vertex alpha * _N_mask against _MaskTexture.r; the band between mask and
// mask + _N_BY_KD glows with _C_BYcolor * _N_BY_QD; diffuse = _DiffuseTexture.rgb * _DiffuseColor.rgb * tex alpha; everything
// scaled by _DiffuseColor.a (the edge glow term is added twice, as compiled). ShadowCaster pass kept (Offset 1,1, depth only).
// The forward-base lighting variants are dropped (the effect uses no lighting). CustomEditor "ShaderForgeMaterialInspector"
// is dropped (ShaderForge is not in the project).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Dissolution_Add" {
	Properties {
		[HDR] _DiffuseColor ("Diffuse Color", Color) = (0.6985294,0.6985294,0.6985294,1)
		_DiffuseTexture ("Diffuse Texture", 2D) = "white" {}
		_N_mask ("N_mask", Float) = 0.3
		_MaskTexture ("Mask Texture", 2D) = "white" {}
		[HDR] _C_BYcolor ("C_BYcolor", Color) = (1,0,0,1)
		_N_BY_QD ("N_BY_QD", Float) = 3
		_N_BY_KD ("N_BY_KD", Float) = 0.01
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Blend One One
			Cull Off
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _DiffuseTexture, _MaskTexture;
			float4 _MaskTexture_ST, _DiffuseTexture_ST;
			float4 _DiffuseColor, _C_BYcolor;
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
				float mask = tex2D(_MaskTexture, TRANSFORM_TEX(i.uv, _MaskTexture)).r;
				float threshold = i.color.a * _N_mask;
				// ShaderForge If nodes as compiled: 1 when threshold >= value, else 0
				float outer = step(mask + _N_BY_KD, threshold);
				float inner = step(mask, threshold);
				float edge = inner - outer;
				float body = edge + inner;
				float3 glow = edge * _C_BYcolor.rgb * _N_BY_QD;
				float4 d = tex2D(_DiffuseTexture, TRANSFORM_TEX(i.uv, _DiffuseTexture));
				float3 diffuse = d.a * (d.rgb * _DiffuseColor.rgb);
				float3 rgb = _DiffuseColor.a * (diffuse * body + glow) + glow * _DiffuseColor.a;
				return float4(rgb, 1.0);
			}
			ENDCG
		}

		Pass {
			Name "ShadowCaster"
			Tags { "LightMode"="ShadowCaster" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Cull Off
			Offset 1, 1

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_shadowcaster
			#include "UnityCG.cginc"

			struct v2f { V2F_SHADOW_CASTER; };

			v2f vert (appdata_base v) {
				v2f o;
				TRANSFER_SHADOW_CASTER(o)
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				SHADOW_CASTER_FRAGMENT(i)
			}
			ENDCG
		}
	}
	FallBack "Diffuse"
}
