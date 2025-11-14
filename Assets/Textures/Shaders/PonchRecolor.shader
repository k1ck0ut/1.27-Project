Shader"Custom/PonchoRecolor_URP"
{
    Properties
    {
        _MainTex("Sprite Texture", 2D) = "white" {}
        _TargetColor("Target Color", Color) = (1,0,0,1)
        _ReplaceColor("Replace Color", Color) = (0,1,0,1)
        _Tolerance("Tolerance", Range(0,1)) = 0.2
    }

    SubShader
    {
        Tags
        {
            "RenderType"="Transparent"
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "CanUseSpriteAtlas"="True"
        }

        Pass
        {
Name"Universal2D"
            Tags
{"LightMode"="Universal2D"
}

Blend SrcAlpha
OneMinusSrcAlpha
            Cull
Off
            ZWrite
Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // подключаем библиотеки URP
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

float4 _TargetColor;
float4 _ReplaceColor;
float _Tolerance;

struct Attributes
{
    float4 positionOS : POSITION;
    float2 uv : TEXCOORD0;
};

struct Varyings
{
    float4 positionHCS : SV_POSITION;
    float2 uv : TEXCOORD0;
};

Varyings vert(Attributes IN)
{
    Varyings OUT;
    OUT.positionHCS = TransformObjectToHClip(IN.positionOS.xyz);
    OUT.uv = IN.uv;
    return OUT;
}

float4 frag(Varyings IN) : SV_Target
{
    float4 col = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

    float dist = distance(col.rgb, _TargetColor.rgb);
    if (dist < _Tolerance)
    {
        col.rgb = _ReplaceColor.rgb;
    }

    return col;
}

            ENDHLSL
        }
    }
}
