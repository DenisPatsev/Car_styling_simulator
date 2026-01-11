Shader "Custom/Mobile/CarReflections"
{
    Properties
    {
        [HDR][MainColor] _BodyColor("Body Color", Color) = (1,1,1,1)
        [MainColor] _MetalColor("Metal Color", Color) = (1,1,1,1)
        [MainColor] _PlasticColor("Plastic Color", Color) = (1,1,1,1)

        _ReflectionTex("Reflection Texture", 2D) = "black" {}
        _ReflectionStrength("Reflection Strength", Range(0, 1)) = 1.0
        _Roughness("Roughness", Range(0, 1)) = 0.1
        _MetalRoughness("Metal Roughness", Range(0,1)) = 1

        _ReflectionScale("Reflection Scale", Range(0.1, 3)) = 1.0
        _ReflectionDistortion("Distortion", Range(0, 20)) = 0.05

        _FresnelPower("Fresnel", Range(0, 10)) = 5.0
        _Specular("Specular", Range(0, 1)) = 0.5
        _LightColor("Light color", Color) = (1,1,1,1)
        _Metallic("Metallic", Range(0,1)) = 1

        _LightDirection("Light direction", Vector) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="Geometry"
            "RenderPipeline"="UniversalPipeline"
        }

        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma prefer_hlslcc gles
            #pragma exclude_renderers d3d11_9x
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 worldNormal : TEXCOORD0;
                float3 worldPos : TEXCOORD1;
                float3 worldViewDir : TEXCOORD2;
                float4 vertexColor : COLOR;
            };

            TEXTURE2D(_ReflectionTex);
            SAMPLER(sampler_ReflectionTex);

            float4 _BodyColor, _LightColor;
            float4 _MetalColor;
            float4 _PlasticColor;
            float4 _LightDirection;
            float _ReflectionStrength;
            float _Roughness, _Metallic, _MetalRoughness;
            float _ReflectionScale;
            float _ReflectionDistortion;
            float _FresnelPower;
            float _Specular;

            float2 normalToSphericalUV(float3 normal, float3 viewDir)
            {
                float3 reflectDir = reflect(-viewDir, normal);

                float3 cameraDir = reflectDir;
                cameraDir.x *= -2 * viewDir + 0.05;
                cameraDir.z *= _ReflectionDistortion;
                cameraDir.y = -cameraDir.y;

                float2 horizontal = cameraDir.xz;
                float horizontalLength = length(horizontal);

                float fisheyeAmount = 0.4; // 40% выпуклости
                horizontal = normalize(horizontal) * (horizontalLength * (1.0 + horizontalLength * fisheyeAmount));

                cameraDir.xz = horizontal;
                cameraDir = normalize(cameraDir);

                float lon = atan2(cameraDir.z, cameraDir.x);
                float lat = asin(clamp(cameraDir.y, -0.99, 0.99));

                float2 uv;
                uv.x = 0.5 + lon / (2.0 * PI);
                uv.y = 0.5 + lat / PI;

                uv.x -= 0.05;
                uv.y += 0.05;

                float2 center = float2(0.5, 0.5);
                float2 toCenter = uv - center;
                float dist = length(toCenter);

                float convex = 0.25; // 25% выпуклости
                float2 distortedUV = center + toCenter * (1.0 + dist * convex);

                distortedUV *= _ReflectionScale;

                return distortedUV;
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                VertexPositionInputs positionInputs = GetVertexPositionInputs(IN.positionOS.xyz);
                OUT.positionCS = positionInputs.positionCS;
                OUT.worldPos = positionInputs.positionWS;

                VertexNormalInputs normalInputs = GetVertexNormalInputs(IN.normalOS);
                OUT.worldNormal = normalInputs.normalWS;

                OUT.worldViewDir = GetWorldSpaceViewDir(OUT.worldPos);

                OUT.vertexColor = IN.color;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float3 normal = normalize(IN.worldNormal);

                normal = normalize(normal);

                float3 viewDir = normalize(IN.worldViewDir);

                float3 baseColor = _BodyColor * _LightDirection.w * IN.vertexColor.r + IN.vertexColor.g * _PlasticColor + _MetalColor * IN.vertexColor.b;

                float metallic = saturate(IN.vertexColor.r * _Metallic + IN.vertexColor.b);

                float NdotL = saturate(dot(normal, _LightDirection));

                float3 halfDir = normalize(_LightDirection + viewDir);
                float3 specularColor = lerp(0.04, baseColor, metallic);
                half3 diffuseColor = baseColor * (1 - _Metallic);

                half3 ambient = half3(0.15, 0.15, 0.15) * (1.0 - metallic * 0.5);

                half3 diffuse = _LightColor.rgb * NdotL * diffuseColor;

                float specularTerm = pow(saturate(dot(normal, halfDir)), 32.0) * _Specular;
                half3 specular = _LightColor * specularTerm * specularColor;

                half3 lighting = (ambient + diffuse + specular);
                float fresnel = pow(1.0 - saturate(dot(viewDir, normal)), _FresnelPower);

                float2 reflectionUV = normalToSphericalUV(normal, viewDir);

                float viewInfluence = dot(viewDir, float3(0, 1, 0)) * 0.17;
                reflectionUV.xy += viewInfluence;

                reflectionUV += IN.worldPos.xz * 0.001;

                half3 reflectionColor = SAMPLE_TEXTURE2D(_ReflectionTex, sampler_ReflectionTex, reflectionUV).rgb;

                float reflectionIntensity = _ReflectionStrength;
                reflectionIntensity *= (1.0 - _Roughness);
                
                reflectionIntensity *= saturate(max(1, 1.5 * metallic)) * IN.vertexColor.r;

                baseColor = lerp(baseColor, reflectionColor, fresnel);

                half3 finalColor = baseColor * lighting;

                finalColor = finalColor * (1.0 - reflectionIntensity) +
                    reflectionColor * reflectionIntensity + (IN.vertexColor.b * (reflectionColor + _MetalColor * _MetalRoughness));

                return half4(finalColor, 1.0);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Simple Lit"
}