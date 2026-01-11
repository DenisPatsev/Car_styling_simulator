Shader "Custom/WheelBrakeShader"
{
    Properties
    {
        [MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
        [MainColor] _SecondColor("Second Color", Color) = (1, 1, 1, 1)
        _Normalmap("NormalMap", 2D) = "bump"{}
        _NormalScale("Normal scale", Range(0, 10)) = 1
        _Glossiness("Glossiness", Range(0,1)) = 1
        _Metallic("Metallic", Range(0,1)) = 1
        _LightIntensity("LightIntensity", Range(0, 1)) = 1
        _LightDir("LightDir", Vector) = (0,0,0,0)
        _LightColor("Light color", Color) = (1,1,1,1)
        _Ambient("Ambient", Range(0, 1))  = 0.2
        [MainTexture] _BaseMap("Base Map", 2D) = "white"
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float3 normal : NORMAL;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float3 normal : NORMAL;
                float3 worldPos : TEXCOORD1;
            };

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            sampler2D _Normalmap;
            float _NormalScale, _LightIntensity, _Glossiness, _Metallic,_Ambient;
            float _SpecularPower = 32;
            float4 _LightDir, _LightColor;
            float4 _SecondColor;

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float4 _BaseMap_ST;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = TRANSFORM_TEX(IN.uv, _BaseMap);
                OUT.color = IN.color;
                OUT.normal = TransformObjectToWorldNormal(IN.normal);
                OUT.worldPos = mul(unity_ObjectToWorld, IN.positionOS).xyz;
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, IN.uv);
                half3 normalMap = UnpackNormalScale(tex2D(_Normalmap, IN.uv), _NormalScale);
                float3 lightDir = normalize(_LightDir.xyz);
                float3 viewDir = normalize(_WorldSpaceCameraPos - IN.worldPos);
                float3 halfVec = normalize(lightDir + viewDir);
                
                float NdotL = max(_Ambient, dot(normalMap, lightDir)) * _LightIntensity;
                float NdotH = max(0, dot(normalMap, halfVec));
                float specular = pow(NdotH, 16) * _Glossiness;

                float3 diffuseColor = color.rgb * (1 - _Metallic);
                float3 specularColor = lerp(_LightColor.rgb, color.rgb, _Metallic);

                float3 finalColor = diffuseColor * NdotL + specularColor * specular;
                // color += IN.color;
                finalColor *= _BaseColor * IN.color.r + _SecondColor * IN.color.b;
                return float4(finalColor, color.a);
            }
            ENDHLSL
        }
    }
}
