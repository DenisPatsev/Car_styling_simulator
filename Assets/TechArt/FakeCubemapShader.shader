Shader "Custom/MobileFakeReflection"
{
    Properties
    {
        [MainTexture] _MainTex ("Texture", 2D) = "white" {}
        [MainColor] _BodyColor ("Body Color", Color) = (1,1,1,1)
        _PlasticColor("Plastic Color", Color) = (1,1,1,1)
        _MetalColor("Metal Color", Color) = (1,1,1,1)
        _ReflectionTex ("Reflection", 2D) = "black" {}
        _ReflectionAmount ("Reflection Amount", Range(0,1)) = 0.3
        _Metallic("Metallic", Range(0, 1)) = 0
    }
    
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 100
        
        Pass
        {
            Name "FORWARD"
            Tags {  }
            
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #pragma target 2.0
            
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : NORMAL;
                float4 color : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float3 normal : TEXCOORD2;
                float3 viewDir : TEXCOORD3;
                float4 color : COLOR;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            sampler2D _ReflectionTex;
            fixed4 _MetalColor, _BodyColor, _PlasticColor;
            half _ReflectionAmount;
            float _Metallic;
            
            float2 UltraFastReflectionUV(float3 normal, float3 viewDir)
            {
                float u = normal.x * -0.5 + 0.5;
                float v = normal.z * 0.5 + 0.5;
                
                u += viewDir.x * 0.1;
                v += viewDir.z * 0.1;
                
                return saturate(float2(u, v));
            }
            
            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.viewDir = normalize(_WorldSpaceCameraPos.xyz - mul(unity_ObjectToWorld, v.vertex).xyz);
                o.color = v.color;
                
                return o;
            }
            
            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                float3 lightDir = normalize(_WorldSpaceLightPos0.xyz);
                float NDotL = max(0.0, dot(i.normal, lightDir));
                fixed3 lighting = NDotL * _LightColor0.rgb + unity_AmbientSky.rgb;
                
                float2 reflectionUV = UltraFastReflectionUV(i.normal, i.viewDir);
                fixed3 reflection = tex2D(_ReflectionTex, reflectionUV).rgb;
                
                col.rgb *= lighting;
                col.rgb += (1 - _Metallic) + reflection * _ReflectionAmount;
                col.rgb *= _BodyColor * i.color.r + _PlasticColor * i.color.g + _MetalColor * i.color.b;
                
                return col;
            }
            ENDCG
        }
    }
    
    FallBack "Mobile/VertexLit"
}