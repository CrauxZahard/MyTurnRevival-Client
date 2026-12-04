// Revival port of the game's "Sprites/SetToColor", ported from the original's GLES3 code (2.1 shaders.bundle, every keyword variant).
// Sprite that blends towards the vertex colour as the vertex alpha drops (rgb = lerp(vertexColor.rgb, tex.rgb, vertexColor.a),
// vertex colour = v.color * _Color * _RendererColor), discarded where the texture alpha < _Cutoff, output premultiplied with
// the texture alpha. PIXELSNAP_ON snaps to the pixel grid; ETC1_EXTERNAL_ALPHA: alpha = lerp(tex.a, _AlphaTex.r,
// _EnableExternalAlpha) (off by default). Properties, flags, tags and render state as in the original. Nothing left out.
Shader "Sprites/SetToColor" {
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
				half4 t = SampleSprite(i.uv);
				clip(t.a - _Cutoff);
				half k = 1.0 - i.color.a;
				half3 rgb = t.rgb * (1.0 - k) + k * i.color.rgb;
				return half4(rgb * t.a, t.a);
			}
			ENDCG
		}
	}
}
