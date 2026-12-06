### PP_C01_POI_RailwayStation_1_01

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_1_01.asset`  size 164 B

**Bloom** (256 B, active=1, advanced=0)

- `threshold` = 1.2
- `intensity` = 1.0
- `scatter` = 0.5
- `clamp` = 65472.0 [no-override]
- `particleThreshold` = 1.8
- `particleIntensity` = 2.7
- `particleScatter` = 0.0 [no-override]
- `characterThreshold` = 0.9 [no-override]
- `characterIntensity` = 0.0 [no-override]
- `tint` = [1.0, 1.0, 1.0, 1.0] [no-override]
- `highQualityFiltering` = false [no-override]
- `skipIterations` = 2 [no-override]
- `dirtTexture` = {"ov": 0, "fileID": 0, "pathID": 0} [no-override]
- `dirtIntensity` = 0.0 [no-override]
- `AfterLUT` = false [no-override]

**ScreenSpacePlanarReflection** (108 B, active=1, advanced=0)

- `enable` = true
- `DepthClipValue` = 1e-05
- `ApplyBlur` = true
- `HDPattem` = false [no-override]
- `DebugPattern` = false [no-override]

**HeightFog** (396 B, active=1, advanced=0)

- `FogEnabled` = true
- `DepthFogOpacity` = 0.3
- `DepthFogStart` = 0.0
- `DepthFogEnd` = 6000.0
- `DepthFogPow` = 10.0
- `DepthFogHeight` = 10000.0
- `DepthFogColor` = [0.114142, 0.226511, 0.896226, 1.0]
- `HeightFogOpacity` = 0.887
- `HeightFogStart` = 0.0
- `HeightFogEnd` = -643.5
- `HeightFogPow` = 4.0
- `HeightFogDepth` = 1000.0
- `HeightFogDepthFar` = 10000000.0 [no-override]
- `HeightFogColor` = [0.231132, 0.363948, 1.0, 1.0] [no-override]
- `HeightFog01Opacity` = 0.0 [no-override]
- `HeightFog01Start` = 400.0 [no-override]
- `HeightFog01End` = 0.0 [no-override]
- `HeightFog01Pow` = 1.0 [no-override]
- `HeightFog01Depth` = 1000.0 [no-override]
- `HeightFog01DepthFar` = 10000000.0 [no-override]
- `HeightFog01Color` = [0.23, 0.36, 1.0, 1.0] [no-override]
- `FogClearParam` = [0.0, 0.0, 0.0, 0.0] [no-override]

**ColorLookup** (112 B, active=1, advanced=0)

- `texture` = {"ov": 1, "fileID": 139, "pathID": 7726750468451397713}
- `contribution` = 0.454
- `interpFactorHighestPrio` = {"v": 1.0}
- `highestPrioTex` = {"fileID": 0, "pathID": 0}
- `secondHighestPrioTex` = {"fileID": 0, "pathID": 0}

**ScreenSpaceGodRay** (180 B, active=1, advanced=0)

- `enable` = true
- `intensity` = 0.3
- `strength` = 8.0
- `blurDist` = 1.5
- `centerColor` = [1.059274, 1.059274, 1.059274, 1.0]
- `scatterColor` = [0.168269, 0.274677, 0.450786, 1.0]

**GRNLensFlare** (76 B, active=1, advanced=0)

- `Enabled` = true [no-override]
- `flareAssets` = {"ov": 1, "fileID": 98, "pathID": 6069965099243958232}

**VolumetricCloud** (1200 B, active=0, advanced=0)

- `cloudQualitySettings` = {"v": 0}
- `cloudRayHighQuality` = {"v": false}
- `cloudQuality` = 0 [no-override]
- `cloudQuality_Enable_Medium` = false [no-override]
- `cloudQuality_Enable_Low` = false [no-override]
- `enable` = true
- `advance` = false [no-override]
- `noise` = {"ov": 1, "fileID": 122, "pathID": -5406404243670155156}
- `numSteps` = 64
- `numSteps_Medium` = 39 [no-override]
- `numSteps_Low` = 39 [no-override]
- `minStepSize` = 10.0 [no-override]
- `sizeIncrease` = 0.01 [no-override]
- `transmittanceThreshold` = 0.0001 [no-override]
- `maxDistance` = 1000.0
- `heightLower` = -135.0
- `heightUpper` = 25.0
- `cloudBaseScale` = 5.0
- `cloudDetailOffset` = 0.5 [no-override]
- `cloudShapeDirection` = [-1.5, 0.5, 0.0]
- `cloudShapeSpeed` = 0.0
- `normalizedShapeWeights` = [-2.0, 1.0, -1.5]
- `normalizedShapeWeights_Medium` = [-1.3, 0.7, -2.15] [no-override]
- `normalizedShapeWeights_Low` = [-1.3, 0.7, -2.15] [no-override]
- `cloudShapeBottomWeight` = 2.5
- `cloudDetailScale` = 6.5
- `cloudDetailScale_Medium` = 16.0 [no-override]
- `cloudDetailScale_Low` = 16.0 [no-override]
- `cloudDetailDirection` = [-1.5, -2.0, -1.5]
- `cloudDetailSpeed` = 0.15
- `normalizedDetailWeights` = [-2.0, 1.5, 1.5]
- `normalizedDetailWeights_Medium` = [-1.5, 0.9, 1.0] [no-override]
- `normalizedDetailWeights_Low` = [-1.5, 0.9, 1.0] [no-override]
- `detailNoiseWeight` = 0.9
- `detailNoiseTopWeight` = 0.5 [no-override]
- `detailReductionDistance` = 500.0
- `densityOffset` = 0.0 [no-override]
- `densityMultiplier` = 0.65
- `nearDensityScale` = 0.3
- `nearBottomDensityScale` = 0.0 [no-override]
- `farDensityScale` = 0.7
- `nearHeightModify` = 0.0 [no-override]
- `farHeightModify` = 0.0 [no-override]
- `highQualityRaymarching` = true [no-override]
- `lightingQuality` = 1
- `highQualityShadow` = false
- `highQualityRaymarching_Medium` = true [no-override]
- `lightingQuality_Medium` = 2 [no-override]
- `highQualityShadow_Medium` = false [no-override]
- `highQualityRaymarching_Low` = true [no-override]
- `lightingQuality_Low` = 2 [no-override]
- `highQualityShadow_Low` = false [no-override]
- `horizontalAngle` = 5.0
- `baseHorizontalAngle` = 0.1
- `lightStepSize` = 40.0
- `lightStepSize_Medium` = 40.0 [no-override]
- `lightStepSize_Low` = 40.0 [no-override]
- `lightStepLength` = 2500.0 [no-override]
- `lightSizeIncrease` = 0.1 [no-override]
- `lightDensityThreshold` = 0.001 [no-override]
- `baseVal` = 1.0
- `phaseVal` = 0.05 [no-override]
- `scatteringCosine` = 0.75 [no-override]
- `lightAbsorptionTowardSun` = 0.75
- `darknessThreshold` = 0.0
- `lightAbsorptionThroughCloudNear` = 0.55
- `lightAbsorptionThroughCloudFar` = 0.75 [no-override]
- `lightColor` = [0.5, 0.675, 1.0, 1.0]
- `ambientBottomColor` = [0.1, 0.129412, 0.2, 1.0]
- `ambientTopColor` = [1.0, 0.89663, 0.698039, 1.0]
- `ambientFactor` = 3.0
- `scatterColor` = [0.85, 0.425, 0.0, 1.0]
- `scatterFactor` = 0.0
- `scatterAverage` = 0.725
- `scatterThreshold` = 0.1
- `fogEffect` = 0.0
- `fogEffectFar` = 1.0 [no-override]
- `fogOffset` = 0.0
- `taa` = true
- `clampDistance` = 50.0
- `blendFactor` = 0.85 [no-override]
- `blendFactor_Transmittance` = 2.0 [no-override]
- `blendFactor_Distance` = 5.0 [no-override]
- `clampDistance_Medium` = 50.0 [no-override]
- `blendFactor_Medium` = 0.85 [no-override]
- `blendFactor_Transmittance_Medium` = 2.0 [no-override]
- `blendFactor_Distance_Medium` = 5.0 [no-override]
- `clampDistance_Low` = 50.0 [no-override]
- `blendFactor_Low` = 0.85 [no-override]
- `blendFactor_Transmittance_Low` = 2.0 [no-override]
- `blendFactor_Distance_Low` = 5.0 [no-override]
- `blendFactor_MaxDistance` = 10.0 [no-override]

**ColorAdjustments** (160 B, active=0, advanced=0)

- `postExposure` = 0.0
- `contrast` = 10.0
- `colorFilter` = [1.0, 1.0, 1.0, 1.0]
- `hueShift` = 0.0
- `saturation` = -5.0
- `ReverseColor` = 1.0 [no-override]

### PP_C01_POI_RailwayStation_1_02

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_1_02.asset`  size 80 B

