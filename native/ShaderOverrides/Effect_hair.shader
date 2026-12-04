// Revival port of the game's "Effect/hair", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// Alpha-blended hair sway: _MainTex sampled at uv + (2 * _noise.r * _noise_mask.r * _noise_int - 1), where _noise
// scrolls by _Time.y * _noise_speed; output is the texture's color and alpha unchanged. _Cutoff is declared but unused,
// as in the original. Back-face culled. Render states from the original bundle (_states.json).
Shader "Effect/hair" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		_noise_mask ("noise_mask", 2D) = "white" {}
		_noise ("noise", 2D) = "white" {}
		_noise_speed ("noise_speed", Range(-1, 1)) = 0
		_noise_int ("noise_int", Range(-1, 1)) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Back

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _noise_mask, _noise;
			float4 _MainTex_ST, _noise_mask_ST, _noise_ST;
			float _noise_speed, _noise_int;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float2 nUV = _Time.y * _noise_speed + i.uv;
				float n = tex2D(_noise, TRANSFORM_TEX(nUV, _noise)).r;
				float m = tex2D(_noise_mask, TRANSFORM_TEX(i.uv, _noise_mask)).r;
				float off = dot(float2(m * n, m * n), float2(_noise_int, _noise_int)) - 1.0;
				float2 uv = off + i.uv;
				return tex2D(_MainTex, TRANSFORM_TEX(uv, _MainTex));
			}
			ENDCG
		}
	}
}
