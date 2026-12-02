// Minimal stand-in for spine-unity's "Spine/Skeleton" (premultiplied alpha, vertex colour), same properties.
// Used by the login KV skeleton, which Revival.Game.KvSkeleton (Assets/Game/Revival/Spine) draws in place of spine-unity.
Shader "Spine/Skeleton" {
	Properties {
		_Cutoff ("Shadow alpha cutoff", Range(0, 1)) = 0.1
		[NoScaleOffset] _MainTex ("Main Texture", 2D) = "black" {}
		[Toggle(_STRAIGHT_ALPHA_INPUT)] _StraightAlphaInput ("Straight Alpha Texture", Float) = 0
		[HideInInspector] _StencilRef ("Stencil Reference", Float) = 1
		[HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
		Stencil { Ref [_StencilRef] Comp [_StencilComp] Pass Keep }
		Blend One OneMinusSrcAlpha
		Cull Off ZWrite Off Lighting Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma shader_feature _ _STRAIGHT_ALPHA_INPUT
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
			v2f vert (appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; o.color = v.color; return o; }
			fixed4 frag (v2f i) : SV_Target {
				fixed4 c = tex2D(_MainTex, i.uv);
				#if defined(_STRAIGHT_ALPHA_INPUT)
				c.rgb *= c.a;
				#endif
				return c * i.color;
			}
			ENDCG
		}
	}
}
