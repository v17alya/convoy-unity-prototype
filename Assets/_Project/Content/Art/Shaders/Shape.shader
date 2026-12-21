// Flat neon shapes built by ShapeMesh. Colour comes from the vertices (HDR, so outlines pass the Bloom threshold)
// times _Tint. uv0.x runs -1..1 across a stroke and fades its edges over one pixel; uv0.y is the distance along the
// stroke and uv0.zw its dash period and dash length, kept in the mesh so every shape shares this one material.
// No LightMode tag: the 2D renderer draws the pass as SRPDefaultUnlit.
Shader "Convoy/Shape"
{
    Properties
    {
        [HDR] _Tint ("Tint", Color) = (1, 1, 1, 1)
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "Shape"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Tint;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float4 color : COLOR;
                float4 uv : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR;
                float4 uv : TEXCOORD0;
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.color = half4(input.color) * _Tint;
                output.uv = input.uv;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half4 color = input.color;

                float across = input.uv.x;
                color.a *= saturate((1.0 - abs(across)) / max(fwidth(across), 1e-5));

                // Branchless, so the derivative stays out of flow control; a period of 0 keeps the stroke solid.
                float along = input.uv.y;
                float period = max(input.uv.z, 1e-5);
                float inPeriod = frac(along / period) * period;
                float edge = max(fwidth(along), 1e-5);
                half dash = saturate((input.uv.w - inPeriod) / edge) * saturate(inPeriod / edge);
                color.a *= input.uv.z > 0.0 ? dash : 1.0;

                return color;
            }
            ENDHLSL
        }
    }
}
