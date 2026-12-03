
Shader "Custom/Water"
{
    Properties
    {
        [Toggle(_BOOLEAN)] _Boolean ("Boolean", Float) = 1

        _myDiffuse ("Diffuse Texture", 2D) = "white" {}
        _myBump ("Bump Texture", 2D) = "bump" {}
        _mySlider ("Bump Amount", Range(0,2)) = 0.5
        _speed ("Scroll Speed", Float) = 0.1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma shader_feature_local _BOOLEAN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                float4 tangentOS : TANGENT;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 normalWS : TEXCOORD1;
                float3 tangentWS : TEXCOORD2;
                float2 uv : TEXCOORD0;
                float3 bitangentWS : TEXCOORD3;
                float3 viewDirWS : TEXCOORD4;
            };

            TEXTURE2D(_myDiffuse);
            SAMPLER(sampler_myDiffuse);
            TEXTURE2D(_myBump);
            SAMPLER(sampler_myBump);

            CBUFFER_START(UnityPerMaterial)
                float _mySlider;
                float4 _myBump_ST;
                float _speed;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);

                OUT.normalWS = normalize(TransformObjectToWorldNormal(IN.normalOS));
                OUT.tangentWS = normalize(TransformObjectToWorldDir(IN.tangentOS.xyz));
                OUT.bitangentWS = cross(OUT.normalWS, OUT.tangentWS) * IN.tangentOS.w;

                float3 worldPosWS = TransformObjectToWorld(IN.positionOS.xyz);
                OUT.viewDirWS = normalize(GetCameraPositionWS() - worldPosWS);

                OUT.uv = TRANSFORM_TEX(IN.uv, _myBump);

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_myDiffuse, sampler_myDiffuse, IN.uv);

                #if defined(_BOOLEAN)

                    float2 scrolledUV = IN.uv + _Time.y * _speed;
                    half3 normalTS = UnpackNormal(SAMPLE_TEXTURE2D(_myBump, sampler_myBump, scrolledUV));

                    normalTS.xy *= _mySlider;

                    half3x3 TBN = half3x3(IN.tangentWS, IN.bitangentWS, IN.normalWS);
                    half3 normalWS = normalize(mul(normalTS, TBN));

                    Light mainLight = GetMainLight();
                    half3 lightDirWS = normalize(mainLight.direction);
                    half NdotL = saturate(dot(normalWS, lightDirWS));

                    half3 ambient = SampleSH(normalWS);
                    half3 diffuse = albedo.rgb * (NdotL * mainLight.color + ambient);

                    return half4(diffuse, albedo.a);

                #else

                    return albedo;

                #endif
            }
            ENDHLSL
        }
    }
}
