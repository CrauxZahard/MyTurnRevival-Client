// Revival port of the game's "Effect/CardIncrease_Fx", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// Additive glow: _Glow sampled at (uv + (_Ints, 0)) with its tiling/offset, rgb = _Glow.rgb * _TintColor.rgb * _Glow.a,
// alpha 1, Blend One One (no vertex color). Render states from the original bundle (_states.json).
Shader "Effect/CardIncrease_Fx" {
	Properties {
		_TintColor ("Color", Color) = (1,1,1,1)
		_Glow ("Glow", 2D) = "white" {}
		_Ints ("Ints", Float) = 0
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend One One
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _Glow;
			float4 _Glow_ST;
			float4 _TintColor;
			float _Ints;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float2 uv = float2(_Ints, 0.0) + i.uv;
				float4 tex = tex2D(_Glow, TRANSFORM_TEX(uv, _Glow));
				return float4(tex.a * (tex.rgb * _TintColor.rgb), 1.0);
			}
			ENDCG
		}
	}
}
