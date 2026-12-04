// Revival port of the game's "FX/ADD", from the original's GLES3 code (2.1 shaders.bundle; checked against it, every variant).
// ShaderForge additive effect: c = 2 * vertex rgb * vertex a * _color.a * (_tex premultiplied by its alpha) * _color.rgb,
// times (tex alpha * vertex alpha); while _AnimatiorPercent > 0.1 the result is blended toward the hit color
// (_HitColor * _HitColor.a * _AnimatiorPercent * _HitColorPower) by its luminance (0.3, 0.59, 0.11).
// The forward-base lighting variants are dropped (the effect uses no lighting). CustomEditor "ShaderForgeMaterialInspector"
// is dropped (ShaderForge is not in the project).
// Render states (Blend, ColorMask, ZWrite, Cull, Stencil) as read from the original bundle.
Shader "FX/ADD" {
	Properties {
		_tex ("tex", 2D) = "white" {}
		[HDR] _color ("color", Color) = (0.5,0.5,0.5,1)
		_AnimatiorPercent ("AnimatiorPercent", Float) = 0
		_HitColor ("HitColor", Color) = (1,0,0,1)
		_HitColorPower ("HitColorPower", Float) = 2
	}
	SubShader {
		Tags { "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" }

		Pass {
			Name "FORWARD"
			Tags { "LightMode"="ForwardBase" "IgnoreProjector"="True" "Queue"="Transparent" "RenderType"="Transparent" "ShadowSupport"="True" }
			Blend One One
			Cull Off
			ZWrite Off

			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"

			sampler2D _tex;
			float4 _tex_ST;
			float4 _color;
			float _AnimatiorPercent;
			float4 _HitColor;
			float _HitColorPower;

			struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
			struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };

			v2f vert (appdata v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.uv = v.uv;
				o.color = v.color;
				return o;
			}

			float4 frag (v2f i) : SV_Target {
				float3 hit = (_AnimatiorPercent * _HitColorPower) * _HitColor.rgb * _HitColor.a;
				float4 t = tex2D(_tex, TRANSFORM_TEX(i.uv, _tex));
				t.rgb *= t.a;
				float alpha = t.a * i.color.a;
				float3 c = i.color.rgb * i.color.a * _color.a * (t.rgb * _color.rgb);
				c = (c + c) * alpha;
				float lum = dot(c, float3(0.3, 0.59, 0.11));
				float3 hitCol = c * (1.0 - lum) + hit * lum;
				return float4((0.1 < _AnimatiorPercent) ? hitCol : c, alpha * _color.a);
			}
			ENDCG
		}
	}
}
