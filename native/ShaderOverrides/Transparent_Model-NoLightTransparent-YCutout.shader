// Revival rewrite of the game's "Transparent/Model-NoLightTransparent-YCutout" from its compiled GLES3 programs (2.1 shaders.bundle).
// Unlit _MainTex * _Color; alpha forced to 0 below world Y = _ModelWorldYPos (the part of the model under the cut line).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "Transparent/Model-NoLightTransparent-YCutout" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_ModelWorldYPos ("Model World Y Pos", Float) = 0
		_Color ("Color", Color) = (1,1,1,1)
	}
	SubShader {
		LOD 100
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Tags { "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _MainTex;
			float4 _MainTex_ST;
			float _ModelWorldYPos;
			float4 _Color;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float3 worldPos : TEXCOORD1; };

			v2f vert (appdata v) {
				v2f o;
				o.uv = TRANSFORM_TEX(v.uv, _MainTex);
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.pos = UnityObjectToClipPos(v.vertex);
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				float4 col = tex2D(_MainTex, i.uv) * _Color;
				col.a = (_ModelWorldYPos < i.worldPos.y) ? col.a : 0.0;
				return col;
			}
			ENDCG
		}
	}
}
