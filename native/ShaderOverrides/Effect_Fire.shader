// Revival port of the game's "Effect/Fire", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge fire: two rotated, time-scrolled dissolve textures (R*A) plus a third rotated one weighted by a fresnel
// term and a (1 - v)^_DsvMask_pow mask, run through smoothstep cuts and a levels-remapped _ramp lookup. Custom vertex
// data (TEXCOORD1, lerped from 1 by _Use_costomData): x = color scale, y = softness scale, z = Dsv3 scale, w = mask scale.
// _Cutoff is declared but unused, as in the original. Render states from the original bundle (_states.json).
Shader "Effect/Fire" {
	Properties {
		[MaterialToggle] _Use_costomData ("Use_costomData", Float) = 1
		_DsvTex1 ("DsvTex1", 2D) = "white" {}
		_DsvTex2 ("DsvTex2", 2D) = "white" {}
		_Dsv_offs_u ("Dsv_offs_u", Float) = 1
		_Dsv_offs_v ("Dsv_offs_v", Float) = 0.5
		_Dsv2_offs_u ("Dsv2_offs_u", Float) = 0.5
		_Dsv2_offs_v ("Dsv2_offs_v", Float) = 1
		_DsvMask_pow ("DsvMask_pow", Float) = 2.23
		_Fire_rot ("Fire_rot", Float) = -0.37
		_SofDsv ("SofDsv", Range(0, 1)) = 0.1
		_DsvTex3 ("DsvTex3", 2D) = "white" {}
		_Dsv3_offs_u ("Dsv3_offs_u", Float) = -0.5
		_Dsv3_offs_v ("Dsv3_offs_v", Float) = -2
		_Dsv3 ("Dsv3", Float) = 1
		_Dsv3_rot ("Dsv3_rot", Float) = 0.9
		_ramp ("ramp", 2D) = "white" {}
		_min_levels ("min_levels", Range(-1, 1)) = 1
		_max_levels ("max_levels", Range(-1, 1)) = -0.57
		_mid_levels ("mid_levels", Range(-1, 1)) = -0.02
		_Fre_pow ("Fre_pow", Float) = 1
		_Fre_int ("Fre_int", Float) = 0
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

			sampler2D _DsvTex1, _DsvTex2, _DsvTex3, _ramp;
			float4 _DsvTex1_ST, _DsvTex2_ST, _DsvTex3_ST, _ramp_ST;
			float _Use_costomData, _Dsv_offs_u, _Dsv_offs_v, _Dsv2_offs_u, _Dsv2_offs_v;
			float _min_levels, _max_levels, _mid_levels, _DsvMask_pow, _Fire_rot, _SofDsv;
			float _Dsv3_offs_u, _Dsv3_offs_v, _Dsv3, _Dsv3_rot, _Fre_pow, _Fre_int;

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

			// rotation about (0.5, 0.5) by rot turns (rot * 2pi radians), as ShaderForge's Rotator
			float2 rotate (float2 p, float rot) {
				float a = rot * 6.28318548;
				float s = sin(a), c = cos(a);
				return float2(dot(p, float2(c, s)), dot(p, float2(-s, c))) + 0.5;
			}

			float4 frag (v2f i, float facing : VFACE) : SV_Target {
				float3 n = normalize(i.normal) * (facing > 0 ? 1.0 : -1.0);
				float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
				float fresnel = -_Fre_int * exp2(log2(1.0 - max(dot(n, viewDir), 0.0)) * _Fre_pow) + 1.0;

				float4 cd = _Use_costomData * (i.custom - 1.0) + 1.0;
				float2 p = i.uv - 0.5;

				float2 uv3 = float2(_Dsv3_offs_u, _Dsv3_offs_v) * _Time.y + rotate(p, _Dsv3_rot);
				float2 t3 = tex2D(_DsvTex3, TRANSFORM_TEX(uv3, _DsvTex3)).ra;
				float dsv3 = saturate(t3.y * t3.x * _Dsv3 * cd.z);

				float mask = min(exp2(log2(1.0 - i.uv.y) * _DsvMask_pow), 1.0) * cd.w * i.color.a;
				float base = fresnel * (dsv3 * mask);

				float2 r = rotate(p, _Fire_rot);
				float2 uv1 = float2(_Dsv_offs_u, _Dsv_offs_v) * _Time.y + r;
				float2 uv2 = float2(_Dsv2_offs_u, _Dsv2_offs_v) * _Time.y + r;
				float2 t2 = tex2D(_DsvTex2, TRANSFORM_TEX(uv2, _DsvTex2)).ra;
				float2 t1 = tex2D(_DsvTex1, TRANSFORM_TEX(uv1, _DsvTex1)).ra;
				float n12 = t2.x * (t1.y * t1.x);

				float s = saturate(n12 * t2.y + base);
				s = saturate((s - 0.00999999978) * 1.02040815);
				s = min(s * s * (s * -2.0 + 3.0), 1.0);

				float a = saturate((s * base - 0.00999999978) * (1.0 / (cd.y * _SofDsv)));
				float alpha = a * a * (a * -2.0 + 3.0);

				float lo = _mid_levels + _min_levels;
				float hi = _mid_levels + _max_levels;
				float lv = saturate((s - lo) / (hi - lo + 1.0));
				float3 ramp = tex2D(_ramp, float2(lv, 1.0) * _ramp_ST.xy + _ramp_ST.zw).rgb;
				return float4(ramp * cd.x * i.color.rgb, alpha);
			}
			ENDCG
		}
	}
}
