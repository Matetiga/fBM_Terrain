Shader "Custom/TerrainWaterShader"
{
    Properties
    {
        _Color ("Color", Color) = (1,1,1,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0


        // Variables passed from terrain system
        _WaterLevel("Water Level", Float) = 0.0
        _DeepWaterColor("Deep Water Color", Color) = (0.2,0.35,0.5,1)
        _ShallowWaterColor("Shallow Water Color", Color) = (0.5, 0.8, 1.0, 1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Standard fullforwardshadows

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
        };

        half _Glossiness;
        half _Metallic;
        fixed4 _Color;
        float _WaterLevel;
        float4 _DeepWaterColor;
        float4 _ShallowWaterColor;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            fixed4 terrainColor = tex2D(_MainTex, IN.uv_MainTex);

            // check the position of the pixel relative to water level
            if(IN.worldPos.y < _WaterLevel){
                // float depthFactor = clamp((_WaterLevel - IN.worldPos.y) / 10.0, 0.0, 1.0);
                // o.Albedo = lerp(_ShallowWaterColor, _DeepWaterColor, depthFactor).rgb;
                
                o.Albedo = _DeepWaterColor.rgb;
                o.Smoothness = 0.8;
                o.Metallic = 0.1;
            }
            else{
                // o.Albedo = terrainColor.rgb;
                o.Albedo = _ShallowWaterColor.rgb;
                o.Smoothness = _Glossiness;
                o.Metallic = _Metallic;
            }
        }
        ENDCG
    }
    FallBack "Diffuse"
}
