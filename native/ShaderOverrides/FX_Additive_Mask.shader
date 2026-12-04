// Revival port of the game's "FX/Additive Mask", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// Additive particle: 2 * vertex color * _TintColor * _MainTex, with _MainTex alpha multiplied by _Mask.r. Keyword sets
// MESH/BILLBOARD, MIRROR_OFF/MIRROR_ON, SCALE_OFF/SCALE_ON as in the original: with SCALE_ON the world position is scaled
// about _Center by _Scale (MIRROR_ON first reflects it about _Center: xz across the plane with normal _Normal, y negated);
// BILLBOARD then takes the vertex through the script-set global _Camera2World instead of unity_ObjectToWorld. With
// SCALE_OFF all variants are the plain mesh transform, exactly as the original compiled them. The two fallback subshaders
// (the original's fixed-function ones) are kept as equivalent CG passes.
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Additive Mask" {
	Properties {
		[HDR] _TintColor ("Tint Color", Color) = (0.5,0.5,0.5,0.5)
		_MainTex ("Particle Texture", 2D) = "white" {}
		_Mask ("Mask ( R Channel )", 2D) = "white" {}
		[HideInInspector] _Center ("Center", Vector) = (0,0,0,1)
		[HideInInspector] _Scale ("Scale", Vector) = (1,1,1,1)
		[HideInInspector] _Normal ("Normal", Vector) = (0,0,1,0)
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha One
			Cull Off Lighting Off ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile MESH BILLBOARD
			#pragma multi_compile MIRROR_OFF MIRROR_ON
			#pragma multi_compile SCALE_OFF SCALE_ON
			#include "UnityCG.cginc"

			sampler2D _MainTex, _Mask;
			float4 _MainTex_ST, _Mask_ST;
			half4 _TintColor;
			float4 _Center, _Scale, _Normal;
			float4x4 _Camera2World;

			struct appdata { float4 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; float2 uvMask : TEXCOORD1; };

			v2f vert (appdata v) {
				v2f o;
				#if defined(SCALE_ON)
					#if defined(BILLBOARD)
					float3 world = mul(_Camera2World, v.vertex).xyz;
					#else
					float3 world = mul(unity_ObjectToWorld, v.vertex).xyz;
					#endif
					#if defined(MIRROR_ON)
					float3 p = _Center.xyz - world;
					float d = dot(p, _Normal.xyz);
					d = d + d;
					float3 r;
					r.xz = _Normal.xz * (-d) + p.xz;
					r.y = -p.y;
					world = r * _Scale.xyz + _Center.xyz;
					#else
					world = (world - _Center.xyz) * _Scale.xyz + _Center.xyz;
					#endif
					o.pos = mul(UNITY_MATRIX_VP, float4(world, 1.0));
				#else
					o.pos = UnityObjectToClipPos(v.vertex);
				#endif
				o.color = v.color;
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.uvMask = TRANSFORM_TEX(v.uv, _Mask);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				half4 col = tex2D(_MainTex, i.uv);
				col.a *= tex2D(_Mask, i.uvMask).r;
				return (i.color + i.color) * _TintColor * col;
			}
			ENDCG
		}
	}
	// Fallback 1 (originally fixed function): constant * primary, then texture * previous DOUBLE.
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha One
			Cull Off Lighting Off ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			half4 _TintColor;

			struct appdata { float3 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD1; };

			v2f vert (appdata v) {
				v2f o;
				o.color = saturate(v.color);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				half4 col = i.color * _TintColor * tex2D(_MainTex, i.uv);
				return col + col;
			}
			ENDCG
		}
	}
	// Fallback 2 (originally fixed function): texture * primary.
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }

		Pass {
			Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
			Blend SrcAlpha One
			Cull Off Lighting Off ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;

			struct appdata { float3 vertex : POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.color = saturate(v.color);
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				return tex2D(_MainTex, i.uv) * i.color;
			}
			ENDCG
		}
	}
}
