Shader "JANB/PortalLoop"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Output { float4 positionCS:SV_POSITION; half4 tint:COLOR; };
            float _NearGate;
            Output vert(float3 p:POSITION)
            {
                Output o;
                o.positionCS=TransformObjectToHClip(p);
                float t=.5+.5*sin(_Time.y*3+p.x*3+p.y*2);
                o.tint=half4(lerp(half3(.46,.17,1),half3(1,.42,.76),t)+.18*_NearGate,
                    .39+.12*t+.22*_NearGate);
                return o;
            }
            half4 frag(Output i):SV_Target { return i.tint; }
            ENDHLSL
        }
    }
}
