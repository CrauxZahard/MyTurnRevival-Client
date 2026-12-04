// Revival port of the game's "Transparent/Model-NoLightTransparent-YCutout-OutLine", ported from the original's GLES3 code (2.1 shaders.bundle, every keyword variant).
// Pass "OutLine": front-face-culled hull, vertices pushed along the object-space normal by _EdgeThickness, clip-space z
// biased by _DepthBias, flat _OutLineColor; pass "ModelPass": unlit _MainTex * _Color. Both force alpha to 0 where world
// Y <= _ModelWorldYPos (the Y test uses the un-extruded world position, as in the original).
// Platform adaptation: the original adds _DepthBias to GL clip z (range -w..w), which moves window depth back by
// 0.5 * _DepthBias / w. On reversed-Z platforms (D3D11/12, Metal, Vulkan; clip z range w..0) the same depth offset is
// z -= 0.5 * _DepthBias, which is what is done there; on OpenGL the original's z += _DepthBias is kept.
// Properties, tags and render state as in the original.
Shader "Transparent/Model-NoLightTransparent-YCutout-OutLine" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_ModelWorldYPos ("Model World Y Pos", Float) = 0
		_Color ("Color", Color) = (1,1,1,1)
		_OutLineColor ("OutLineColor", Color) = (0,0,0,1)
		_EdgeThickness ("_EdgeThickness", Float) = 1
		_DepthBias ("DepthBias", Float) = 0.00012
	}
	SubShader {
		LOD 100
		Tags { "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Name "OutLine"
			Tags { "Queue"="Transparent" "RenderType"="Transparent" }
			Cull Front
			Blend SrcAlpha OneMinusSrcAlpha

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			float _DepthBias;
			float _EdgeThickness;
			float4 _OutLineColor;
			float _ModelWorldYPos;

			struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; };
			struct v2f { float4 pos : SV_POSITION; float3 worldPos : TEXCOORD0; };

			v2f vert (appdata v) {
				v2f o;
				o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
				float3 extruded = v.normal * _EdgeThickness + v.vertex.xyz;
				o.pos = mul(UNITY_MATRIX_VP, mul(unity_ObjectToWorld, float4(extruded, 1.0)));
				#if defined(UNITY_REVERSED_Z)
				o.pos.z -= 0.5 * _DepthBias;
				#else
				o.pos.z += _DepthBias;
				#endif
				return o;
			}

			half4 frag (v2f i) : SV_Target {
				float4 col;
				col.rgb = _OutLineColor.rgb;
				col.a = (_ModelWorldYPos < i.worldPos.y) ? _OutLineColor.a : 0.0;
				return col;
			}
			ENDCG
		}

		Pass {
			Name "ModelPass"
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