**ColorLookup** (112 B, active=1, advanced=0)

- `texture` = {"ov": 1, "fileID": 124, "pathID": -6585002129597532861}
- `contribution` = 1.0
- `interpFactorHighestPrio` = {"v": 1.0}
- `highestPrioTex` = {"fileID": 0, "pathID": 0}
- `secondHighestPrioTex` = {"fileID": 0, "pathID": 0}

### PP_C01_POI_RailwayStation_1_03

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_1_03.asset`  size 80 B

**ColorLookup** (112 B, active=1, advanced=0)

- `texture` = {"ov": 1, "fileID": 139, "pathID": 7726750468451397713}
- `contribution` = 1.0
- `interpFactorHighestPrio` = {"v": 1.0}
- `highestPrioTex` = {"fileID": 0, "pathID": 0}
- `secondHighestPrioTex` = {"fileID": 0, "pathID": 0}

### PP_C01_POI_RailwayStation_1_04

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_1_04.asset`  size 80 B

**ColorLookup** (112 B, active=1, advanced=0)

- `texture` = {"ov": 1, "fileID": 0, "pathID": 4608456129759333290}
- `contribution` = 1.0
- `interpFactorHighestPrio` = {"v": 1.0}
- `highestPrioTex` = {"fileID": 0, "pathID": 0}
- `secondHighestPrioTex` = {"fileID": 0, "pathID": 0}

