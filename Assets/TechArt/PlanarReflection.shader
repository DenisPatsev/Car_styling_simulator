Shader "Unlit/UnlitWithFakeLighting"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _ReflectionTex ("Reflection tex", 2D) = "white" {}
        _Color ("Color", Color) = (1,1,1,1)
        _LightDirection ("Light Direction", Vector) = (0.5, 0.5, -0.5, 0)
        _LightColor ("Light Color", Color) = (1,1,1,1)
        _AmbientColor ("Ambient Color", Color) = (0.2,0.2,0.2,1)
        _SpecularPower ("Specular Power", Float) = 32.0
        _SpecularIntensity ("Specular Intensity", Float) = 0.5
        _Tiling("Reflection map Tiling", Vector) = (0,0,0,0)
        _ReflectionIntensity("Reflections intensity", Range(0, 5)) = 1
        _Transparency("Transparency", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags
        {
            "RenderType"="Opaque"
            "Queue"="AlphaTest"
        }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 tangent : TANGENT;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 worldPos : TEXCOORD2;
                float3 tangentSpaceLightDir : TEXCOORD3;
                float3 tangentSpaceViewDir : TEXCOORD4;
                float4 screenPos : TEXCOORD5;
                float3 normal : NORMAL;
                float3 viewDir : TEXCOORD6;
            };

            sampler2D _MainTex, _ReflectionTex;
            float4 _MainTex_ST;
            sampler2D _BumpMap;
            float _BumpScale;
            fixed4 _Color;
            float4 _LightDirection;
            fixed4 _LightColor;
            fixed4 _AmbientColor;
            float _SpecularPower;
            float _SpecularIntensity, _ReflectionIntensity, _Transparency;
            float4 _Tiling;
            float3 _worldNormal;

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;

                o.screenPos = ComputeScreenPos(o.vertex);

                float3 worldNormal = UnityObjectToWorldNormal(v.normal);
                float3 worldTangent = UnityObjectToWorldDir(v.tangent.xyz);
                float3 worldBinormal = cross(worldNormal, worldTangent) * v.tangent.w;

                float3x3 TBN = float3x3(worldTangent, worldBinormal, worldNormal);
                float3x3 invTBN = transpose(TBN);

                float3 worldLightDir = normalize(_LightDirection.xyz);
                float3 worldViewDir = normalize(UnityWorldSpaceViewDir(o.worldPos));
                o.viewDir = worldViewDir;

                o.tangentSpaceLightDir = mul(invTBN, worldLightDir);
                o.tangentSpaceViewDir = mul(invTBN, worldViewDir);

                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * _Color;

                float3 lightDir = normalize(i.tangentSpaceLightDir);
                float3 viewDir = normalize(i.tangentSpaceViewDir);

                float NdotL = max(0, dot(_worldNormal, lightDir));
                fixed3 diffuse = _LightColor.rgb * NdotL;

                float3 halfDir = normalize(lightDir + viewDir);
                float NdotH = max(0, dot(_worldNormal, halfDir));
                float specular = pow(NdotH, _SpecularPower) * _SpecularIntensity;

                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                float2 totalUV = float2(screenUV.x * _Tiling.x, screenUV.y * _Tiling.y) + float2(_Tiling.z, _Tiling.w);

                float4 reflection = tex2D(_ReflectionTex, totalUV);
                reflection *= _ReflectionIntensity ;

                fixed3 lighting = _AmbientColor.rgb + diffuse + specular;

                col.rgb *= lighting * reflection;
                col.a *= _Transparency;

                return col;
            }
            ENDCG
        }
    }
    FallBack "Unlit/Color"
}