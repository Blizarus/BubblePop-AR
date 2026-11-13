Shader "Custom/SoapBubble"
{
    Properties
    {
        _Color ("Base Color", Color) = (0.5, 0.85, 1.0, 0.15)
        _RimColor ("Rim Color (Fresnel)", Color) = (0.9, 0.95, 1.0, 0.9)
        _RimPower ("Rim Power", Range(0.5, 6.0)) = 2.2
        _Alpha ("Overall Alpha", Range(0.0, 1.0)) = 0.75
        _Glossiness ("Smoothness", Range(0.0, 1.0)) = 0.95
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        LOD 200

        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Back

        CGPROGRAM
        #pragma surface surf Standard alpha:fade

        struct Input
        {
            float3 viewDir;
            float3 worldNormal;
        };

        fixed4 _Color;
        fixed4 _RimColor;
        half _RimPower;
        half _Alpha;
        half _Glossiness;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Эффект Френеля для краев пузыря
            half fresnel = 1.0 - saturate(dot(normalize(IN.viewDir), IN.worldNormal));
            half rim = pow(fresnel, _RimPower);

            // Легкий спектральный перелив (мыльная радужная пленка)
            fixed3 rainbow = 0.5 + 0.5 * cos(6.28318 * (fresnel + float3(0.0, 0.33, 0.67)));
            fixed3 finalRim = lerp(_RimColor.rgb, rainbow, 0.35);

            o.Albedo = lerp(_Color.rgb, finalRim, rim);
            o.Emission = finalRim * (rim * 0.6);
            o.Smoothness = _Glossiness;
            o.Metallic = 0.15;
            o.Alpha = saturate(_Color.a + (rim * _RimColor.a)) * _Alpha;
        }
        ENDCG
    }
    FallBack "Transparent/VertexLit"
}
