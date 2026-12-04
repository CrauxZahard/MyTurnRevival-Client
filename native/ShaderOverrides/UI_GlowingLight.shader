// Revival port of the game's "UI/GlowingLight" from its original GLES3 code (2.1 shaders.bundle, every keyword variant, via tools/shader_source.py).
// Same properties, tags and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// Clipping uses the object-space vertex position, as the 2018 original does. Nothing of the original left out.
// UI sprite lit by a rotating mask: mask UV = rot((uv - _MaskUVOffset.xy) / _MaskUVOffset.zw, _LightVelocity.x deg * _Time.x) + 0.5;
// rgb = mask.rgb * _Power * col.rgb, a = mask.a * col.a, col = (tex + _TextureSampleAdd) * vertex colour * _Color (_Color applied
// twice, vertex and fragment, as in the original). UNITY_UI_CLIP_RECT: a *= clip (object-space vertex position);
// UNITY_UI_ALPHACLIP: discard if a < 0.001.
Shader "UI/GlowingLight" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_MaskTex ("Mask Texture", 2D) = "white" {}
		_MaskUVOffset ("Mask UVOffset(center.xy,size.xy)", Vector) = (0.5,0.5,1,1)
		_LightVelocity ("Light Velocity", Vector) = (1,1,1,1)
		_Color ("Tint", Color) = (1,1,1,1)
		_Power ("Power", Float) = 1
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		[Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Stencil {
			Ref [_Stencil]
			Comp [_StencilComp]
			Pass [_StencilOp]
			ReadMask [_StencilReadMask]
			WriteMask [_StencilWriteMask]
		}
		Cull Off
		Lighting Off
		ZWrite Off
		ZTest [unity_GUIZTestMode]
		Blend SrcAlpha OneMinusSrcAlpha
		ColorMask [_ColorMask]

		Pass {
			Name "Default"
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"
			#include "UnityUI.cginc"
			#pragma multi_compile_local _ UNITY_UI_CLIP_RECT
			#pragma multi_compile_local _ UNITY_UI_ALPHACLIP

			sampler2D _MainTex, _MaskTex;
			half4 _Color, _TextureSampleAdd, _MaskUVOffset, _LightVelocity;
			float _Power;
			float4 _ClipRect;

			struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; float4 worldPosition : TEXCOORD1; };

			v2f vert (appdata v) {
				v2f o;
				o.worldPosition = v.vertex;
				o.pos = UnityObjectToClipPos(o.worldPosition);
				o.color = v.color * _Color;
				o.uv = v.uv;
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				float ang = (_LightVelocity.x * 0.0174532924) * _Time.x;
				float s = sin(ang), co = cos(ang);
				float2 p = (i.uv - _MaskUVOffset.xy) / _MaskUVOffset.zw;
				float2 muv = float2(co * p.x - s * p.y, s * p.x + co * p.y) + 0.5;
				half4 m = tex2D(_MaskTex, muv);
				half4 col = (tex2D(_MainTex, i.uv) + _TextureSampleAdd) * i.color * _Color;
				half4 c;
				c.rgb = m.rgb * _Power * col.rgb;
				c.a = m.a * col.a;
				#ifdef UNITY_UI_CLIP_RECT
				c.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
				#endif
				#ifdef UNITY_UI_ALPHACLIP
				clip(c.a - 0.001);
				#endif
				return c;
			}
			ENDCG
		}
	}
}
