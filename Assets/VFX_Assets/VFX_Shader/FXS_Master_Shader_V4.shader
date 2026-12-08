// FXS_Master_Shader_V4(Amplify 생성, URP 12 2D 전용)를 Unity 6(URP 17)에서도 동작하도록 직접 작성한 버전.
// 프로퍼티 이름, 키워드, 계산식, 렌더 스테이트를 원본과 동일하게 유지한다. 머티리얼 값과 인스펙터(WinterSpringMasterShaderGUI)가 그대로 적용된다.
//
// 원본과 다른 점(결과는 동일)
// - Amplify/ShaderGraph 전용 include(Editor/ShaderGraph/Includes/ShaderPass.hlsl, SurfaceData2D, Debugging2D) 제거
// - LightMode 태그 없음(SRPDefaultUnlit): 2D 렌더러는 Universal2D와 동일하게 그린다
// - _RendererColor 곱셈 제거: 파티클/트레일/라인/메시 렌더러에서는 항상 흰색이고, 스프라이트 색은 정점 색으로 들어온다
// - 원본에서 키워드 pragma가 없어 컴파일되지 않던 ETC1_EXTERNAL_ALPHA, DEBUG_DISPLAY 분기 제거
// - CBUFFER의 int 필드를 float로 선언(머티리얼에는 float로 저장된다)
Shader "WinterSpring/VFX/FXS_Master_Shader"
{
	Properties
	{
		[HideInInspector] _EmissionColor("Emission Color", Color) = (1,1,1,1)
		[HideInInspector] _AlphaCutoff("Alpha Cutoff ", Range(0, 1)) = 0.5
		_Main_Tex("Main_Tex", 2D) = "white" {}
		_Main_Intensity("Main_Intensity", Range( 0.001 , 100)) = 1
		_Main_Power("Main_Power", Range( 0.001 , 100)) = 1
		[Toggle(_MAIN_PANNER_ON)] _Main_Panner("Main_Panner", Float) = 0
		_Main_Upanner("Main_Upanner", Float) = 0
		_Main_Vpanner("Main_Vpanner", Float) = 0
		[KeywordEnum(Vertical,Horizontal)] _Sub_Color_UV("Sub_Color_UV", Float) = 0
		[PowerSlider(3.0)]_Sub_Color_Hardness("_Sub_Color_Hardness", Range(0.01,1)) = 1
		[HDR]_Sub_Color("Sub_Color", Color) = (1,1,1,1)
		[HDR]_Main_Color("Main_Color", Color) = (1,1,1,1)
		_Mask_Tex("Mask_Tex", 2D) = "white" {}
		_Mask_Upanner("Mask_Upanner", Float) = 0
		_Mask_Vpanner("Mask_Vpanner", Float) = 0
		[Toggle(_MASK_CUSTOM_ON)] _Mask_Custom("Mask_Custom", Float) = 0
		_Normal_Tex("Normal_Tex", 2D) = "white" {}
		[Toggle(_DISTORTION_CUSTOM_ON)] _Distortion_Custom("Distortion_Custom", Float) = 0
		_Normal_Strength("Normal_Strength", Range( -1 , 1)) = 0
		_Dissolve_SubTex("Dissolve_SubTex", 2D) = "white" {}
		_Dissolve_Tex("Dissolve_Tex", 2D) = "white" {}
		_Dissolve_Upanner("Dissolve_Upanner", Float) = 0
		_Dissolve_Vpanner("Dissolve_Vpanner", Float) = 0
		[Toggle(_USE_STEP_ON)] _Use_Step("Use_Step", Float) = 0
		_Step_Value("Step_Value", Float) = 0.1
		_Vertex_Normal_Strength("Vertex_Normal_Strength", Range( -1 , 1)) = 0
		_Sub_Color_Offset("Sub_Color_Offset", Range(0, 1)) = 0.5
		[Toggle(_USE_SUB_COLOR_ON)] _Use_Sub_Color("Use_Sub_Color", Float) = 0
		[Toggle(_USE_NORMAL_ON)] _Use_Normal("Use_Normal", Float) = 0
		[Toggle(_USE_MASK_ON)] _Use_Mask("Use_Mask", Float) = 0
		[Toggle(_USE_DISSOLVE_ON)] _Use_Dissolve("Use_Dissolve", Float) = 0
		_Normal_Panner_And_Offset("Normal_Panner_And_Offset", Vector) = (0,0,0,0)
		[Toggle(_NORMAL_POLAR_ON)] _Normal_Polar("Normal_Polar", Float) = 0
		[Toggle(_MAIN_POLAR_ON)] _Main_Polar("Main_Polar", Float) = 0
		[Toggle(_DISSOLVE_POLAR_ON)] _Dissolve_Polar("Dissolve_Polar", Float) = 0
		[Toggle(_SUB_DISSOLVE_ON)] _Sub_Dissolve("Sub_Dissolve", Float) = 0
		_Step_Edge_Thickness("Step_Edge_Thickness", Range( 0 , 1)) = 0.1434928
		[HDR]_Edge_Color("Edge_Color", Color) = (1,1,1,0)
		[Enum(UnityEngine.Rendering.CullMode)]_CustomCullMode("CustomCullMode", Int) = 1
		[Enum(UnityEngine.Rendering.BlendMode)]_BlendRGBSrc("BlendRGBSrc", Int) = 5
		[Enum(UnityEngine.Rendering.BlendMode)]_BlendRGBDst("BlendRGBDst", Int) = 10
	}

	SubShader
	{
		LOD 0
		Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }

		Cull [_CustomCullMode]

		Pass
		{
			Name "Sprite Unlit"

			Blend [_BlendRGBSrc] [_BlendRGBDst], Zero Zero
			ZTest LEqual
			ZWrite Off
			Offset 0 , 0
			ColorMask RGBA

			HLSLPROGRAM
			#pragma target 2.0
			#pragma vertex vert
			#pragma fragment frag

			#pragma shader_feature_local _NORMAL_POLAR_ON
			#pragma shader_feature_local _DISTORTION_CUSTOM_ON
			#pragma shader_feature_local _USE_DISSOLVE_ON
			#pragma shader_feature_local _USE_SUB_COLOR_ON
			#pragma shader_feature_local _MAIN_PANNER_ON
			#pragma shader_feature_local _MAIN_POLAR_ON
			#pragma shader_feature_local _USE_NORMAL_ON
			#pragma shader_feature_local _SUB_COLOR_UV_VERTICAL _SUB_COLOR_UV_HORIZONTAL
			#pragma shader_feature _USE_STEP_ON
			#pragma shader_feature_local _DISSOLVE_POLAR_ON
			#pragma shader_feature_local _SUB_DISSOLVE_ON
			#pragma shader_feature_local _USE_MASK_ON
			#pragma shader_feature_local _MASK_CUSTOM_ON

			#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

			TEXTURE2D(_Normal_Tex);      SAMPLER(sampler_Normal_Tex);
			TEXTURE2D(_Main_Tex);        SAMPLER(sampler_Main_Tex);
			TEXTURE2D(_Dissolve_Tex);    SAMPLER(sampler_Dissolve_Tex);
			TEXTURE2D(_Dissolve_SubTex); SAMPLER(sampler_Dissolve_SubTex);
			TEXTURE2D(_Mask_Tex);        SAMPLER(sampler_Mask_Tex);

			CBUFFER_START( UnityPerMaterial )
			float4 _Main_Color;
			float4 _Edge_Color;
			float4 _Dissolve_SubTex_ST;
			float4 _Dissolve_Tex_ST;
			float4 _Sub_Color;
			float4 _Main_Tex_ST;
			float4 _Mask_Tex_ST;
			float4 _Normal_Panner_And_Offset;
			float4 _Normal_Tex_ST;
			float _Normal_Strength;
			float _Mask_Upanner;
			float _BlendRGBDst;
			float _Step_Edge_Thickness;
			float _BlendRGBSrc;
			float _Dissolve_Vpanner;
			float _Dissolve_Upanner;
			float _Step_Value;
			float _Sub_Color_Offset;
			float _Sub_Color_Hardness;
			float _Mask_Vpanner;
			float _Main_Intensity;
			float _Main_Power;
			float _Main_Vpanner;
			float _Main_Upanner;
			float _Vertex_Normal_Strength;
			float _CustomCullMode;
			CBUFFER_END

			struct VertexInput
			{
				float4 positionOS : POSITION;
				float3 normal : NORMAL;
				// xy = UV, z = 디졸브 오프셋(Custom Data), w = 마스크 오프셋(Custom Data)
				float4 uv0 : TEXCOORD0;
				float4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
			};

			struct VertexOutput
			{
				float4 positionCS : SV_POSITION;
				float4 texCoord0 : TEXCOORD0;
				float4 color : TEXCOORD1;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
			};

			// UV를 중심 기준 극좌표(반지름*2, 각도/2π)로 변환
			float2 PolarUV(float2 uv)
			{
				float2 centered = uv - float2(0.5, 0.5);
				return float2(length(centered) * 2.0, atan2(centered.x, centered.y) * (1.0 / TWO_PI));
			}

			// 노멀 왜곡 텍스처 UV: (Custom Distortion 소용돌이) → (극좌표) → (타일링/오프셋 + 흐름)
			float2 NormalTexUV(float2 uv)
			{
				float2 panner = _Normal_Panner_And_Offset.xy;
			#ifdef _DISTORTION_CUSTOM_ON
				float2 centered = uv * 2.0 - float2(1, 1);
				float2 swirl = float2(frac(atan2(centered.x, centered.y) / TWO_PI), length(centered));
				float2 distortionUV = _Normal_Panner_And_Offset.zw * (panner * _TimeParameters.x + swirl);
			#else
				float2 distortionUV = uv;
			#endif
			#ifdef _NORMAL_POLAR_ON
				distortionUV = PolarUV(distortionUV);
			#endif
				return distortionUV * _Normal_Tex_ST.xy + _Normal_Tex_ST.zw + _Time.y * panner;
			}

			VertexOutput vert( VertexInput v )
			{
				VertexOutput o = (VertexOutput)0;
				UNITY_SETUP_INSTANCE_ID( v );
				UNITY_TRANSFER_INSTANCE_ID( v, o );
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO( o );

			#ifdef _USE_NORMAL_ON
				// 노멀 텍스처(xyz) * 정점 노멀 방향으로 정점을 밀어 메시를 출렁이게 한다
				float3 normalTex = UnpackNormalScale( SAMPLE_TEXTURE2D_LOD( _Normal_Tex, sampler_Normal_Tex, NormalTexUV( v.uv0.xy ), 0.0 ), 1.0 );
				v.positionOS.xyz += normalTex * v.normal * _Vertex_Normal_Strength;
			#endif

				o.positionCS = TransformObjectToHClip( v.positionOS.xyz );
				o.texCoord0 = v.uv0;
				o.color = v.color;
				return o;
			}

			half4 frag( VertexOutput IN ) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID( IN );
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX( IN );

				float2 uv = IN.texCoord0.xy;

				// 노멀 왜곡
			#ifdef _USE_NORMAL_ON
				float2 NormalUV = UnpackNormalScale( SAMPLE_TEXTURE2D( _Normal_Tex, sampler_Normal_Tex, NormalTexUV( uv ) ), 1.0 ).xy;
			#else
				float2 NormalUV = 0;
			#endif

				// 메인 UV: (극좌표) → (흐름) → (타일링/오프셋) → (노멀 왜곡)
				float2 PolarResultUV = PolarUV( uv );
			#ifdef _MAIN_POLAR_ON
				float2 MainFinalUV = PolarResultUV;
			#else
				float2 MainFinalUV = uv;
			#endif
			#ifdef _MAIN_PANNER_ON
				MainFinalUV = _Time.y * float2( _Main_Upanner, _Main_Vpanner ) + MainFinalUV;
			#endif
				float2 MainUV = MainFinalUV * _Main_Tex_ST.xy + _Main_Tex_ST.zw + NormalUV * _Normal_Strength;
				float4 MainTex = SAMPLE_TEXTURE2D( _Main_Tex, sampler_Main_Tex, MainUV );

				// 서브 컬러 그라데이션
			#ifdef _USE_SUB_COLOR_ON
				#if defined(_SUB_COLOR_UV_HORIZONTAL)
				float SubColorUVDirection = uv.y;
				#else
				float SubColorUVDirection = uv.x;
				#endif
				float SubColorlerp = saturate( ( SubColorUVDirection - _Sub_Color_Offset ) / _Sub_Color_Hardness + 0.5 );
				float4 SubColorSet = lerp( _Main_Color, _Sub_Color, SubColorlerp );
			#else
				float4 SubColorSet = _Main_Color;
			#endif

				float4 MainColorResult = SubColorSet * IN.color * pow( MainTex.r, _Main_Power ) * _Main_Intensity;

				// 디졸브
			#ifdef _USE_DISSOLVE_ON
				#ifdef _DISSOLVE_POLAR_ON
				float2 DissolvePolarUV = PolarResultUV;
				#else
				float2 DissolvePolarUV = uv;
				#endif
				float2 DissolveResultUV = DissolvePolarUV * _Dissolve_Tex_ST.xy + _Time.y * float2( _Dissolve_Upanner, _Dissolve_Vpanner ) + _Dissolve_Tex_ST.zw;

				#ifdef _SUB_DISSOLVE_ON
				float SubTexColor = SAMPLE_TEXTURE2D( _Dissolve_SubTex, sampler_Dissolve_SubTex, uv * _Dissolve_SubTex_ST.xy + _Dissolve_SubTex_ST.zw ).r;
				#else
				float SubTexColor = 1.0;
				#endif

				float AllDissolveTexColor = saturate( IN.texCoord0.z + SAMPLE_TEXTURE2D( _Dissolve_Tex, sampler_Dissolve_Tex, DissolveResultUV ).r * SubTexColor );
				#ifdef _USE_STEP_ON
				// 딱 끊기는 디졸브 + 경계선 색
				float LowStepDissolve = step( _Step_Value, AllDissolveTexColor );
				float HighStepDissolve = step( _Step_Value + ( 1.0 - _Step_Value ) * _Step_Edge_Thickness, AllDissolveTexColor );
				float4 MainDissolve = ( LowStepDissolve - HighStepDissolve ) * _Edge_Color * MainTex + HighStepDissolve * MainColorResult;
				float StepAlpha = LowStepDissolve;
				#else
				float4 MainDissolve = MainColorResult;
				float StepAlpha = AllDissolveTexColor;
				#endif
				float DissolveAlpha = MainTex.r * StepAlpha;
			#else
				float4 MainDissolve = MainColorResult;
				float DissolveAlpha = MainTex.r;
			#endif

				// 마스크
			#ifdef _USE_MASK_ON
				float2 MaskUV = _Time.y * float2( _Mask_Upanner, _Mask_Vpanner ) + ( uv * _Mask_Tex_ST.xy + _Mask_Tex_ST.zw );
				#ifdef _MASK_CUSTOM_ON
				MaskUV += IN.texCoord0.w;
				#endif
				float MaskAlpha = SAMPLE_TEXTURE2D( _Mask_Tex, sampler_Mask_Tex, MaskUV ).r;
			#else
				float MaskAlpha = 1.0;
			#endif

				float4 Color = float4( MainDissolve.rgb, IN.color.a * saturate( MaskAlpha * DissolveAlpha ) );

				// 원본과 동일하게 정점 색을 한 번 더 곱한다(색은 정점 색 제곱, 알파도 제곱)
				Color *= IN.color;
				return Color;
			}
			ENDHLSL
		}
	}
	CustomEditor "WinterSpringMasterShaderGUI"
	Fallback "Hidden/InternalErrorShader"
}
