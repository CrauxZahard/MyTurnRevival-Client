// Revival port of the game's "Sprites/CutOut-Blend", ported from the original's GLES3 code (2.1 shaders.bundle, every keyword variant).
// Sprites-Default variant: c = tex * (vertex colour * _Color * _RendererColor), discarded where c.a < _Cutoff, output
// premultiplied (rgb * a) with Blend One OneMinusSrcAlpha, ZWrite On. PIXELSNAP_ON snaps the clip position to the pixel grid;
// ETC1_EXTERNAL_ALPHA takes alpha from lerp(tex.a, _AlphaTex.r, _EnableExternalAlpha) - off by default, the texture's own
// alpha is used. _Flip is declared but unused, as in the original. Properties, flags, tags and render state as in the original.
Shader "Sprites/CutOut-Blend" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Tint", Color) = (1,1,1,1)
		[MaterialToggle] PixelSnap ("Pixel snap", Float) = 0
		[HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
		[HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
		[PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
		[PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
		_Cutoff ("Cutoff", Range(0, 1)) = 0.2
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Cull Off
		ZWrite On
		ZTest LEqual
		Blend One OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#pragma multi_compile _ PIXELSNAP_ON
			#pragma multi_compile _ ETC1_EXTERNAL_ALPHA
			#include "UnityCG.cginc"

			sampler2D _MainTex, _AlphaTex;
			fixed4 _Color, _RendererColor;
			float _EnableExternalAlpha;
			half _Cutoff;

			struct appdata { float4 vertex : POSITION; float4 color : COLOR; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; half4 color : COLOR; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				#ifdef PIXELSNAP_ON
				o.pos = UnityPixelSnap(o.pos);
				#endif
				o.color = v.color * _Color * _RendererColor;   // _Flip is declared but unused, as in the original
				o.uv = v.uv;
				return o;
			}

			// UnitySprites SampleSpriteTexture: alpha = lerp(tex.a, alphaTex.r, _EnableExternalAlpha)
			half4 SampleSprite (float2 uv) {
				half4 c = tex2D(_MainTex, uv);
				#ifdef ETC1_EXTERNAL_ALPHA
				c.a = lerp(c.a, tex2D(_AlphaTex, uv).r, _EnableExternalAlpha);
				#endif
				return c;
			}

			half4 frag (v2f i) : SV_Target {
				half4 c = SampleSprite(i.uv) * i.color;
				clip(c.a - _Cutoff);
				c.rgb *= c.a;
				return c;
			}
			ENDCG
		}
	}
}
