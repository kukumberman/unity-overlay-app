Shader "Custom/DepthOnly"
{
    Properties
    {
        [Toggle] _DepthWrite("Depth write", int) = 0
    }
    SubShader
    {
        Tags
        {
            "Queue"="Geometry-10"
        }

        ColorMask 0
        ZWrite [_DepthWrite]

        Pass
        {
        }
    }
}
