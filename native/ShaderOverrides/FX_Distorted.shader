// Revival port of the game's "FX/Distorted", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge GrabPass heat-haze: the screen behind is sampled at screen UV + (normal map xy, read at mip _node_8387)
// * vertex alpha * _node_6810, and darkened by (1 - _node_3659); alpha 1. _Cutoff is declared but unused, as in the original.
// The vertex stage's unused world normal/tangent/binormal outputs and the forward-base lighting variants are dropped (the
// effect uses no lighting). CustomEditor "ShaderForgeMaterialInspector" is dropped (ShaderForge is not in the project).
// Not exact: the normal map is decoded with UnpackNormal (GLES read it as plain xy * 2 - 1, which is what UnpackNormal is
// there; on PC normal-map textures are swizzle-compressed). The grab UV uses ComputeGrabScreenPos (identical to the
// original's ComputeScreenPos on GLES, but correct for the grab texture's orientation on D3D).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Distorted" {
	Properties {
		_node_6930 ("node_6930", 2D) = "bump" {}
		_node_3659 ("node_3659", Float) = 0
		_node_8387 ("node_8387", Range(0, 6)) = 0.6666667
		_node_6810 ("node_6810", Range(0, 1)) = 0.2
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		GrabPass { }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Blend One OneMinusSrcAlpha
			Cull Off
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"

			sampler2D _node_6930;
			float4 _node_6930_ST;
			float _node_3659, _node_8387, _node_6810;
			sampler2D _GrabTexture;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; float4 projPos : TEXCOORD5; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				o.projPos = ComputeGrabScreenPos(o.pos);
				COMPUTE_EYEDEPTH(o.projPos.z);
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float2 offset = UnpackNormal(tex2Dlod(_node_6930, float4(TRANSFORM_TEX(i.uv, _node_6930), 0, _node_8387))).xy;
				float2 sceneUV = offset * (i.color.a * _node_6810) + i.projPos.xy / i.projPos.w;
				float3 scene = tex2D(_GrabTexture, sceneUV).rgb;
				return float4(_node_3659 * (-scene) + scene, 1.0);
			}
			ENDCG
		}
	}
}
