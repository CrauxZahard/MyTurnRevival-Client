// Revival port of the game's "Sprites/SpriteOutline", ported from the original's GLES3 code (2.1 shaders.bundle, every keyword variant).
// Alpha-tested sprite; where the 5-tap (centre + 4 neighbours at _OffsetUV) average alpha is below _AlphaTreshold the colour
// becomes _EdgeColor, otherwise a flow-light texture (uv * _ST * 1.4, scrolled by _Time.x * _SpeedY in y and _SinTime.x * _SpeedX
// in both) is blended in; then lerp towards the vertex colour by (1 - vertex alpha). The original multiplies rgb by alpha and
// then blends SrcAlpha OneMinusSrcAlpha (alpha applied twice); kept as is. Properties, tags and render state as in the original.
Shader "Sprites/SpriteOutline" {
	Properties {
		[PerRendererData] _MainTex ("Texture", 2D) = "white" {}
		_OffsetUV ("OffsetUV", Range(0, 1)) = 0.1
		_EdgeColor ("EdgeColor", Color) = (1,0,0,1)
		_AlphaTreshold ("Treshold", Range(0, 1)) = 0.5
		_Cutoff ("Cutoff", Range(0, 1)) = 0.2
		_Color ("Tint", Color) = (1,1,1,1)
		_FlowlightTex ("Add Move Texture", 2D) = "white" {}
		_FlowlightColor ("Flowlight Color", Color) = (0,0,0,1)
		_Power ("Power", Float) = 1
		_Alpha ("Alpha", Float) = 1
		_SpeedX ("SpeedX", Float) = 1
		_SpeedY ("SpeedY", Float) = 0
	}
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Cull Off
		ZWrite On
		ZTest LEqual
		Blend SrcAlpha OneMinusSrcAlpha

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _FlowlightTex;
			half4 _FlowlightTex_ST;
			half _OffsetUV, _SpeedX, _SpeedY, _AlphaTreshold, _Cutoff, _Alpha;
			half4 _Color, _EdgeColor, _FlowlightColor;
			float _Power;

			struct appdata { float4 vertex : POSITION; half2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f {
				float4 pos : SV_POSITION;
				half2 uv : TEXCOORD0;
				half2 uvUp : TEXCOORD1; half2 uvLeft : TEXCOORD2; half2 uvDown : TEXCOORD3; half2 uvRight : TEXCOORD4;
				half2 uvFlow : TEXCOORD5;
				half4 color : COLOR;
			};

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.uvUp = v.uv + half2(0, _OffsetUV);
				o.uvLeft = v.uv + half2(-_OffsetUV, 0);
				o.uvDown = v.uv + half2(0, -_OffsetUV);
				o.uvRight = v.uv + half2(_OffsetUV, 0);
				float2 f = TRANSFORM_TEX(v.uv, _FlowlightTex) * 1.4;
				f.y += _Time.x * _SpeedY;
				o.uvFlow = f + _SinTime.x * _SpeedX;
				o.color = v.color * _Color;
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				clip(c.a - _Cutoff);
				half around = tex2D(_MainTex, i.uvUp).a + tex2D(_MainTex, i.uvLeft).a + tex2D(_MainTex, i.uvDown).a + tex2D(_MainTex, i.uvRight).a;
				half avg = (c.a + around) * 0.2;
				float4 flow = tex2D(_FlowlightTex, i.uvFlow) * _Power;
				half fa = flow.a * _Alpha;
				half3 rgb = c.rgb * (1.0 - fa) + fa * (flow.rgb * _FlowlightColor.rgb);
				rgb = avg < _AlphaTreshold ? _EdgeColor.rgb : rgb;
				half k = 1.0 - i.color.a;
				rgb = rgb * (1.0 - k) + k * i.color.rgb;
				return half4(rgb * c.a, c.a);
			}
			ENDCG
		}
	}
}
