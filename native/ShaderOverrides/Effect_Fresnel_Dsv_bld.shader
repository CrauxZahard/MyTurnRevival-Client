// Revival port of the game's "Effect/Fresnel_Dsv_bld", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// Alpha-blended ShaderForge effect: 2 * _MainTex * vertex color * _TintColor, lerped toward _Fresnel_col by a
// (1 - |N.V|)^_Fresnel rim times the scrolled _FresnelTex (R*A); smoothstep dissolve on _DsvTex (R*A, optionally
// reversed) with a soft edge (_SoftDsv) and a colored outline band (_DsvOutline / _DsvOutlineColor). Custom vertex data
// (TEXCOORD1, lerped from 1 by _Use_costomData): x = fresnel strength, y = fresnel power scale, z = dissolve amount,
// w = outline width scale and (with _costomData_Dsv_offs) the dissolve scroll time instead of _Time.y.
// _Cutoff is declared but unused, as in the original. Render states from the original bundle (_states.json).
Shader "Effect/Fresnel_Dsv_bld" {
	Properties {
		[MaterialToggle] _Use_costomData ("Use_costomData", Float) = 1
		_MainTex ("MainTex", 2D) = "white" {}
		[HDR] _TintColor ("Color", Color) = (0.5,0.5,0.5,0.5)
		_FresnelTex ("FresnelTex", 2D) = "white" {}
		_Fresnel_col ("Fresnel_col", Color) = (1,1,1,0)
		_Fresnel ("Fresnel", Float) = 1
		_Fre_U_offs ("Fre_U_offs", Float) = 0
		_Fre_V_offs ("Fre_V_offs", Float) = 0
		_DsvTex ("DsvTex", 2D) = "white" {}
		[MaterialToggle] _Dsv_reverse ("Dsv_reverse", Float) = 0
		_Dsv ("Dsv", Range(0, 1)) = 1
		_SoftDsv ("SoftDsv", Range(0, 1)) = 0
		_DsvOutline ("DsvOutline", Range(0, 0.5)) = 0
		[HDR] _DsvOutlineColor ("DsvOutlineColor", Color) = (1,1,1,1)
		[MaterialToggle] _costomData_Dsv_offs ("costomData_Dsv_offs", Float) = 0
		_Dsv_offs_u ("Dsv_offs_u", Float) = 0
		_Dsv_offs_v ("Dsv_offs_v", Float) = 0
		[HideInInspector] _Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		[Enum(Two Sided,0,Back,1,Front,2)] _RenderFaces ("Render Faces", Float) = 0
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		Pass {
			Name "FORWARD"
			Tags { "IgnoreProjector"="True" "LightMode"="ForwardBase" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend SrcAlpha OneMinusSrcAlpha
			ZWrite Off
			Cull [_RenderFaces]

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"

			sampler2D _MainTex, _FresnelTex, _DsvTex;
			float4 _MainTex_ST, _FresnelTex_ST, _DsvTex_ST;
			float4 _TintColor, _Fresnel_col, _DsvOutlineColor;
			float _Fresnel, _Dsv, _DsvOutline, _SoftDsv, _Fre_U_offs, _Fre_V_offs;
			float _Dsv_reverse, _Use_costomData, _Dsv_offs_u, _Dsv_offs_v, _costomData_Dsv_offs;

			struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; float4 custom : TEXCOORD1; float4 color : COLOR; };
			struct v2f {
				float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 custom : TEXCOORD1;
				float4 worldPos : TEXCOORD2; float3 normal : TEXCOORD3; float4 color : COLOR;
			};

			v2f vert (appdata v) {
				v2f o;
				o.worldPos = mul(unity_ObjectToWorld, v.vertex);
				o.pos = mul(UNITY_MATRIX_VP, float4(o.worldPos.xyz, 1.0));
				o.uv = v.uv;
				o.custom = v.custom;
				o.normal = UnityObjectToWorldNormal(v.normal);
				o.color = v.color;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float4 cd = _Use_costomData * (i.custom - 1.0) + 1.0;

				// dissolve
				float t = _costomData_Dsv_offs * (cd.w - _Time.y) + _Time.y;
				float2 dsvUV = float2(_Dsv_offs_u, _Dsv_offs_v) * t + i.uv;
				float2 dt = tex2D(_DsvTex, TRANSFORM_TEX(dsvUV, _DsvTex)).ra;
				float d = dt.y * dt.x;
				d = _Dsv_reverse * (d * -2.0 + 1.0) + d;

				float k = (1.0 - _Dsv) * 2.0;
				float e0 = k * (1.0 - cd.z) - 1.0;           // dissolve threshold
				float e1 = _DsvOutline * cd.w + e0;          // outline threshold
				float lo = 0.5 - _SoftDsv, hi = _SoftDsv + 0.5;
				float2 s = saturate(float2(d - (e0 + lo), d - (e1 + lo)) * (1.0 / ((float2(e0, e1) + hi) - (float2(e0, e1) + lo))));
				s = min(s * s * (s * -2.0 + 3.0), 1.0);
				float outline = saturate((s.x - s.y) * _DsvOutlineColor.a);

				// fresnel
				float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
				float nv = -abs(dot(normalize(i.normal), viewDir)) + 1.0;
				float fre = exp2(log2(nv) * (cd.y * _Fresnel)) * _Fresnel_col.a;
				float2 freUV = _Time.y * float2(_Fre_U_offs, _Fre_V_offs) + i.uv;
				float2 ft = tex2D(_FresnelTex, TRANSFORM_TEX(freUV, _FresnelTex)).ra;
				float f = saturate(cd.x * (ft.y * ft.x) * fre);

				float4 col = tex2D(_MainTex, TRANSFORM_TEX(i.uv, _MainTex)) * i.color * _TintColor;
				float3 c2 = col.rgb + col.rgb;
				float3 rgb = f * (-col.rgb * 2.0 + _Fresnel_col.rgb) + c2;
				rgb = outline * (_DsvOutlineColor.rgb - rgb) + rgb;
				return float4(rgb, dot(col.aa, s.xx));
			}
			ENDCG
		}
	}
}
