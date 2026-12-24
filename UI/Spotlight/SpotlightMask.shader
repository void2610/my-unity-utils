// 暗幕の指定矩形 (いくつでも) を抜き、矩形からの距離で境界をぼかす (SpotlightMask が穴の位置を毎フレーム渡す)
// Unmask (ステンシル) では二値にしかならず、ふんわりした境界を出せないため専用シェーダにしている
Shader "Void2610/UI/SpotlightMask"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        // SpotlightMask がフェードのたびに書き換える (エディタ上でも暗幕が見えるよう既定は 1)
        [HideInInspector] _CurtainAlpha ("Curtain Alpha", Float) = 1

        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255
        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
            "CanUseSpriteAtlas" = "True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            #include "UnityUI.cginc"
            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float4 worldPosition : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            fixed4 _Color;
            fixed4 _TextureSampleAdd;
            float4 _ClipRect;
            // SpotlightMask.MAX_HOLES と同じ値にする
            #define MAX_HOLES 8
            float _HoleCount;
            // ワールド座標を穴のローカル座標 (穴の中心が原点) へ移す行列 (Canvas がメッシュをまとめても崩れないようワールドを経由する)
            float4x4 _WorldToHole[MAX_HOLES];
            // xy = 穴の大きさの半分, z = 穴の外側のぼかし幅 (どちらも穴のローカル座標), w = 穴の不透明度
            float4 _Holes[MAX_HOLES];
            float _CurtainAlpha;

            v2f vert(appdata_t v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.worldPosition = v.vertex;
                o.vertex = UnityObjectToClipPos(o.worldPosition);
                o.color = v.color * _Color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                float4 world = mul(unity_ObjectToWorld, i.worldPosition);
                half curtain = _CurtainAlpha;
                for (int n = 0; n < (int)_HoleCount; n++)
                {
                    // 矩形の外側への距離。角では等距離線が円弧になるので、ぼかしが広いほど角丸が目立たない
                    float outside = length(max(abs(mul(_WorldToHole[n], world).xy) - _Holes[n].xy, 0));
                    // 掛け合わせると、隣り合う穴のぼかしが重なる所もなだらかにつながる
                    curtain *= 1 - (1 - smoothstep(0, max(_Holes[n].z, 0.0001), outside)) * _Holes[n].w;
                }

                fixed4 color = i.color;
                color.a *= curtain;

                #ifdef UNITY_UI_CLIP_RECT
                color.a *= UnityGet2DClipping(i.worldPosition.xy, _ClipRect);
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip(color.a - 0.001);
                #endif

                return color;
            }
            ENDCG
        }
    }
}
