Shader "Custom/EnemyXRay"
{
    Properties
    {
        _Color ("X-Ray Color", Color) = (1, 0.5, 0, 0.65)
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+10" }

        Pass
        {
            ZTest Greater
            ZWrite Off
            Cull Back

            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float4 _Color;

            struct appdata
            {
                float4 vertex : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            v2f vert(appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                return _Color;
            }

            ENDCG
        }
    }
}