### PP_C01_POI_RailwayStation_1_05

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_1_05.asset`  size 152 B

**Bloom** (256 B, active=1, advanced=0)

- `threshold` = 1.0
- `intensity` = 1.0
- `scatter` = 0.5
- `clamp` = 65472.0 [no-override]
- `particleThreshold` = 1.8
- `particleIntensity` = 2.7
- `particleScatter` = 0.0 [no-override]
- `characterThreshold` = 0.9 [no-override]
- `characterIntensity` = 0.0 [no-override]
- `tint` = [1.0, 1.0, 1.0, 1.0] [no-override]
- `highQualityFiltering` = false [no-override]
- `skipIterations` = 2 [no-override]
- `dirtTexture` = {"ov": 0, "fileID": 0, "pathID": 0} [no-override]
- `dirtIntensity` = 0.0 [no-override]
- `AfterLUT` = false [no-override]

**ScreenSpacePlanarReflection** (108 B, active=1, advanced=0)

- `enable` = true
- `DepthClipValue` = 1e-05
- `ApplyBlur` = true
- `HDPattem` = false [no-override]
- `DebugPattern` = false [no-override]

**HeightFog** (396 B, active=1, advanced=0)

- `FogEnabled` = true
- `DepthFogOpacity` = 0.3
- `DepthFogStart` = 0.0
- `DepthFogEnd` = 1168.0
- `DepthFogPow` = 10.0
- `DepthFogHeight` = 10000.0
- `DepthFogColor` = [0.041509, 0.072007, 1.0, 1.0]
- `HeightFogOpacity` = 0.695
- `HeightFogStart` = 0.0
- `HeightFogEnd` = -244.399994
- `HeightFogPow` = 4.0
- `HeightFogDepth` = 20.0
- `HeightFogDepthFar` = 40.0
- `HeightFogColor` = [0.160784, 0.176471, 0.470588, 1.0]
- `HeightFog01Opacity` = 0.0 [no-override]
- `HeightFog01Start` = 400.0 [no-override]
- `HeightFog01End` = 0.0 [no-override]
- `HeightFog01Pow` = 1.0 [no-override]
- `HeightFog01Depth` = 1000.0 [no-override]
- `HeightFog01DepthFar` = 10000000.0 [no-override]
- `HeightFog01Color` = [0.23, 0.36, 1.0, 1.0] [no-override]
- `FogClearParam` = [0.0, 0.0, 0.0, 0.0] [no-override]

**ColorLookup** (112 B, active=1, advanced=0)

- `texture` = {"ov": 1, "fileID": 139, "pathID": 7726750468451397713}
- `contribution` = 1.0
- `interpFactorHighestPrio` = {"v": 1.0}
- `highestPrioTex` = {"fileID": 0, "pathID": 0}
- `secondHighestPrioTex` = {"fileID": 0, "pathID": 0}

**ScreenSpaceGodRay** (180 B, active=1, advanced=0)

- `enable` = true
- `intensity` = 0.3
- `strength` = 8.0
- `blurDist` = 1.5
- `centerColor` = [1.059274, 1.059274, 1.059274, 1.0]
- `scatterColor` = [0.168269, 0.274677, 0.450786, 1.0]

**GRNLensFlare** (76 B, active=1, advanced=0)

- `Enabled` = true [no-override]
- `flareAssets` = {"ov": 1, "fileID": 98, "pathID": 6069965099243958232}

**VolumetricCloud** (1200 B, active=1, advanced=0)

- `cloudQualitySettings` = {"v": 0}
- `cloudRayHighQuality` = {"v": false}
- `cloudQuality` = 0 [no-override]
- `cloudQuality_Enable_Medium` = false [no-override]
- `cloudQuality_Enable_Low` = false [no-override]
- `enable` = true
- `advance` = false [no-override]
- `noise` = {"ov": 1, "fileID": 122, "pathID": -5406404243670155156}
- `numSteps` = 64
- `numSteps_Medium` = 39 [no-override]
- `numSteps_Low` = 39 [no-override]
- `minStepSize` = 10.0 [no-override]
- `sizeIncrease` = 0.01 [no-override]
- `transmittanceThreshold` = 0.0001 [no-override]
- `maxDistance` = 20000.0
- `heightLower` = -100.0
- `heightUpper` = 78.0
- `cloudBaseScale` = 1.0
- `cloudDetailOffset` = 0.5 [no-override]
- `cloudShapeDirection` = [-1.5, 0.5, 0.0]
- `cloudShapeSpeed` = 0.0
- `normalizedShapeWeights` = [-2.0, 1.0, -1.5]
- `normalizedShapeWeights_Medium` = [-1.3, 0.7, -2.15] [no-override]
- `normalizedShapeWeights_Low` = [-1.3, 0.7, -2.15] [no-override]
- `cloudShapeBottomWeight` = 2.75
- `cloudDetailScale` = 22.0
- `cloudDetailScale_Medium` = 16.0 [no-override]
- `cloudDetailScale_Low` = 16.0 [no-override]
- `cloudDetailDirection` = [-1.5, -2.0, -1.5]
- `cloudDetailSpeed` = 0.15
- `normalizedDetailWeights` = [-2.0, 1.5, 1.5]
- `normalizedDetailWeights_Medium` = [-1.5, 0.9, 1.0] [no-override]
- `normalizedDetailWeights_Low` = [-1.5, 0.9, 1.0] [no-override]
- `detailNoiseWeight` = 0.825
- `detailNoiseTopWeight` = 0.5 [no-override]
- `detailReductionDistance` = 1500.0
- `densityOffset` = 0.0 [no-override]
- `densityMultiplier` = 0.65
- `nearDensityScale` = 0.25 [no-override]
- `nearBottomDensityScale` = 0.0 [no-override]
- `farDensityScale` = -0.5 [no-override]
- `nearHeightModify` = 0.0 [no-override]
- `farHeightModify` = 0.0 [no-override]
- `highQualityRaymarching` = true [no-override]
- `lightingQuality` = 2 [no-override]
- `highQualityShadow` = false
- `highQualityRaymarching_Medium` = true [no-override]
- `lightingQuality_Medium` = 2 [no-override]
- `highQualityShadow_Medium` = false [no-override]
- `highQualityRaymarching_Low` = true [no-override]
- `lightingQuality_Low` = 2 [no-override]
- `highQualityShadow_Low` = false [no-override]
- `horizontalAngle` = 5.0
- `baseHorizontalAngle` = 0.1
- `lightStepSize` = 40.0
- `lightStepSize_Medium` = 40.0 [no-override]
- `lightStepSize_Low` = 40.0 [no-override]
- `lightStepLength` = 2500.0 [no-override]
- `lightSizeIncrease` = 0.1 [no-override]
- `lightDensityThreshold` = 0.001 [no-override]
- `baseVal` = 1.0
- `phaseVal` = 0.05 [no-override]
- `scatteringCosine` = 0.75 [no-override]
- `lightAbsorptionTowardSun` = 0.75
- `darknessThreshold` = 0.0
- `lightAbsorptionThroughCloudNear` = 0.55
- `lightAbsorptionThroughCloudFar` = 0.75 [no-override]
- `lightColor` = [0.5, 0.675, 1.0, 1.0]
- `ambientBottomColor` = [0.1, 0.129412, 0.2, 1.0]
- `ambientTopColor` = [1.0, 0.89663, 0.698039, 1.0]
- `ambientFactor` = 3.0
- `scatterColor` = [0.85, 0.425, 0.0, 1.0]
- `scatterFactor` = 0.275
- `scatterAverage` = 0.725
- `scatterThreshold` = 0.1
- `fogEffect` = 0.33
- `fogEffectFar` = 1.0 [no-override]
- `fogOffset` = 0.0
- `taa` = true [no-override]
- `clampDistance` = 50.0 [no-override]
- `blendFactor` = 0.85 [no-override]
- `blendFactor_Transmittance` = 2.0 [no-override]
- `blendFactor_Distance` = 5.0 [no-override]
- `clampDistance_Medium` = 50.0 [no-override]
- `blendFactor_Medium` = 0.85 [no-override]
- `blendFactor_Transmittance_Medium` = 2.0 [no-override]
- `blendFactor_Distance_Medium` = 5.0 [no-override]
- `clampDistance_Low` = 50.0 [no-override]
- `blendFactor_Low` = 0.85 [no-override]
- `blendFactor_Transmittance_Low` = 2.0 [no-override]
- `blendFactor_Distance_Low` = 5.0 [no-override]
- `blendFactor_MaxDistance` = 10.0 [no-override]

### PP_C01_POI_RailwayStation_2_01

asset: `Assets/ArtRes/Env/C01/C01_POI_RailwayStation_1/Maps/PostProcess/PP_C01_POI_RailwayStation_2_01.asset`  size 80 B

**GRNAutoExposure** (452 B, active=1, advanced=0)

- `autoExposureEnabled` = true
- `autoModeEnabled` = true [no-override]
- `envExposureCompensationCurve` = curve n=6 pre=2 post=2 rot=4: (-8.0000 -> -2.9795); (-5.1631 -> -2.2230); (-4.2646 -> -0.7487); (-3.3660 -> 0.0844); (-0.1623 -> 0.8292); (4.0000 -> 1.0000)
- `exposureModification` = 0.0
- `exposureLerpUpSpeed` = 2.0
- `exposureLerpDownSpeed` = 2.0
- `exposureEV100Range` = [-8.0, 4.0]
- `manualExposure` = 1.0 [no-override]
- `exposureClampRange` = [1.0, 1.1]
- `PPColor1` = [0.0, 0.0, 0.0, 1.0] [no-override]
- `PPColor1Alpha` = 0.0 [no-override]
- `PPColor2` = [0.0, 0.0, 0.0, 1.0] [no-override]
- `PPColor2Alpha` = 0.0 [no-override]

### PP_C01_POI_RailwayStation_2_02  (absent)

### PP_C01_POI_RailwayStation_2_03  (absent)
