// Revival port of the game's "UI/UVMoving-Add" from its original GLES3 code (2.1 shaders.bundle, every keyword variant, via tools/shader_source.py).
// Same properties, tags and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// Clipping uses the object-space vertex position, as the 2018 original does. Nothing of the original left out.
// Additive UI sprite whose UV slides from (_XBeginOffset,_YBeginOffset) to (_XEndOffset,_YEndOffset) (in units of the sprite
// size _SpriteRect.zw) as the vertex alpha goes 0 -> 1; texels shifted outside _SpriteRect are cut. The vertex alpha is only
// the progress: output alpha = texture alpha (* clip rect under UNITY_UI_CLIP_RECT); UNITY_UI_ALPHACLIP: discard if a < 0.001.
Shader "UI/UVMoving-Add" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		_XBeginOffset ("XBeginOffset", Float) = 0
		_YBeginOffset ("YBeginOffset", Float) = 0
		_XEndOffset ("XEndOffset", Float) = 1
		_YEndOffset ("YEndOffset", Float) = 1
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
		Blend SrcAlpha One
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
			float _XBeginOffset, _YBeginOffset, _XEndOffset, _YEndOffset;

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
				float2 off = float2(_XBeginOffset, _YBeginOffset) * (1.0 - i.color.a) + i.color.a * float2(_XEndOffset, _YEndOffset);
				float2 uv = i.uv - off * _SpriteRect.zw;
				float2 local = uv - _SpriteRect.xy;
				half4 t = tex2D(_MainTex, uv);
				bool outside = local.x < 0.0 || _SpriteRect.z < local.x || _SpriteRect.w < local.y || local.y < 0.0;
				half4 c;
				c.rgb = t.rgb * i.color.rgb;
				c.a = (outside ? 0.0 : 1.0) * t.a;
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
