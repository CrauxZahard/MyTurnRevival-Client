// Revival port of the game's "UI/SpriteCutAngle" from its original GLES3 code (2.1 shaders.bundle, every keyword variant, via tools/shader_source.py).
// Same properties, tags and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// Clipping uses the object-space vertex position, as the 2018 original does. Nothing of the original left out.
// UI sprite cut along a line at _Angle degrees that sweeps with _Value, faded over _FadeValue; _IsRevert picks the side.
// _SpriteRect = sprite rect in atlas UV (xy offset, zw size). No _TextureSampleAdd (the original has none).
// a < 0 -> 0, else UNITY_UI_CLIP_RECT: a * clip; UNITY_UI_ALPHACLIP: discard if a < 0.001.
Shader "UI/SpriteCutAngle" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_IsRevert ("IsRevert", Float) = 0
		_Angle ("Angle", Float) = 30
		_FadeValue ("FadeValue", Range(0, 1)) = 0
		_Value ("Value", Range(0, 1)) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
		_SpriteRect ("_SpriteRect", Vector) = (0,0,0,0)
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

			sampler2D _MainTex;
			half4 _Color;
			float4 _SpriteRect, _ClipRect;
			float _Value, _Angle, _FadeValue, _IsRevert;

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
				float2 p = float2(0.0, 1.0) - (i.uv - _SpriteRect.xy) / _SpriteRect.zw;
				float ang = _Angle * 0.0174532924;
				float s = sin(ang), co = cos(ang);
				float d = p.x * co - p.y * s;
				float k = -s - co;
				float d1 = k * _Value - d;
				float d2 = -k * _Value + d;
				half4 c = tex2D(_MainTex, i.uv) * i.color;
				float a1 = d1 < _FadeValue ? d1 / _FadeValue * c.a : c.a;
				float a2 = d2 < -_FadeValue ? d2 / _FadeValue * c.a : c.a;
				half a = _IsRevert < 0.5 ? a1 : a2;
				#ifdef UNITY_UI_CLIP_RECT
				c.a = a < 0.0 ? 0.0 : a * UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
				#else
				c.a = a < 0.0 ? 0.0 : a;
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
