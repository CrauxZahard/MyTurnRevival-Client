// Revival port of the game's "FX/Ice", from the original's GLES2 code (2.1 shaders.bundle; it has no GLES3 programs).
// ShaderForge GrabPass ice: normal-mapped half-Lambert squared (light direction only, no light color/attenuation/shadows,
// as compiled) + Blinn specular (exponent 2^(_Gloss*7+3), * _Specular); base = 2 * _Diffuse.rgb * _Color.rgb blended toward
// lerp(_ColorTop, grabbed screen, _Opacity) by uv.y^2.5, the grab UV pulled toward _Diffuse.rg by _Distort; rim
// (1 - N.V)^(11 - 10*_Rim) * _RimColor * uv.y^2.5 * 2. FORWARD (alpha 1, light dir normalize(_WorldSpaceLightPos0.xyz))
// and FORWARD_DELTA (same color per extra pixel light, dir normalize(lightPos.xyz - worldPos * lightPos.w), alpha 0,
// additive) passes kept; the light keywords are not needed (no variant differs in the color math).
// Not reproduced: CustomEditor "ShaderForgeMaterialInspector" (ShaderForge is not in the project).
// Not exact: the normal map is decoded with UnpackNormal (GLES read it as xyz * 2 - 1, which is what UnpackNormal is there;
// on PC normal-map textures are swizzle-compressed). The grab UV uses ComputeGrabScreenPos (identical to the original's
// ComputeScreenPos on GLES, but correct for the grab texture's orientation on D3D).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/Ice" {
	Properties {
		[HDR] _Color ("Color", Color) = (0.5,0.5,0.5,1)
		_Diffuse ("Diffuse", 2D) = "white" {}
		_Normal ("Normal", 2D) = "bump" {}
		_ColorTop ("ColorTop", Color) = (0.1985294,0.9668356,1,1)
		_Opacity ("Opacity", Range(0, 1)) = 0
		[HideInInspector] _Distort ("Distort", Range(0, 1)) = 0.5
		_Gloss ("Gloss", Range(0, 1)) = 0.4616199
		_Specular ("Specular", Range(0, 4)) = 2.051285
		_Rim ("Rim", Range(0, 1)) = 0.7094017
		[HDR] _RimColor ("RimColor", Color) = (0.5,0.5,0.5,1)
	}

	CGINCLUDE
	#include "UnityCG.cginc"

	sampler2D _Normal, _GrabTexture, _Diffuse;
	float4 _Diffuse_ST, _Normal_ST;
	float4 _Color, _RimColor, _ColorTop;
	float _Distort, _Gloss, _Specular, _Rim, _Opacity;

	struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float2 uv : TEXCOORD0; };
	struct v2f {
		float4 pos : SV_POSITION;
		float2 uv : TEXCOORD0;
		float4 worldPos : TEXCOORD1;
		float3 normalDir : TEXCOORD2;
		float3 tangentDir : TEXCOORD3;
		float3 bitangentDir : TEXCOORD4;
		float4 projPos : TEXCOORD5;
	};

	v2f vert (appdata v) {
		v2f o;
		o.uv = v.uv;
		o.worldPos = mul(unity_ObjectToWorld, v.vertex);
		o.pos = mul(UNITY_MATRIX_VP, o.worldPos);
		o.normalDir = UnityObjectToWorldNormal(v.normal);
		o.tangentDir = normalize(mul((float3x3)unity_ObjectToWorld, v.tangent.xyz));
		o.bitangentDir = normalize(cross(o.normalDir, o.tangentDir) * v.tangent.w);
		o.projPos = ComputeGrabScreenPos(o.pos);
		COMPUTE_EYEDEPTH(o.projPos.z);
		return o;
	}

	float3 iceColor (v2f i, float3 L) {
		float3 n = UnpackNormal(tex2D(_Normal, TRANSFORM_TEX(i.uv, _Normal)));
		float3 N = normalize(n.x * i.tangentDir + n.y * i.bitangentDir + n.z * normalize(i.normalDir));
		float3 V = normalize(_WorldSpaceCameraPos.xyz - i.worldPos.xyz);
		float3 H = normalize(V + L);

		float halfLambert = (max(dot(L, N), 0.0) + 0.5) * 0.5;
		float spec = pow(max(dot(N, H), 0.0), exp2(_Gloss * 7.0 + 3.0)) * _Specular;
		float lighting = halfLambert * halfLambert + spec;

		float3 diffuse = tex2D(_Diffuse, TRANSFORM_TEX(i.uv, _Diffuse)).rgb;
		float2 screenUV = i.projPos.xy / i.projPos.w;
		float2 grabUV = _Distort * (diffuse.rg - screenUV) + screenUV;
		float3 scene = tex2D(_GrabTexture, grabUV).rgb;
		float3 top = _Opacity * (scene - _ColorTop.rgb) + _ColorTop.rgb;
		float3 base = diffuse * _Color.rgb;
		float gradient = pow(i.uv.y, 2.5);
		float3 col = gradient * (top - base * 2.0) + (base + base);
		col += lighting;

		float rim = pow(1.0 - max(dot(N, V), 0.0), _Rim * -10.0 + 11.0);
		return (rim * _RimColor.rgb * gradient) * 2.0 + col;
	}
	ENDCG

	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
		GrabPass { }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			float4 frag (v2f i) : SV_Target { return float4(iceColor(i, normalize(_WorldSpaceLightPos0.xyz)), 1.0); }
			ENDCG
		}

		Pass {
			Name "FORWARD_DELTA"
			Tags { "LightMode"="ForwardAdd" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }
			Blend One One

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma target 3.0
			float4 frag (v2f i) : SV_Target { return float4(iceColor(i, normalize(_WorldSpaceLightPos0.w * -i.worldPos.xyz + _WorldSpaceLightPos0.xyz)), 0.0); }
			ENDCG
		}
	}
	FallBack "Standard"
}
