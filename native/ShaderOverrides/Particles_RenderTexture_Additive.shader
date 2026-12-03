// Revival rewrite of the game's "Particles/RenderTexture/Additive" from its compiled GLES3 programs (2.1 shaders.bundle).
// Additive particle for drawing into a render texture that the UI later composites (UI/RenderTexture/ShowParticles):
// color = 2 * vertex color * _TintColor * _MainTex (soft-particle fade on SOFTPARTICLES_ON), and the alpha written is
// multiplied by the color's luminance (0.3, 0.59, 0.11) so the render texture's alpha follows the glow's brightness.
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "Particles/RenderTexture/Additive" {
	Properties {
		_TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_MainTex ("Particle Texture", 2D) = "white" {}
		_InvFade ("Soft Particles Factor", Range(0.01, 3)) = 1
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }

		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
			Blend SrcAlpha One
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
				float4 col = 2.0 * i.color * _TintColor * tex2D(_MainTex, i.uv);
				col.a *= dot(col.rgb, float3(0.3, 0.59, 0.11));
				return col;
			}
			ENDCG
		}
	}
}
