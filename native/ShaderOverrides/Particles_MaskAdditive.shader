// Revival port of the game's "Particles/MaskAdditive", ported from the original's GLES3 code (2.1 shaders.bundle, every keyword variant).
// Legacy additive particle: 2 * vertex color * _TintColor * _MainTex; SOFTPARTICLES_ON fades vertex alpha by
// saturate(_InvFade * (sceneEyeDepth - eyeDepth)). Drawn only where the stencil equals 1 (fixed Ref 1 Comp Equal in the
// original; the _Stencil*/_ColorMask properties are declared but unused by it). No fog.
// Properties, tags and render state (Blend, ColorMask, ZWrite, Cull, Stencil) as in the original. Nothing left out.
Shader "Particles/MaskAdditive" {
	Properties {
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_MainTex ("Particle Texture", 2D) = "white" {}
		_InvFade ("Soft Particles Factor", Range(0.01, 3)) = 1
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Stencil {
				Ref 1
				Comp Equal
				Pass Keep
				ReadMask 255
				WriteMask 255
			}
			Blend SrcAlpha One
			ColorMask RGB
			Cull Off Lighting Off ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_particles
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			half4 _TintColor;
			float _InvFade;
			UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture);

			struct appdata { float4 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f {
				float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0;
				#ifdef SOFTPARTICLES_ON
				float4 projPos : TEXCOORD2;
				#endif
			};

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				#ifdef SOFTPARTICLES_ON
				o.projPos = ComputeScreenPos(o.pos);
				COMPUTE_EYEDEPTH(o.projPos.z);
				#endif
				o.color = v.color;
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				#ifdef SOFTPARTICLES_ON
				float sceneZ = LinearEyeDepth(SAMPLE_DEPTH_TEXTURE_PROJ(_CameraDepthTexture, UNITY_PROJ_COORD(i.projPos)));
				float fade = saturate(_InvFade * (sceneZ - i.projPos.z));
				i.color.a *= fade;
				#endif
				return 2.0 * i.color * _TintColor * tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
	}
}
