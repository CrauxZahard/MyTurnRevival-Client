// Revival port of the game's "UI/Tex_UV_Move" from its original GLES3 code (2.1 shaders.bundle, every keyword variant, via tools/shader_source.py).
// Same properties, tags and render states (Blend/ZWrite/ZTest/Cull/ColorMask/Stencil from the original pass), so ripped materials work unchanged.
// Nothing of the original left out.
// Opaque wobble: s = sin(uv.x * _F + _Time.x * 4); colour = (tex(uv + _A * s) + tex(uv - 3 * _A * s)) * 0.5.
// The original has no tags and default states (opaque, ZWrite On, Cull Back) and ignores _MainTex_ST; kept as is.
Shader "UI/Tex_UV_Move" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_F ("F", Range(1, 30)) = 10
		_A ("F", Range(0, 0.1)) = 0.01
	}
	SubShader {
		Cull Back
		ZWrite On
		ZTest LEqual
		Blend Off

		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 2.0
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float _F, _A;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.uv = v.uv;
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				float s = sin(i.uv.x * _F + _Time.x * 4.0);
				half4 a = tex2D(_MainTex, _A * s + i.uv);
				half4 b = tex2D(_MainTex, -(s * _A) * 3.0 + i.uv);
				return (b + a) * 0.5;
			}
			ENDCG
		}
	}
}
