// Revival port of the game's "Effect/Trail_L", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// Alpha-blended trail: a noise offset (_noise R*A * _noise_int) scaled by a falloff (1 - u)^_noise_range, U remapped as 3u - 2 and pushed +offset;
// rgb = _MainTex.rgb * _Color.rgb, alpha = saturate((1 - falloff * noise) * _MainTex.a * _Color.a). No vertex color.
// _Cutoff is declared but unused, as in the original. Render states from the original bundle (_states.json).
Shader "Effect/Trail_L" {
	Properties {
		_MainTex ("MainTex", 2D) = "white" {}
		[HDR] _Color ("Color", Color) = (1,1,1,1)
		_noise ("noise", 2D) = "white" {}
		_noise_int ("noise_int", Float) = 0
		_noise_range ("noise_range", Float) = 11
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _noise;
			float4 _MainTex_ST, _noise_ST;
			float4 _Color;
			float _noise_int, _noise_range;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float fall = min(exp2(log2(1.0 - i.uv.x) * _noise_range), 1.0);
				float2 nt = tex2D(_noise, TRANSFORM_TEX(i.uv, _noise)).ra;
				float n = (nt.y * nt.x) * _noise_int;
				float off = n * fall;
				float a = -fall * n + 1.0;
				float2 uv = float2(i.uv.x * 3.0 - 2.0 + off, i.uv.y);
				float4 tex = tex2D(_MainTex, TRANSFORM_TEX(uv, _MainTex));
				return float4(tex.rgb * _Color.rgb, saturate(a * tex.a * _Color.a));
			}
			ENDCG
		}
	}
}
