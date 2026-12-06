// AK.Wwise.Unity.API.dll (173 types)


  // token 0x02000001
  internal class <Module>
  {
  }

  // token 0x02000003
  private class AutoObject
  {
    // 0x04000178
    UnityEngine.GameObject gameObject;
    // 0x060001FB  slot 65535  RVA 0x02EBD440
    public void .ctor(UnityEngine.GameObject go);
    // 0x060001FC  slot 1  RVA 0x02EBD560
    protected virtual void Finalize();
  }

  // token 0x02000004
  public sealed class GameObjectHashFunction : System.MulticastDelegate
  {
    // 0x060001FD  slot 65535  RVA 0x02EBD618
    public void .ctor(object object, System.IntPtr method);
    // 0x060001FE  slot 13  RVA 0x02EBD678
    public virtual ulong Invoke(UnityEngine.GameObject gameObject);
    // 0x060001FF  slot 14  RVA 0x02EBD9F8
    public virtual System.IAsyncResult BeginInvoke(UnityEngine.GameObject gameObject, System.AsyncCallback callback, object object);
    // 0x06000200  slot 15  RVA 0x02EBDA1C
    public virtual ulong EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000002
  public class AkSoundEngine
  {
    // 0x04000001
    string AkGameObjTypeString;
    // 0x04000002
    System.Collections.Generic.HashSet<ulong> RegisteredGameObjects;
    // 0x04000003
    int AK_SIMD_ALIGNMENT;
    // 0x04000004
    int AK_BUFFER_ALIGNMENT;
    // 0x04000005
    int AK_MAX_PATH;
    // 0x04000006
    int AK_BANK_PLATFORM_DATA_ALIGNMENT;
    // 0x04000007
    string AK_OSCHAR_FMT;
    // 0x04000008
    uint AK_INVALID_PLUGINID;
    // 0x04000009
    ulong AK_INVALID_GAME_OBJECT;
    // 0x0400000A
    uint AK_INVALID_UNIQUE_ID;
    // 0x0400000B
    uint AK_INVALID_RTPC_ID;
    // 0x0400000C
    uint AK_INVALID_LISTENER_INDEX;
    // 0x0400000D
    uint AK_INVALID_PLAYING_ID;
    // 0x0400000E
    uint AK_DEFAULT_SWITCH_STATE;
    // 0x0400000F
    int AK_INVALID_POOL_ID;
    // 0x04000010
    int AK_DEFAULT_POOL_ID;
    // 0x04000011
    uint AK_INVALID_AUX_ID;
    // 0x04000012
    uint AK_INVALID_FILE_ID;
    // 0x04000013
    uint AK_INVALID_DEVICE_ID;
    // 0x04000014
    uint AK_INVALID_BANK_ID;
    // 0x04000015
    uint AK_FALLBACK_ARGUMENTVALUE_ID;
    // 0x04000016
    uint AK_INVALID_CHANNELMASK;
    // 0x04000017
    uint AK_INVALID_OUTPUT_DEVICE_ID;
    // 0x04000018
    uint AK_MIXER_FX_SLOT;
    // 0x04000019
    ulong AK_DEFAULT_LISTENER_OBJ;
    // 0x0400001A
    uint AK_DEFAULT_PRIORITY;
    // 0x0400001B
    uint AK_MIN_PRIORITY;
    // 0x0400001C
    uint AK_MAX_PRIORITY;
    // 0x0400001D
    uint AK_DEFAULT_BANK_IO_PRIORITY;
    // 0x0400001E
    double AK_DEFAULT_BANK_THROUGHPUT;
    // 0x0400001F
    uint AKCOMPANYID_AUDIOKINETIC;
    // 0x04000020
    uint AK_LISTENERS_MASK_ALL;
    // 0x04000021
    int NULL;
    // 0x04000022
    int AKCURVEINTERPOLATION_NUM_STORAGE_BIT;
    // 0x04000023
    int AK_MAX_LANGUAGE_NAME_SIZE;
    // 0x04000024
    int AKCOMPANYID_PLUGINDEV_MIN;
    // 0x04000025
    int AKCOMPANYID_PLUGINDEV_MAX;
    // 0x04000026
    int AKCOMPANYID_AUDIOKINETIC_EXTERNAL;
    // 0x04000027
    int AKCOMPANYID_MCDSP;
    // 0x04000028
    int AKCOMPANYID_WAVEARTS;
    // 0x04000029
    int AKCOMPANYID_PHONETICARTS;
    // 0x0400002A
    int AKCOMPANYID_IZOTOPE;
    // 0x0400002B
    int AKCOMPANYID_CRANKCASEAUDIO;
    // 0x0400002C
    int AKCOMPANYID_IOSONO;
    // 0x0400002D
    int AKCOMPANYID_AUROTECHNOLOGIES;
    // 0x0400002E
    int AKCOMPANYID_DOLBY;
    // 0x0400002F
    int AKCOMPANYID_TWOBIGEARS;
    // 0x04000030
    int AKCOMPANYID_OCULUS;
    // 0x04000031
    int AKCOMPANYID_BLUERIPPLESOUND;
    // 0x04000032
    int AKCOMPANYID_ENZIEN;
    // 0x04000033
    int AKCOMPANYID_KROTOS;
    // 0x04000034
    int AKCOMPANYID_NURULIZE;
    // 0x04000035
    int AKCOMPANYID_SUPERPOWERED;
    // 0x04000036
    int AKCOMPANYID_GOOGLE;
    // 0x04000037
    int AKCOMPANYID_VISISONICS;
    // 0x04000038
    int AKCODECID_BANK;
    // 0x04000039
    int AKCODECID_PCM;
    // 0x0400003A
    int AKCODECID_ADPCM;
    // 0x0400003B
    int AKCODECID_XMA;
    // 0x0400003C
    int AKCODECID_VORBIS;
    // 0x0400003D
    int AKCODECID_WIIADPCM;
    // 0x0400003E
    int AKCODECID_PCMEX;
    // 0x0400003F
    int AKCODECID_EXTERNAL_SOURCE;
    // 0x04000040
    int AKCODECID_XWMA;
    // 0x04000041
    int AKCODECID_AAC;
    // 0x04000042
    int AKCODECID_FILE_PACKAGE;
    // 0x04000043
    int AKCODECID_ATRAC9;
    // 0x04000044
    int AKCODECID_VAG;
    // 0x04000045
    int AKCODECID_PROFILERCAPTURE;
    // 0x04000046
    int AKCODECID_ANALYSISFILE;
    // 0x04000047
    int AKCODECID_MIDI;
    // 0x04000048
    int AKCODECID_OPUSNX;
    // 0x04000049
    int AKCODECID_CAF;
    // 0x0400004A
    int AKCODECID_AKOPUS;
    // 0x0400004B
    int AKCODECID_AKOPUS_WEM;
    // 0x0400004C
    int AKCODECID_MEMORYMGR_DUMP;
    // 0x0400004D
    int AKPLUGINID_METER;
    // 0x0400004E
    int AKPLUGINID_RECORDER;
    // 0x0400004F
    int AKPLUGINID_IMPACTER;
    // 0x04000050
    int AKPLUGINID_SYSTEM_OUTPUT_META;
    // 0x04000051
    int AKEXTENSIONID_SPATIALAUDIO;
    // 0x04000052
    int AKEXTENSIONID_INTERACTIVEMUSIC;
    // 0x04000053
    int AKEXTENSIONID_EVENTMGRTHREAD;
    // 0x04000054
    int AK_WAVE_FORMAT_VAG;
    // 0x04000055
    int AK_WAVE_FORMAT_AT9;
    // 0x04000056
    int AK_WAVE_FORMAT_VORBIS;
    // 0x04000057
    int AK_WAVE_FORMAT_AAC;
    // 0x04000058
    int AK_WAVE_FORMAT_OPUSNX;
    // 0x04000059
    int AK_WAVE_FORMAT_OPUS;
    // 0x0400005A
    int AK_WAVE_FORMAT_OPUS_WEM;
    // 0x0400005B
    int WAVE_FORMAT_XMA2;
    // 0x0400005C
    int AK_PANNER_NUM_STORAGE_BITS;
    // 0x0400005D
    int AK_POSSOURCE_NUM_STORAGE_BITS;
    // 0x0400005E
    int AK_SPAT_NUM_STORAGE_BITS;
    // 0x0400005F
    int AK_MAX_BITS_METERING_FLAGS;
    // 0x04000060
    bool AK_ASYNC_OPEN_DEFAULT;
    // 0x04000061
    int AK_COMM_DEFAULT_DISCOVERY_PORT;
    // 0x04000062
    double AK_DEFAULT_LISTENER_POSITION_X;
    // 0x04000063
    double AK_DEFAULT_LISTENER_POSITION_Y;
    // 0x04000064
    double AK_DEFAULT_LISTENER_POSITION_Z;
    // 0x04000065
    double AK_DEFAULT_LISTENER_FRONT_X;
    // 0x04000066
    double AK_DEFAULT_LISTENER_FRONT_Y;
    // 0x04000067
    double AK_DEFAULT_LISTENER_FRONT_Z;
    // 0x04000068
    double AK_DEFAULT_TOP_X;
    // 0x04000069
    double AK_DEFAULT_TOP_Y;
    // 0x0400006A
    double AK_DEFAULT_TOP_Z;
    // 0x0400006B
    int AK_MIDI_EVENT_TYPE_INVALID;
    // 0x0400006C
    int AK_MIDI_EVENT_TYPE_NOTE_OFF;
    // 0x0400006D
    int AK_MIDI_EVENT_TYPE_NOTE_ON;
    // 0x0400006E
    int AK_MIDI_EVENT_TYPE_NOTE_AFTERTOUCH;
    // 0x0400006F
    int AK_MIDI_EVENT_TYPE_CONTROLLER;
    // 0x04000070
    int AK_MIDI_EVENT_TYPE_PROGRAM_CHANGE;
    // 0x04000071
    int AK_MIDI_EVENT_TYPE_CHANNEL_AFTERTOUCH;
    // 0x04000072
    int AK_MIDI_EVENT_TYPE_PITCH_BEND;
    // 0x04000073
    int AK_MIDI_EVENT_TYPE_SYSEX;
    // 0x04000074
    int AK_MIDI_EVENT_TYPE_ESCAPE;
    // 0x04000075
    int AK_MIDI_EVENT_TYPE_WWISE_CMD;
    // 0x04000076
    int AK_MIDI_EVENT_TYPE_META;
    // 0x04000077
    int AK_MIDI_CC_BANK_SELECT_COARSE;
    // 0x04000078
    int AK_MIDI_CC_MOD_WHEEL_COARSE;
    // 0x04000079
    int AK_MIDI_CC_BREATH_CTRL_COARSE;
    // 0x0400007A
    int AK_MIDI_CC_CTRL_3_COARSE;
    // 0x0400007B
    int AK_MIDI_CC_FOOT_PEDAL_COARSE;
    // 0x0400007C
    int AK_MIDI_CC_PORTAMENTO_COARSE;
    // 0x0400007D
    int AK_MIDI_CC_DATA_ENTRY_COARSE;
    // 0x0400007E
    int AK_MIDI_CC_VOLUME_COARSE;
    // 0x0400007F
    int AK_MIDI_CC_BALANCE_COARSE;
    // 0x04000080
    int AK_MIDI_CC_CTRL_9_COARSE;
    // 0x04000081
    int AK_MIDI_CC_PAN_POSITION_COARSE;
    // 0x04000082
    int AK_MIDI_CC_EXPRESSION_COARSE;
    // 0x04000083
    int AK_MIDI_CC_EFFECT_CTRL_1_COARSE;
    // 0x04000084
    int AK_MIDI_CC_EFFECT_CTRL_2_COARSE;
    // 0x04000085
    int AK_MIDI_CC_CTRL_14_COARSE;
    // 0x04000086
    int AK_MIDI_CC_CTRL_15_COARSE;
    // 0x04000087
    int AK_MIDI_CC_GEN_SLIDER_1;
    // 0x04000088
    int AK_MIDI_CC_GEN_SLIDER_2;
    // 0x04000089
    int AK_MIDI_CC_GEN_SLIDER_3;
    // 0x0400008A
    int AK_MIDI_CC_GEN_SLIDER_4;
    // 0x0400008B
    int AK_MIDI_CC_CTRL_20_COARSE;
    // 0x0400008C
    int AK_MIDI_CC_CTRL_21_COARSE;
    // 0x0400008D
    int AK_MIDI_CC_CTRL_22_COARSE;
    // 0x0400008E
    int AK_MIDI_CC_CTRL_23_COARSE;
    // 0x0400008F
    int AK_MIDI_CC_CTRL_24_COARSE;
    // 0x04000090
    int AK_MIDI_CC_CTRL_25_COARSE;
    // 0x04000091
    int AK_MIDI_CC_CTRL_26_COARSE;
    // 0x04000092
    int AK_MIDI_CC_CTRL_27_COARSE;
    // 0x04000093
    int AK_MIDI_CC_CTRL_28_COARSE;
    // 0x04000094
    int AK_MIDI_CC_CTRL_29_COARSE;
    // 0x04000095
    int AK_MIDI_CC_CTRL_30_COARSE;
    // 0x04000096
    int AK_MIDI_CC_CTRL_31_COARSE;
    // 0x04000097
    int AK_MIDI_CC_BANK_SELECT_FINE;
    // 0x04000098
    int AK_MIDI_CC_MOD_WHEEL_FINE;
    // 0x04000099
    int AK_MIDI_CC_BREATH_CTRL_FINE;
    // 0x0400009A
    int AK_MIDI_CC_CTRL_3_FINE;
    // 0x0400009B
    int AK_MIDI_CC_FOOT_PEDAL_FINE;
    // 0x0400009C
    int AK_MIDI_CC_PORTAMENTO_FINE;
    // 0x0400009D
    int AK_MIDI_CC_DATA_ENTRY_FINE;
    // 0x0400009E
    int AK_MIDI_CC_VOLUME_FINE;
    // 0x0400009F
    int AK_MIDI_CC_BALANCE_FINE;
    // 0x040000A0
    int AK_MIDI_CC_CTRL_9_FINE;
    // 0x040000A1
    int AK_MIDI_CC_PAN_POSITION_FINE;
    // 0x040000A2
    int AK_MIDI_CC_EXPRESSION_FINE;
    // 0x040000A3
    int AK_MIDI_CC_EFFECT_CTRL_1_FINE;
    // 0x040000A4
    int AK_MIDI_CC_EFFECT_CTRL_2_FINE;
    // 0x040000A5
    int AK_MIDI_CC_CTRL_14_FINE;
    // 0x040000A6
    int AK_MIDI_CC_CTRL_15_FINE;
    // 0x040000A7
    int AK_MIDI_CC_CTRL_20_FINE;
    // 0x040000A8
    int AK_MIDI_CC_CTRL_21_FINE;
    // 0x040000A9
    int AK_MIDI_CC_CTRL_22_FINE;
    // 0x040000AA
    int AK_MIDI_CC_CTRL_23_FINE;
    // 0x040000AB
    int AK_MIDI_CC_CTRL_24_FINE;
    // 0x040000AC
    int AK_MIDI_CC_CTRL_25_FINE;
    // 0x040000AD
    int AK_MIDI_CC_CTRL_26_FINE;
    // 0x040000AE
    int AK_MIDI_CC_CTRL_27_FINE;
    // 0x040000AF
    int AK_MIDI_CC_CTRL_28_FINE;
    // 0x040000B0
    int AK_MIDI_CC_CTRL_29_FINE;
    // 0x040000B1
    int AK_MIDI_CC_CTRL_30_FINE;
    // 0x040000B2
    int AK_MIDI_CC_CTRL_31_FINE;
    // 0x040000B3
    int AK_MIDI_CC_HOLD_PEDAL;
    // 0x040000B4
    int AK_MIDI_CC_PORTAMENTO_ON_OFF;
    // 0x040000B5
    int AK_MIDI_CC_SUSTENUTO_PEDAL;
    // 0x040000B6
    int AK_MIDI_CC_SOFT_PEDAL;
    // 0x040000B7
    int AK_MIDI_CC_LEGATO_PEDAL;
    // 0x040000B8
    int AK_MIDI_CC_HOLD_PEDAL_2;
    // 0x040000B9
    int AK_MIDI_CC_SOUND_VARIATION;
    // 0x040000BA
    int AK_MIDI_CC_SOUND_TIMBRE;
    // 0x040000BB
    int AK_MIDI_CC_SOUND_RELEASE_TIME;
    // 0x040000BC
    int AK_MIDI_CC_SOUND_ATTACK_TIME;
    // 0x040000BD
    int AK_MIDI_CC_SOUND_BRIGHTNESS;
    // 0x040000BE
    int AK_MIDI_CC_SOUND_CTRL_6;
    // 0x040000BF
    int AK_MIDI_CC_SOUND_CTRL_7;
    // 0x040000C0
    int AK_MIDI_CC_SOUND_CTRL_8;
    // 0x040000C1
    int AK_MIDI_CC_SOUND_CTRL_9;
    // 0x040000C2
    int AK_MIDI_CC_SOUND_CTRL_10;
    // 0x040000C3
    int AK_MIDI_CC_GENERAL_BUTTON_1;
    // 0x040000C4
    int AK_MIDI_CC_GENERAL_BUTTON_2;
    // 0x040000C5
    int AK_MIDI_CC_GENERAL_BUTTON_3;
    // 0x040000C6
    int AK_MIDI_CC_GENERAL_BUTTON_4;
    // 0x040000C7
    int AK_MIDI_CC_REVERB_LEVEL;
    // 0x040000C8
    int AK_MIDI_CC_TREMOLO_LEVEL;
    // 0x040000C9
    int AK_MIDI_CC_CHORUS_LEVEL;
    // 0x040000CA
    int AK_MIDI_CC_CELESTE_LEVEL;
    // 0x040000CB
    int AK_MIDI_CC_PHASER_LEVEL;
    // 0x040000CC
    int AK_MIDI_CC_DATA_BUTTON_P1;
    // 0x040000CD
    int AK_MIDI_CC_DATA_BUTTON_M1;
    // 0x040000CE
    int AK_MIDI_CC_NON_REGISTER_COARSE;
    // 0x040000CF
    int AK_MIDI_CC_NON_REGISTER_FINE;
    // 0x040000D0
    int AK_MIDI_CC_ALL_SOUND_OFF;
    // 0x040000D1
    int AK_MIDI_CC_ALL_CONTROLLERS_OFF;
    // 0x040000D2
    int AK_MIDI_CC_LOCAL_KEYBOARD;
    // 0x040000D3
    int AK_MIDI_CC_ALL_NOTES_OFF;
    // 0x040000D4
    int AK_MIDI_CC_OMNI_MODE_OFF;
    // 0x040000D5
    int AK_MIDI_CC_OMNI_MODE_ON;
    // 0x040000D6
    int AK_MIDI_CC_OMNI_MONOPHONIC_ON;
    // 0x040000D7
    int AK_MIDI_CC_OMNI_POLYPHONIC_ON;
    // 0x040000D8
    int AK_MIDI_WWISE_CMD_PLAY;
    // 0x040000D9
    int AK_MIDI_WWISE_CMD_STOP;
    // 0x040000DA
    int AK_MIDI_WWISE_CMD_PAUSE;
    // 0x040000DB
    int AK_MIDI_WWISE_CMD_RESUME;
    // 0x040000DC
    int AK_MIDI_WWISE_CMD_SEEK_MS;
    // 0x040000DD
    int AK_MIDI_WWISE_CMD_SEEK_SAMPLES;
    // 0x040000DE
    int AK_SPEAKER_FRONT_LEFT;
    // 0x040000DF
    int AK_SPEAKER_FRONT_RIGHT;
    // 0x040000E0
    int AK_SPEAKER_FRONT_CENTER;
    // 0x040000E1
    int AK_SPEAKER_LOW_FREQUENCY;
    // 0x040000E2
    int AK_SPEAKER_BACK_LEFT;
    // 0x040000E3
    int AK_SPEAKER_BACK_RIGHT;
    // 0x040000E4
    int AK_SPEAKER_BACK_CENTER;
    // 0x040000E5
    int AK_SPEAKER_SIDE_LEFT;
    // 0x040000E6
    int AK_SPEAKER_SIDE_RIGHT;
    // 0x040000E7
    int AK_SPEAKER_TOP;
    // 0x040000E8
    int AK_SPEAKER_HEIGHT_FRONT_LEFT;
    // 0x040000E9
    int AK_SPEAKER_HEIGHT_FRONT_CENTER;
    // 0x040000EA
    int AK_SPEAKER_HEIGHT_FRONT_RIGHT;
    // 0x040000EB
    int AK_SPEAKER_HEIGHT_BACK_LEFT;
    // 0x040000EC
    int AK_SPEAKER_HEIGHT_BACK_CENTER;
    // 0x040000ED
    int AK_SPEAKER_HEIGHT_BACK_RIGHT;
    // 0x040000EE
    int AK_SPEAKER_SETUP_MONO;
    // 0x040000EF
    int AK_SPEAKER_SETUP_0POINT1;
    // 0x040000F0
    int AK_SPEAKER_SETUP_1POINT1;
    // 0x040000F1
    int AK_SPEAKER_SETUP_STEREO;
    // 0x040000F2
    int AK_SPEAKER_SETUP_2POINT1;
    // 0x040000F3
    int AK_SPEAKER_SETUP_3STEREO;
    // 0x040000F4
    int AK_SPEAKER_SETUP_3POINT1;
    // 0x040000F5
    int AK_SPEAKER_SETUP_4;
    // 0x040000F6
    int AK_SPEAKER_SETUP_4POINT1;
    // 0x040000F7
    int AK_SPEAKER_SETUP_5;
    // 0x040000F8
    int AK_SPEAKER_SETUP_5POINT1;
    // 0x040000F9
    int AK_SPEAKER_SETUP_6;
    // 0x040000FA
    int AK_SPEAKER_SETUP_6POINT1;
    // 0x040000FB
    int AK_SPEAKER_SETUP_7;
    // 0x040000FC
    int AK_SPEAKER_SETUP_7POINT1;
    // 0x040000FD
    int AK_SPEAKER_SETUP_SURROUND;
    // 0x040000FE
    int AK_SPEAKER_SETUP_DPL2;
    // 0x040000FF
    int AK_SPEAKER_SETUP_HEIGHT_2;
    // 0x04000100
    int AK_SPEAKER_SETUP_HEIGHT_4;
    // 0x04000101
    int AK_SPEAKER_SETUP_HEIGHT_5;
    // 0x04000102
    int AK_SPEAKER_SETUP_HEIGHT_ALL;
    // 0x04000103
    int AK_SPEAKER_SETUP_HEIGHT_4_TOP;
    // 0x04000104
    int AK_SPEAKER_SETUP_HEIGHT_5_TOP;
    // 0x04000105
    int AK_SPEAKER_SETUP_AURO_222;
    // 0x04000106
    int AK_SPEAKER_SETUP_AURO_8;
    // 0x04000107
    int AK_SPEAKER_SETUP_AURO_9;
    // 0x04000108
    int AK_SPEAKER_SETUP_AURO_9POINT1;
    // 0x04000109
    int AK_SPEAKER_SETUP_AURO_10;
    // 0x0400010A
    int AK_SPEAKER_SETUP_AURO_10POINT1;
    // 0x0400010B
    int AK_SPEAKER_SETUP_AURO_11;
    // 0x0400010C
    int AK_SPEAKER_SETUP_AURO_11POINT1;
    // 0x0400010D
    int AK_SPEAKER_SETUP_AURO_11_740;
    // 0x0400010E
    int AK_SPEAKER_SETUP_AURO_11POINT1_740;
    // 0x0400010F
    int AK_SPEAKER_SETUP_AURO_13_751;
    // 0x04000110
    int AK_SPEAKER_SETUP_AURO_13POINT1_751;
    // 0x04000111
    int AK_SPEAKER_SETUP_DOLBY_5_0_2;
    // 0x04000112
    int AK_SPEAKER_SETUP_DOLBY_5_1_2;
    // 0x04000113
    int AK_SPEAKER_SETUP_DOLBY_6_0_2;
    // 0x04000114
    int AK_SPEAKER_SETUP_DOLBY_6_1_2;
    // 0x04000115
    int AK_SPEAKER_SETUP_DOLBY_6_0_4;
    // 0x04000116
    int AK_SPEAKER_SETUP_DOLBY_6_1_4;
    // 0x04000117
    int AK_SPEAKER_SETUP_DOLBY_7_0_2;
    // 0x04000118
    int AK_SPEAKER_SETUP_DOLBY_7_1_2;
    // 0x04000119
    int AK_SPEAKER_SETUP_DOLBY_7_0_4;
    // 0x0400011A
    int AK_SPEAKER_SETUP_DOLBY_7_1_4;
    // 0x0400011B
    int AK_SPEAKER_SETUP_ALL_SPEAKERS;
    // 0x0400011C
    int AK_IDX_SETUP_FRONT_LEFT;
    // 0x0400011D
    int AK_IDX_SETUP_FRONT_RIGHT;
    // 0x0400011E
    int AK_IDX_SETUP_CENTER;
    // 0x0400011F
    int AK_IDX_SETUP_NOCENTER_BACK_LEFT;
    // 0x04000120
    int AK_IDX_SETUP_NOCENTER_BACK_RIGHT;
    // 0x04000121
    int AK_IDX_SETUP_NOCENTER_SIDE_LEFT;
    // 0x04000122
    int AK_IDX_SETUP_NOCENTER_SIDE_RIGHT;
    // 0x04000123
    int AK_IDX_SETUP_WITHCENTER_BACK_LEFT;
    // 0x04000124
    int AK_IDX_SETUP_WITHCENTER_BACK_RIGHT;
    // 0x04000125
    int AK_IDX_SETUP_WITHCENTER_SIDE_LEFT;
    // 0x04000126
    int AK_IDX_SETUP_WITHCENTER_SIDE_RIGHT;
    // 0x04000127
    int AK_IDX_SETUP_WITHCENTER_HEIGHT_FRONT_LEFT;
    // 0x04000128
    int AK_IDX_SETUP_WITHCENTER_HEIGHT_FRONT_RIGHT;
    // 0x04000129
    int AK_IDX_SETUP_WITHCENTER_HEIGHT_BACK_LEFT;
    // 0x0400012A
    int AK_IDX_SETUP_WITHCENTER_HEIGHT_BACK_RIGHT;
    // 0x0400012B
    int AK_IDX_SETUP_0_LFE;
    // 0x0400012C
    int AK_IDX_SETUP_1_CENTER;
    // 0x0400012D
    int AK_IDX_SETUP_1_LFE;
    // 0x0400012E
    int AK_IDX_SETUP_2_LEFT;
    // 0x0400012F
    int AK_IDX_SETUP_2_RIGHT;
    // 0x04000130
    int AK_IDX_SETUP_2_LFE;
    // 0x04000131
    int AK_IDX_SETUP_3_LEFT;
    // 0x04000132
    int AK_IDX_SETUP_3_RIGHT;
    // 0x04000133
    int AK_IDX_SETUP_3_CENTER;
    // 0x04000134
    int AK_IDX_SETUP_3_LFE;
    // 0x04000135
    int AK_IDX_SETUP_4_FRONTLEFT;
    // 0x04000136
    int AK_IDX_SETUP_4_FRONTRIGHT;
    // 0x04000137
    int AK_IDX_SETUP_4_REARLEFT;
    // 0x04000138
    int AK_IDX_SETUP_4_REARRIGHT;
    // 0x04000139
    int AK_IDX_SETUP_4_LFE;
    // 0x0400013A
    int AK_IDX_SETUP_5_FRONTLEFT;
    // 0x0400013B
    int AK_IDX_SETUP_5_FRONTRIGHT;
    // 0x0400013C
    int AK_IDX_SETUP_5_CENTER;
    // 0x0400013D
    int AK_IDX_SETUP_5_REARLEFT;
    // 0x0400013E
    int AK_IDX_SETUP_5_REARRIGHT;
    // 0x0400013F
    int AK_IDX_SETUP_5_LFE;
    // 0x04000140
    int AK_IDX_SETUP_6_FRONTLEFT;
    // 0x04000141
    int AK_IDX_SETUP_6_FRONTRIGHT;
    // 0x04000142
    int AK_IDX_SETUP_6_REARLEFT;
    // 0x04000143
    int AK_IDX_SETUP_6_REARRIGHT;
    // 0x04000144
    int AK_IDX_SETUP_6_SIDELEFT;
    // 0x04000145
    int AK_IDX_SETUP_6_SIDERIGHT;
    // 0x04000146
    int AK_IDX_SETUP_6_LFE;
    // 0x04000147
    int AK_IDX_SETUP_7_FRONTLEFT;
    // 0x04000148
    int AK_IDX_SETUP_7_FRONTRIGHT;
    // 0x04000149
    int AK_IDX_SETUP_7_CENTER;
    // 0x0400014A
    int AK_IDX_SETUP_7_REARLEFT;
    // 0x0400014B
    int AK_IDX_SETUP_7_REARRIGHT;
    // 0x0400014C
    int AK_IDX_SETUP_7_SIDELEFT;
    // 0x0400014D
    int AK_IDX_SETUP_7_SIDERIGHT;
    // 0x0400014E
    int AK_IDX_SETUP_7_LFE;
    // 0x0400014F
    int AK_SPEAKER_SETUP_0_1;
    // 0x04000150
    int AK_SPEAKER_SETUP_1_0_CENTER;
    // 0x04000151
    int AK_SPEAKER_SETUP_1_1_CENTER;
    // 0x04000152
    int AK_SPEAKER_SETUP_2_0;
    // 0x04000153
    int AK_SPEAKER_SETUP_2_1;
    // 0x04000154
    int AK_SPEAKER_SETUP_3_0;
    // 0x04000155
    int AK_SPEAKER_SETUP_3_1;
    // 0x04000156
    int AK_SPEAKER_SETUP_FRONT;
    // 0x04000157
    int AK_SPEAKER_SETUP_4_0;
    // 0x04000158
    int AK_SPEAKER_SETUP_4_1;
    // 0x04000159
    int AK_SPEAKER_SETUP_5_0;
    // 0x0400015A
    int AK_SPEAKER_SETUP_5_1;
    // 0x0400015B
    int AK_SPEAKER_SETUP_6_0;
    // 0x0400015C
    int AK_SPEAKER_SETUP_6_1;
    // 0x0400015D
    int AK_SPEAKER_SETUP_7_0;
    // 0x0400015E
    int AK_SPEAKER_SETUP_7_1;
    // 0x0400015F
    int AK_SPEAKER_SETUP_DEFAULT_PLANE;
    // 0x04000160
    int AK_SUPPORTED_STANDARD_CHANNEL_MASK;
    // 0x04000161
    int AK_STANDARD_MAX_NUM_CHANNELS;
    // 0x04000162
    int AK_MAX_AMBISONICS_ORDER;
    // 0x04000163
    int AK_MAX_NUM_TEXTURE;
    // 0x04000164
    int AK_MAX_REFLECT_ORDER;
    // 0x04000165
    int AK_MAX_REFLECTION_PATH_LENGTH;
    // 0x04000166
    int AK_MAX_SOUND_PROPAGATION_DEPTH;
    // 0x04000167
    double AK_DEFAULT_DIFFR_SHADOW_DEGREES;
    // 0x04000168
    double AK_DEFAULT_DIFFR_SHADOW_ATTEN;
    // 0x04000169
    double AK_DEFAULT_MOVEMENT_THRESHOLD;
    // 0x0400016A
    int AK_DEFAULT_REFLECTIONS_ORDER;
    // 0x0400016B
    double AK_SA_EPSILON;
    // 0x0400016C
    double AK_SA_DIFFRACTION_EPSILON;
    // 0x0400016D
    double AK_SA_DIFFRACTION_DOT_EPSILON;
    // 0x0400016E
    double AK_SA_PLANE_THICKNESS_RATIO;
    // 0x0400016F
    double AK_SA_MIN_ENVIRONMENT_ABSORPTION;
    // 0x04000170
    double AK_SA_MIN_ENVIRONMENT_SURFACE_AREA;
    // 0x04000171
    GameObjectHashFunction gameObjectHash;
    // 0x04000172
    string Deprecation_2018_1_2;
    // 0x04000173
    string Deprecation_2018_1_6;
    // 0x04000174
    string Deprecation_2019_2_0;
    // 0x04000175
    string Deprecation_2019_2_2;
    // 0x04000176
    string Deprecation_2021_1_0;
    // 0x04000177
    uint AK_PENDING_EVENT_LOAD_ID;
    // 0x06000001  slot 65535  RVA 0x01EE3720
    private static void AutoRegister(UnityEngine.GameObject gameObject, ulong id);
    // 0x06000002  slot 65535  RVA 0x01EE38C4
    private static bool IsInRegisteredList(ulong id);
    // 0x06000003  slot 65535  RVA 0x01EE3950
    public static bool IsGameObjectRegistered(UnityEngine.GameObject in_gameObject);
    // 0x06000004  slot 65535  RVA 0x01EE39B4
    public static uint get_AK_INVALID_PIPELINE_ID();
    // 0x06000005  slot 65535  RVA 0x01EE3A10
    public static ulong get_AK_INVALID_AUDIO_OBJECT_ID();
    // 0x06000006  slot 65535  RVA 0x01EE3A6C
    public static uint get_AK_SOUNDBANK_VERSION();
    // 0x06000007  slot 65535  RVA 0x01EE3AC8
    public static ushort get_AK_INT();
    // 0x06000008  slot 65535  RVA 0x01EE3B24
    public static ushort get_AK_FLOAT();
    // 0x06000009  slot 65535  RVA 0x01EE3B80
    public static byte get_AK_INTERLEAVED();
    // 0x0600000A  slot 65535  RVA 0x01EE3BDC
    public static byte get_AK_NONINTERLEAVED();
    // 0x0600000B  slot 65535  RVA 0x01EE3C38
    public static uint get_AK_LE_NATIVE_BITSPERSAMPLE();
    // 0x0600000C  slot 65535  RVA 0x01EE3C94
    public static uint get_AK_LE_NATIVE_SAMPLETYPE();
    // 0x0600000D  slot 65535  RVA 0x01EE3CF0
    public static uint get_AK_LE_NATIVE_INTERLEAVE();
    // 0x0600000E  slot 65535  RVA 0x01EE3D4C
    public static uint DynamicSequenceOpen(ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType);
    // 0x0600000F  slot 65535  RVA 0x01EE3E8C
    public static uint DynamicSequenceOpen(ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x06000010  slot 65535  RVA 0x01EE3FC4
    public static uint DynamicSequenceOpen(ulong in_gameObjectID);
    // 0x06000011  slot 65535  RVA 0x01EE406C
    public static AKRESULT DynamicSequenceClose(uint in_playingID);
    // 0x06000012  slot 65535  RVA 0x01EE40D0
    public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000013  slot 65535  RVA 0x01EE414C
    public static AKRESULT DynamicSequencePlay(uint in_playingID, int in_uTransitionDuration);
    // 0x06000014  slot 65535  RVA 0x01EE41C0
    public static AKRESULT DynamicSequencePlay(uint in_playingID);
    // 0x06000015  slot 65535  RVA 0x01EE4224
    public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000016  slot 65535  RVA 0x01EE42A0
    public static AKRESULT DynamicSequencePause(uint in_playingID, int in_uTransitionDuration);
    // 0x06000017  slot 65535  RVA 0x01EE4314
    public static AKRESULT DynamicSequencePause(uint in_playingID);
    // 0x06000018  slot 65535  RVA 0x01EE4378
    public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000019  slot 65535  RVA 0x01EE43F4
    public static AKRESULT DynamicSequenceResume(uint in_playingID, int in_uTransitionDuration);
    // 0x0600001A  slot 65535  RVA 0x01EE4468
    public static AKRESULT DynamicSequenceResume(uint in_playingID);
    // 0x0600001B  slot 65535  RVA 0x01EE44CC
    public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x0600001C  slot 65535  RVA 0x01EE4548
    public static AKRESULT DynamicSequenceStop(uint in_playingID, int in_uTransitionDuration);
    // 0x0600001D  slot 65535  RVA 0x01EE45BC
    public static AKRESULT DynamicSequenceStop(uint in_playingID);
    // 0x0600001E  slot 65535  RVA 0x01EE4620
    public static AKRESULT DynamicSequenceBreak(uint in_playingID);
    // 0x0600001F  slot 65535  RVA 0x01EE4684
    public static AKRESULT Seek(uint in_playingID, int in_iPosition, bool in_bSeekToNearestMarker);
    // 0x06000020  slot 65535  RVA 0x01EE4700
    public static AKRESULT Seek(uint in_playingID, float in_fPercent, bool in_bSeekToNearestMarker);
    // 0x06000021  slot 65535  RVA 0x01EE4784
    public static AKRESULT DynamicSequenceGetPauseTimes(uint in_playingID, uint out_uTime, uint out_uDuration);
    // 0x06000022  slot 65535  RVA 0x01EE4800
    public static AkPlaylist DynamicSequenceLockPlaylist(uint in_playingID);
    // 0x06000023  slot 65535  RVA 0x01EE48BC
    public static AKRESULT DynamicSequenceUnlockPlaylist(uint in_playingID);
    // 0x06000024  slot 65535  RVA 0x01EE4920
    public static bool IsInitialized();
    // 0x06000025  slot 65535  RVA 0x01EE497C
    public static AKRESULT GetAudioSettings(AkAudioSettings out_audioSettings);
    // 0x06000026  slot 65535  RVA 0x01EE4A08
    public static AkChannelConfig GetSpeakerConfiguration(ulong in_idOutput);
    // 0x06000027  slot 65535  RVA 0x01EE4AB0
    public static AkChannelConfig GetSpeakerConfiguration();
    // 0x06000028  slot 65535  RVA 0x01EE4B50
    public static AKRESULT GetOutputDeviceConfiguration(ulong in_idOutput, AkChannelConfig io_channelConfig, Ak3DAudioSinkCapabilities io_capabilities);
    // 0x06000029  slot 65535  RVA 0x01EE4C1C
    public static AKRESULT GetPanningRule(int out_ePanningRule, ulong in_idOutput);
    // 0x0600002A  slot 65535  RVA 0x01EE4C90
    public static AKRESULT GetPanningRule(int out_ePanningRule);
    // 0x0600002B  slot 65535  RVA 0x01EE4CF4
    public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule, ulong in_idOutput);
    // 0x0600002C  slot 65535  RVA 0x01EE4D68
    public static AKRESULT SetPanningRule(AkPanningRule in_ePanningRule);
    // 0x0600002D  slot 65535  RVA 0x01EE4DCC
    public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, uint io_uNumAngles, float out_fHeightAngle, ulong in_idOutput);
    // 0x0600002E  slot 65535  RVA 0x01EE4E58
    public static AKRESULT GetSpeakerAngles(float[] io_pfSpeakerAngles, uint io_uNumAngles, float out_fHeightAngle);
    // 0x0600002F  slot 65535  RVA 0x01EE4ED4
    public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle, ulong in_idOutput);
    // 0x06000030  slot 65535  RVA 0x01EE4F60
    public static AKRESULT SetSpeakerAngles(float[] in_pfSpeakerAngles, uint in_uNumAngles, float in_fHeightAngle);
    // 0x06000031  slot 65535  RVA 0x01EE4FE4
    public static AKRESULT SetVolumeThreshold(float in_fVolumeThresholdDB);
    // 0x06000032  slot 65535  RVA 0x01EE5050
    public static AKRESULT SetMaxNumVoicesLimit(ushort in_maxNumberVoices);
    // 0x06000033  slot 65535  RVA 0x01EE50B4
    public static AKRESULT RenderAudio(bool in_bAllowSyncRender);
    // 0x06000034  slot 65535  RVA 0x01EE5118
    public static AKRESULT RenderAudio();
    // 0x06000035  slot 65535  RVA 0x01EE5174
    public static AKRESULT RegisterPluginDLL(string in_DllName, string in_DllPath);
    // 0x06000036  slot 65535  RVA 0x01EE51E8
    public static AKRESULT RegisterPluginDLL(string in_DllName);
    // 0x06000037  slot 65535  RVA 0x01EE524C
    public static uint GetIDFromString(string in_pszString);
    // 0x06000038  slot 65535  RVA 0x01EE52B0
    public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x06000039  slot 65535  RVA 0x01EE5430
    public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x0600003A  slot 65535  RVA 0x01EE55A0
    public static uint PostEvent(uint in_eventID, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600003B  slot 65535  RVA 0x01EE56E0
    public static uint PostEvent(uint in_eventID, ulong in_gameObjectID);
    // 0x0600003C  slot 65535  RVA 0x01EE5798
    public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x0600003D  slot 65535  RVA 0x01EE5918
    public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x0600003E  slot 65535  RVA 0x01EE5A88
    public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600003F  slot 65535  RVA 0x01EE5BC8
    public static uint PostEvent(string in_pszEventName, ulong in_gameObjectID);
    // 0x06000040  slot 65535  RVA 0x01EE5C80
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID);
    // 0x06000041  slot 65535  RVA 0x01EE5D24
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000042  slot 65535  RVA 0x01EE5DB8
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration);
    // 0x06000043  slot 65535  RVA 0x01EE5E44
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, ulong in_gameObjectID);
    // 0x06000044  slot 65535  RVA 0x01EE5EC0
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType);
    // 0x06000045  slot 65535  RVA 0x01EE5F34
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID);
    // 0x06000046  slot 65535  RVA 0x01EE5FD8
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000047  slot 65535  RVA 0x01EE606C
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID, int in_uTransitionDuration);
    // 0x06000048  slot 65535  RVA 0x01EE60F8
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, ulong in_gameObjectID);
    // 0x06000049  slot 65535  RVA 0x01EE6174
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType);
    // 0x0600004A  slot 65535  RVA 0x01EE61E8
    public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_playingID);
    // 0x0600004B  slot 65535  RVA 0x01EE636C
    public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600004C  slot 65535  RVA 0x01EE64E0
    public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts, bool in_bAbsoluteOffsets);
    // 0x0600004D  slot 65535  RVA 0x01EE65C4
    public static uint PostMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts);
    // 0x0600004E  slot 65535  RVA 0x01EE66A0
    public static AKRESULT StopMIDIOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_playingID);
    // 0x0600004F  slot 65535  RVA 0x01EE671C
    public static AKRESULT StopMIDIOnEvent(uint in_eventID, ulong in_gameObjectID);
    // 0x06000050  slot 65535  RVA 0x01EE6790
    public static AKRESULT StopMIDIOnEvent(uint in_eventID);
    // 0x06000051  slot 65535  RVA 0x01EE67F4
    public static AKRESULT StopMIDIOnEvent();
    // 0x06000052  slot 65535  RVA 0x01EE6850
    public static AKRESULT PinEventInStreamCache(uint in_eventID, sbyte in_uActivePriority, sbyte in_uInactivePriority);
    // 0x06000053  slot 65535  RVA 0x01EE68CC
    public static AKRESULT PinEventInStreamCache(string in_pszEventName, sbyte in_uActivePriority, sbyte in_uInactivePriority);
    // 0x06000054  slot 65535  RVA 0x01EE6948
    public static AKRESULT UnpinEventInStreamCache(uint in_eventID);
    // 0x06000055  slot 65535  RVA 0x01EE69AC
    public static AKRESULT UnpinEventInStreamCache(string in_pszEventName);
    // 0x06000056  slot 65535  RVA 0x01EE6A10
    public static AKRESULT GetBufferStatusForPinnedEvent(uint in_eventID, float out_fPercentBuffered, int out_bCachePinnedMemoryFull);
    // 0x06000057  slot 65535  RVA 0x01EE6A8C
    public static AKRESULT GetBufferStatusForPinnedEvent(string in_pszEventName, float out_fPercentBuffered, int out_bCachePinnedMemoryFull);
    // 0x06000058  slot 65535  RVA 0x01EE6B08
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x06000059  slot 65535  RVA 0x01EE6B9C
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker);
    // 0x0600005A  slot 65535  RVA 0x01EE6C28
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, int in_iPosition);
    // 0x0600005B  slot 65535  RVA 0x01EE6CA4
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x0600005C  slot 65535  RVA 0x01EE6D38
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker);
    // 0x0600005D  slot 65535  RVA 0x01EE6DC4
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, int in_iPosition);
    // 0x0600005E  slot 65535  RVA 0x01EE6E40
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x0600005F  slot 65535  RVA 0x01EE6EDC
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker);
    // 0x06000060  slot 65535  RVA 0x01EE6F68
    public static AKRESULT SeekOnEvent(uint in_eventID, ulong in_gameObjectID, float in_fPercent);
    // 0x06000061  slot 65535  RVA 0x01EE6FEC
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x06000062  slot 65535  RVA 0x01EE7088
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker);
    // 0x06000063  slot 65535  RVA 0x01EE7114
    public static AKRESULT SeekOnEvent(string in_pszEventName, ulong in_gameObjectID, float in_fPercent);
    // 0x06000064  slot 65535  RVA 0x01EE7198
    public static void CancelEventCallbackCookie(object in_pCookie);
    // 0x06000065  slot 65535  RVA 0x01EE71F8
    public static void CancelEventCallbackGameObject(ulong in_gameObjectID);
    // 0x06000066  slot 65535  RVA 0x01EE725C
    public static void CancelEventCallback(uint in_playingID);
    // 0x06000067  slot 65535  RVA 0x01EE72BC
    public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, int out_puPosition, bool in_bExtrapolate);
    // 0x06000068  slot 65535  RVA 0x01EE7338
    public static AKRESULT GetSourcePlayPosition(uint in_PlayingID, int out_puPosition);
    // 0x06000069  slot 65535  RVA 0x01EE73AC
    public static AKRESULT GetSourceStreamBuffering(uint in_PlayingID, int out_buffering, int out_bIsBuffering);
    // 0x0600006A  slot 65535  RVA 0x01EE7428
    public static void StopAll(ulong in_gameObjectID);
    // 0x0600006B  slot 65535  RVA 0x01EE748C
    public static void StopAll();
    // 0x0600006C  slot 65535  RVA 0x01EE74E8
    public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x0600006D  slot 65535  RVA 0x01EE7564
    public static void StopPlayingID(uint in_playingID, int in_uTransitionDuration);
    // 0x0600006E  slot 65535  RVA 0x01EE75D8
    public static void StopPlayingID(uint in_playingID);
    // 0x0600006F  slot 65535  RVA 0x01EE763C
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x06000070  slot 65535  RVA 0x01EE76C8
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID, int in_uTransitionDuration);
    // 0x06000071  slot 65535  RVA 0x01EE7744
    public static void ExecuteActionOnPlayingID(AkActionOnEventType in_ActionType, uint in_playingID);
    // 0x06000072  slot 65535  RVA 0x01EE77B8
    public static void SetRandomSeed(uint in_uSeed);
    // 0x06000073  slot 65535  RVA 0x01EE781C
    public static void MuteBackgroundMusic(bool in_bMute);
    // 0x06000074  slot 65535  RVA 0x01EE7880
    public static bool GetBackgroundMusicMute();
    // 0x06000075  slot 65535  RVA 0x01EE78DC
    public static AKRESULT SendPluginCustomGameData(uint in_busID, ulong in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, System.IntPtr in_pData, uint in_uSizeInBytes);
    // 0x06000076  slot 65535  RVA 0x01EE7988
    public static AKRESULT UnregisterAllGameObj();
    // 0x06000077  slot 65535  RVA 0x01EE79E4
    public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType);
    // 0x06000078  slot 65535  RVA 0x01EE7A7C
    public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions);
    // 0x06000079  slot 65535  RVA 0x01EE7B04
    public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType);
    // 0x0600007A  slot 65535  RVA 0x01EE7B9C
    public static AKRESULT SetMultiplePositions(ulong in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions);
    // 0x0600007B  slot 65535  RVA 0x01EE7C24
    public static AKRESULT SetScalingFactor(ulong in_GameObjectID, float in_fAttenuationScalingFactor);
    // 0x0600007C  slot 65535  RVA 0x01EE7C98
    public static AKRESULT ClearBanks();
    // 0x0600007D  slot 65535  RVA 0x01EE7CF4
    public static AKRESULT SetBankLoadIOSettings(float in_fThroughput, sbyte in_priority);
    // 0x0600007E  slot 65535  RVA 0x01EC28A4
    public static AKRESULT LoadBank(string in_pszString, uint out_bankID);
    // 0x0600007F  slot 65535  RVA 0x01EE7D68
    public static AKRESULT LoadBank(uint in_bankID);
    // 0x06000080  slot 65535  RVA 0x01EE7DCC
    public static AKRESULT LoadBankMemoryView(System.IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, uint out_bankID);
    // 0x06000081  slot 65535  RVA 0x01EE7E48
    public static AKRESULT LoadBankMemoryCopy(System.IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, uint out_bankID);
    // 0x06000082  slot 65535  RVA 0x01EC4464
    public static AKRESULT LoadBank(string in_pszString, BankCallback in_pfnBankCallback, object in_pCookie, uint out_bankID);
    // 0x06000083  slot 65535  RVA 0x01EE7EC4
    public static AKRESULT LoadBank(uint in_bankID, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000084  slot 65535  RVA 0x01EE7FA4
    public static AKRESULT LoadBankMemoryView(System.IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, BankCallback in_pfnBankCallback, object in_pCookie, uint out_bankID);
    // 0x06000085  slot 65535  RVA 0x01EE809C
    public static AKRESULT LoadBankMemoryCopy(System.IntPtr in_pInMemoryBankPtr, uint in_uInMemoryBankSize, BankCallback in_pfnBankCallback, object in_pCookie, uint out_bankID);
    // 0x06000086  slot 65535  RVA 0x01EC2918
    public static AKRESULT UnloadBank(string in_pszString, System.IntPtr in_pInMemoryBankPtr);
    // 0x06000087  slot 65535  RVA 0x01EC4554
    public static AKRESULT UnloadBank(uint in_bankID, System.IntPtr in_pInMemoryBankPtr);
    // 0x06000088  slot 65535  RVA 0x01EE8194
    public static AKRESULT UnloadBank(string in_pszString, System.IntPtr in_pInMemoryBankPtr, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000089  slot 65535  RVA 0x01EC4818
    public static AKRESULT UnloadBank(uint in_bankID, System.IntPtr in_pInMemoryBankPtr, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x0600008A  slot 65535  RVA 0x01EE8284
    public static void CancelBankCallbackCookie(object in_pCookie);
    // 0x0600008B  slot 65535  RVA 0x01EE82E4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, AkBankContent in_uFlags);
    // 0x0600008C  slot 65535  RVA 0x01EE8360
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString);
    // 0x0600008D  slot 65535  RVA 0x01EE83D4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, AkBankContent in_uFlags);
    // 0x0600008E  slot 65535  RVA 0x01EE8450
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID);
    // 0x0600008F  slot 65535  RVA 0x01EE84C4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags);
    // 0x06000090  slot 65535  RVA 0x01EE85BC
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, string in_pszString, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000091  slot 65535  RVA 0x01EE86AC
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, BankCallback in_pfnBankCallback, object in_pCookie, AkBankContent in_uFlags);
    // 0x06000092  slot 65535  RVA 0x01EE87A4
    public static AKRESULT PrepareBank(AkPreparationType in_PreparationType, uint in_bankID, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000093  slot 65535  RVA 0x01EE8894
    public static AKRESULT ClearPreparedEvents();
    // 0x06000094  slot 65535  RVA 0x01EE88F0
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent);
    // 0x06000095  slot 65535  RVA 0x01EE8BC8
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent);
    // 0x06000096  slot 65535  RVA 0x01EE8C44
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, string[] in_ppszString, uint in_uNumEvent, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000097  slot 65535  RVA 0x01EE8F98
    public static AKRESULT PrepareEvent(AkPreparationType in_PreparationType, uint[] in_pEventID, uint in_uNumEvent, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x06000098  slot 65535  RVA 0x01EE9090
    public static AKRESULT SetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings);
    // 0x06000099  slot 65535  RVA 0x01EE911C
    public static AKRESULT UnsetMedia(AkSourceSettingsArray in_pSourceSettings, uint in_uNumSourceSettings);
    // 0x0600009A  slot 65535  RVA 0x01EE91A8
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs);
    // 0x0600009B  slot 65535  RVA 0x01EE9490
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs);
    // 0x0600009C  slot 65535  RVA 0x01EE9524
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, string in_pszGroupName, string[] in_ppszGameSyncName, uint in_uNumGameSyncs, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x0600009D  slot 65535  RVA 0x01EE9888
    public static AKRESULT PrepareGameSyncs(AkPreparationType in_PreparationType, AkGroupType in_eGameSyncType, uint in_GroupID, uint[] in_paGameSyncID, uint in_uNumGameSyncs, BankCallback in_pfnBankCallback, object in_pCookie);
    // 0x0600009E  slot 65535  RVA 0x01EE9998
    public static AKRESULT AddListener(ulong in_emitterGameObj, ulong in_listenerGameObj);
    // 0x0600009F  slot 65535  RVA 0x01EE9A0C
    public static AKRESULT RemoveListener(ulong in_emitterGameObj, ulong in_listenerGameObj);
    // 0x060000A0  slot 65535  RVA 0x01EE9A80
    public static AKRESULT AddDefaultListener(ulong in_listenerGameObj);
    // 0x060000A1  slot 65535  RVA 0x01EE9AE4
    public static AKRESULT RemoveDefaultListener(ulong in_listenerGameObj);
    // 0x060000A2  slot 65535  RVA 0x01EE9B48
    public static AKRESULT ResetListenersToDefault(ulong in_emitterGameObj);
    // 0x060000A3  slot 65535  RVA 0x01EE9BAC
    public static AKRESULT SetListenerSpatialization(ulong in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets);
    // 0x060000A4  slot 65535  RVA 0x01EE9C60
    public static AKRESULT SetListenerSpatialization(ulong in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig);
    // 0x060000A5  slot 65535  RVA 0x01EE9D04
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000A6  slot 65535  RVA 0x01EE9DA8
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000A7  slot 65535  RVA 0x01EE9E44
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration);
    // 0x060000A8  slot 65535  RVA 0x01EE9ED0
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, ulong in_gameObjectID);
    // 0x060000A9  slot 65535  RVA 0x01EE9F54
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value);
    // 0x060000AA  slot 65535  RVA 0x01EE9FC8
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000AB  slot 65535  RVA 0x01EEA06C
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000AC  slot 65535  RVA 0x01EEA108
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID, int in_uValueChangeDuration);
    // 0x060000AD  slot 65535  RVA 0x01EEA194
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, ulong in_gameObjectID);
    // 0x060000AE  slot 65535  RVA 0x01EEA218
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value);
    // 0x060000AF  slot 65535  RVA 0x01EEA28C
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000B0  slot 65535  RVA 0x01EEA330
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000B1  slot 65535  RVA 0x01EEA3CC
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID, int in_uValueChangeDuration);
    // 0x060000B2  slot 65535  RVA 0x01EEA458
    public static AKRESULT SetRTPCValueByPlayingID(uint in_rtpcID, float in_value, uint in_playingID);
    // 0x060000B3  slot 65535  RVA 0x01EEA4DC
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000B4  slot 65535  RVA 0x01EEA580
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000B5  slot 65535  RVA 0x01EEA61C
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID, int in_uValueChangeDuration);
    // 0x060000B6  slot 65535  RVA 0x01EEA6A8
    public static AKRESULT SetRTPCValueByPlayingID(string in_pszRtpcName, float in_value, uint in_playingID);
    // 0x060000B7  slot 65535  RVA 0x01EEA72C
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000B8  slot 65535  RVA 0x01EEA7C0
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000B9  slot 65535  RVA 0x01EEA84C
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, int in_uValueChangeDuration);
    // 0x060000BA  slot 65535  RVA 0x01EEA8C8
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, ulong in_gameObjectID);
    // 0x060000BB  slot 65535  RVA 0x01EEA93C
    public static AKRESULT ResetRTPCValue(uint in_rtpcID);
    // 0x060000BC  slot 65535  RVA 0x01EEA9A0
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060000BD  slot 65535  RVA 0x01EEAA34
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060000BE  slot 65535  RVA 0x01EEAAC0
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, int in_uValueChangeDuration);
    // 0x060000BF  slot 65535  RVA 0x01EEAB3C
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID);
    // 0x060000C0  slot 65535  RVA 0x01EEABB0
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName);
    // 0x060000C1  slot 65535  RVA 0x01EEAC14
    public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, ulong in_gameObjectID);
    // 0x060000C2  slot 65535  RVA 0x01EEAC90
    public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, ulong in_gameObjectID);
    // 0x060000C3  slot 65535  RVA 0x01EEAD0C
    public static AKRESULT PostTrigger(uint in_triggerID, ulong in_gameObjectID);
    // 0x060000C4  slot 65535  RVA 0x01EEAD80
    public static AKRESULT PostTrigger(string in_pszTrigger, ulong in_gameObjectID);
    // 0x060000C5  slot 65535  RVA 0x01EEADF4
    public static AKRESULT SetState(uint in_stateGroup, uint in_state);
    // 0x060000C6  slot 65535  RVA 0x01EEAE68
    public static AKRESULT SetState(string in_pszStateGroup, string in_pszState);
    // 0x060000C7  slot 65535  RVA 0x01EEAEDC
    public static AKRESULT SetGameObjectAuxSendValues(ulong in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues);
    // 0x060000C8  slot 65535  RVA 0x01EEAF64
    public static AKRESULT SetGameObjectOutputBusVolume(ulong in_emitterObjID, ulong in_listenerObjID, float in_fControlValue);
    // 0x060000C9  slot 65535  RVA 0x01EEAFE8
    public static AKRESULT SetActorMixerEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID);
    // 0x060000CA  slot 65535  RVA 0x01EEB064
    public static AKRESULT SetBusEffect(uint in_audioNodeID, uint in_uFXIndex, uint in_shareSetID);
    // 0x060000CB  slot 65535  RVA 0x01EEB0E0
    public static AKRESULT SetBusEffect(string in_pszBusName, uint in_uFXIndex, uint in_shareSetID);
    // 0x060000CC  slot 65535  RVA 0x01EEB15C
    public static AKRESULT SetOutputDeviceEffect(ulong in_outputDeviceID, uint in_uFXIndex, uint in_FXShareSetID);
    // 0x060000CD  slot 65535  RVA 0x01EEB1D8
    public static AKRESULT SetMixer(uint in_audioNodeID, uint in_shareSetID);
    // 0x060000CE  slot 65535  RVA 0x01EEB24C
    public static AKRESULT SetMixer(string in_pszBusName, uint in_shareSetID);
    // 0x060000CF  slot 65535  RVA 0x01EEB2C0
    public static AKRESULT SetBusConfig(uint in_audioNodeID, AkChannelConfig in_channelConfig);
    // 0x060000D0  slot 65535  RVA 0x01EEB35C
    public static AKRESULT SetBusConfig(string in_pszBusName, AkChannelConfig in_channelConfig);
    // 0x060000D1  slot 65535  RVA 0x01EEB3F8
    public static AKRESULT SetObjectObstructionAndOcclusion(ulong in_EmitterID, ulong in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel);
    // 0x060000D2  slot 65535  RVA 0x01EEB484
    public static AKRESULT SetMultipleObstructionAndOcclusion(ulong in_EmitterID, ulong in_uListenerID, AkObstructionOcclusionValuesArray in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction);
    // 0x060000D3  slot 65535  RVA 0x01EEB528
    public static AKRESULT StartOutputCapture(string in_CaptureFileName);
    // 0x060000D4  slot 65535  RVA 0x01EEB58C
    public static AKRESULT StopOutputCapture();
    // 0x060000D5  slot 65535  RVA 0x01EEB5E8
    public static AKRESULT AddOutputCaptureMarker(string in_MarkerText);
    // 0x060000D6  slot 65535  RVA 0x01EEB64C
    public static uint GetSampleRate();
    // 0x060000D7  slot 65535  RVA 0x01EEB6A8
    public static AKRESULT StartProfilerCapture(string in_CaptureFileName);
    // 0x060000D8  slot 65535  RVA 0x01EEB70C
    public static AKRESULT StopProfilerCapture();
    // 0x060000D9  slot 65535  RVA 0x01EEB768
    public static AKRESULT SetOfflineRenderingFrameTime(float in_fFrameTimeInSeconds);
    // 0x060000DA  slot 65535  RVA 0x01EEB7D4
    public static AKRESULT SetOfflineRendering(bool in_bEnableOfflineRendering);
    // 0x060000DB  slot 65535  RVA 0x01EEB838
    public static AKRESULT RemoveOutput(ulong in_idOutput);
    // 0x060000DC  slot 65535  RVA 0x01EEB89C
    public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId, ulong out_pOutputDeviceId);
    // 0x060000DD  slot 65535  RVA 0x01EEB940
    public static AKRESULT ReplaceOutput(AkOutputSettings in_Settings, ulong in_outputDeviceId);
    // 0x060000DE  slot 65535  RVA 0x01EEB9DC
    public static ulong GetOutputID(uint in_idShareset, uint in_idDevice);
    // 0x060000DF  slot 65535  RVA 0x01EEBA50
    public static ulong GetOutputID(string in_szShareSet, uint in_idDevice);
    // 0x060000E0  slot 65535  RVA 0x01EEBAC4
    public static AKRESULT SetBusDevice(uint in_idBus, uint in_idNewDevice);
    // 0x060000E1  slot 65535  RVA 0x01EEBB38
    public static AKRESULT SetBusDevice(string in_BusName, string in_DeviceName);
    // 0x060000E2  slot 65535  RVA 0x01EEBBAC
    public static AKRESULT GetDeviceList(uint in_ulCompanyID, uint in_ulPluginID, uint io_maxNumDevices, AkDeviceDescriptionArray out_deviceDescriptions);
    // 0x060000E3  slot 65535  RVA 0x01EEBC50
    public static AKRESULT GetDeviceList(uint in_audioDeviceShareSetID, uint io_maxNumDevices, AkDeviceDescriptionArray out_deviceDescriptions);
    // 0x060000E4  slot 65535  RVA 0x01EEBCE4
    public static AKRESULT SetOutputVolume(ulong in_idOutput, float in_fVolume);
    // 0x060000E5  slot 65535  RVA 0x01EEBD58
    public static AKRESULT GetDeviceSpatialAudioSupport(uint in_idDevice);
    // 0x060000E6  slot 65535  RVA 0x01EEBDBC
    public static AKRESULT Suspend(bool in_bRenderAnyway);
    // 0x060000E7  slot 65535  RVA 0x01EEBE20
    public static AKRESULT Suspend();
    // 0x060000E8  slot 65535  RVA 0x01EEBE7C
    public static AKRESULT WakeupFromSuspend();
    // 0x060000E9  slot 65535  RVA 0x01EEBED8
    public static uint GetBufferTick();
    // 0x060000EA  slot 65535  RVA 0x01EEBF34
    public static ulong GetSampleTick();
    // 0x060000EB  slot 65535  RVA 0x01EEBF90
    public static byte get_AK_INVALID_MIDI_CHANNEL();
    // 0x060000EC  slot 65535  RVA 0x01EEBFEC
    public static byte get_AK_INVALID_MIDI_NOTE();
    // 0x060000ED  slot 65535  RVA 0x01EEC048
    public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo, bool in_bExtrapolate);
    // 0x060000EE  slot 65535  RVA 0x01EEC0EC
    public static AKRESULT GetPlayingSegmentInfo(uint in_PlayingID, AkSegmentInfo out_segmentInfo);
    // 0x060000EF  slot 65535  RVA 0x01EEC188
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID, bool in_bIsBus);
    // 0x060000F0  slot 65535  RVA 0x01EEC22C
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID);
    // 0x060000F1  slot 65535  RVA 0x01EEC2C0
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID);
    // 0x060000F2  slot 65535  RVA 0x01EEC34C
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID);
    // 0x060000F3  slot 65535  RVA 0x01EEC3C8
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel);
    // 0x060000F4  slot 65535  RVA 0x01EEC43C
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID, bool in_bIsBus);
    // 0x060000F5  slot 65535  RVA 0x01EEC4E0
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID, uint in_audioNodeID);
    // 0x060000F6  slot 65535  RVA 0x01EEC574
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, ulong in_gameObjID);
    // 0x060000F7  slot 65535  RVA 0x01EEC600
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID);
    // 0x060000F8  slot 65535  RVA 0x01EEC67C
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel);
    // 0x060000F9  slot 65535  RVA 0x01EEC6F0
    public static int GetTimeStamp();
    // 0x060000FA  slot 65535  RVA 0x01EEC74C
    public static void MonitorStreamMgrInit(AkStreamMgrSettings in_streamMgrSettings);
    // 0x060000FB  slot 65535  RVA 0x01EEC7C4
    public static void MonitorStreamingDeviceInit(uint in_deviceID, AkDeviceSettings in_deviceSettings);
    // 0x060000FC  slot 65535  RVA 0x01EEC860
    public static void MonitorStreamingDeviceDestroyed(uint in_deviceID);
    // 0x060000FD  slot 65535  RVA 0x01EEC8C4
    public static void MonitorStreamMgrTerm();
    // 0x060000FE  slot 65535  RVA 0x01EEC920
    public static uint GetNumNonZeroBits(uint in_uWord);
    // 0x060000FF  slot 65535  RVA 0x01EEC984
    public static uint GetNextPowerOfTwo(uint in_uValue);
    // 0x06000100  slot 65535  RVA 0x01EEC9E8
    public static uint ROTL32(uint x, uint r);
    // 0x06000101  slot 65535  RVA 0x01EECA5C
    public static ulong ROTL64(ulong x, ulong r);
    // 0x06000102  slot 65535  RVA 0x01EECAD0
    public static void AkGetDefaultHighPriorityThreadProperties(AkThreadProperties out_threadProperties);
    // 0x06000103  slot 65535  RVA 0x01EECB48
    public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments, uint in_idSequence);
    // 0x06000104  slot 65535  RVA 0x01EECBD4
    public static uint ResolveDialogueEvent(uint in_eventID, uint[] in_aArgumentValues, uint in_uNumArguments);
    // 0x06000105  slot 65535  RVA 0x01EECC50
    public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, int out_iValue);
    // 0x06000106  slot 65535  RVA 0x01EECCCC
    public static AKRESULT GetDialogueEventCustomPropertyValue(uint in_eventID, uint in_uPropID, float out_fValue);
    // 0x06000107  slot 65535  RVA 0x01EECD48
    public static AKRESULT GetPosition(ulong in_GameObjectID, AkTransform out_rPosition);
    // 0x06000108  slot 65535  RVA 0x01EECDD0
    public static AKRESULT GetListenerPosition(ulong in_uIndex, AkTransform out_rPosition);
    // 0x06000109  slot 65535  RVA 0x01EECE58
    public static AKRESULT GetRTPCValue(uint in_rtpcID, ulong in_gameObjectID, uint in_playingID, float out_rValue, int io_rValueType);
    // 0x0600010A  slot 65535  RVA 0x01EECEEC
    public static AKRESULT GetRTPCValue(string in_pszRtpcName, ulong in_gameObjectID, uint in_playingID, float out_rValue, int io_rValueType);
    // 0x0600010B  slot 65535  RVA 0x01EECF80
    public static AKRESULT GetSwitch(uint in_switchGroup, ulong in_gameObjectID, uint out_rSwitchState);
    // 0x0600010C  slot 65535  RVA 0x01EECFFC
    public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, ulong in_GameObj, uint out_rSwitchState);
    // 0x0600010D  slot 65535  RVA 0x01EED078
    public static AKRESULT GetState(uint in_stateGroup, uint out_rState);
    // 0x0600010E  slot 65535  RVA 0x01EED0EC
    public static AKRESULT GetState(string in_pstrStateGroupName, uint out_rState);
    // 0x0600010F  slot 65535  RVA 0x01EED160
    public static AKRESULT GetGameObjectAuxSendValues(ulong in_gameObjectID, AkAuxSendArray out_paAuxSendValues, uint io_ruNumSendValues);
    // 0x06000110  slot 65535  RVA 0x01EED1E8
    public static AKRESULT GetGameObjectDryLevelValue(ulong in_EmitterID, ulong in_ListenerID, float out_rfControlValue);
    // 0x06000111  slot 65535  RVA 0x01EED264
    public static AKRESULT GetObjectObstructionAndOcclusion(ulong in_EmitterID, ulong in_ListenerID, float out_rfObstructionLevel, float out_rfOcclusionLevel);
    // 0x06000112  slot 65535  RVA 0x01EED2F0
    public static AKRESULT QueryAudioObjectIDs(uint in_eventID, uint io_ruNumItems, AkObjectInfoArray out_aObjectInfos);
    // 0x06000113  slot 65535  RVA 0x01EED384
    public static AKRESULT QueryAudioObjectIDs(string in_pszEventName, uint io_ruNumItems, AkObjectInfoArray out_aObjectInfos);
    // 0x06000114  slot 65535  RVA 0x01EED418
    public static AKRESULT GetPositioningInfo(uint in_ObjectID, AkPositioningInfo out_rPositioningInfo);
    // 0x06000115  slot 65535  RVA 0x01EED4B4
    public static bool GetIsGameObjectActive(ulong in_GameObjId);
    // 0x06000116  slot 65535  RVA 0x01EED518
    public static float GetMaxRadius(ulong in_GameObjId);
    // 0x06000117  slot 65535  RVA 0x01EED57C
    public static uint GetEventIDFromPlayingID(uint in_playingID);
    // 0x06000118  slot 65535  RVA 0x01EED5E0
    public static ulong GetGameObjectFromPlayingID(uint in_playingID);
    // 0x06000119  slot 65535  RVA 0x01EED644
    public static AKRESULT GetPlayingIDsFromGameObject(ulong in_GameObjId, uint io_ruNumIDs, uint[] out_aPlayingIDs);
    // 0x0600011A  slot 65535  RVA 0x01EED6C0
    public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, int out_iValue);
    // 0x0600011B  slot 65535  RVA 0x01EED73C
    public static AKRESULT GetCustomPropertyValue(uint in_ObjectID, uint in_uPropID, float out_fValue);
    // 0x0600011C  slot 65535  RVA 0x01EED7B8
    public static void AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(uint io_uChannelMask);
    // 0x0600011D  slot 65535  RVA 0x01EED81C
    public static void AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(uint io_uChannelMask);
    // 0x0600011E  slot 65535  RVA 0x01EED880
    public static void AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(uint io_uChannelMask);
    // 0x0600011F  slot 65535  RVA 0x01EED8E4
    public static byte ChannelMaskToNumChannels(uint in_uChannelMask);
    // 0x06000120  slot 65535  RVA 0x01EED948
    public static uint ChannelMaskFromNumChannels(uint in_uNumChannels);
    // 0x06000121  slot 65535  RVA 0x01EED9AC
    public static byte ChannelBitToIndex(uint in_uChannelBit, uint in_uChannelMask);
    // 0x06000122  slot 65535  RVA 0x01EEDA20
    public static bool HasSurroundChannels(uint in_uChannelMask);
    // 0x06000123  slot 65535  RVA 0x01EEDA84
    public static bool HasStrictlyOnePairOfSurroundChannels(uint in_uChannelMask);
    // 0x06000124  slot 65535  RVA 0x01EEDAE8
    public static bool HasSideAndRearChannels(uint in_uChannelMask);
    // 0x06000125  slot 65535  RVA 0x01EEDB4C
    public static bool HasHeightChannels(uint in_uChannelMask);
    // 0x06000126  slot 65535  RVA 0x01EEDBB0
    public static uint BackToSideChannels(uint in_uChannelMask);
    // 0x06000127  slot 65535  RVA 0x01EEDC14
    public static uint StdChannelIndexToDisplayIndex(AkChannelOrdering in_eOrdering, uint in_uChannelMask, uint in_uChannelIdx);
    // 0x06000128  slot 65535  RVA 0x01EEDC90
    public static float get_kDefaultMaxPathLength();
    // 0x06000129  slot 65535  RVA 0x01EEDCEC
    public static uint get_kDefaultDiffractionMaxEdges();
    // 0x0600012A  slot 65535  RVA 0x01EEDD48
    public static uint get_kDefaultDiffractionMaxPaths();
    // 0x0600012B  slot 65535  RVA 0x01EEDDA4
    public static float get_kMaxDiffraction();
    // 0x0600012C  slot 65535  RVA 0x01EEDE00
    public static uint get_kDiffractionMaxEdges();
    // 0x0600012D  slot 65535  RVA 0x01EEDE5C
    public static uint get_kDiffractionMaxPaths();
    // 0x0600012E  slot 65535  RVA 0x01EEDEB8
    public static uint get_kPortalToPortalDiffractionMaxPaths();
    // 0x0600012F  slot 65535  RVA 0x01EEDF14
    public static AKRESULT SetGameObjectRadius(ulong in_gameObjectID, float in_outerRadius, float in_innerRadius);
    // 0x06000130  slot 65535  RVA 0x01EEDF90
    public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, uint in_AuxBusID, ulong in_roomID, ulong in_gameObjectID);
    // 0x06000131  slot 65535  RVA 0x01EEE04C
    public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, ulong in_gameObjectID);
    // 0x06000132  slot 65535  RVA 0x01EEE0C8
    public static AKRESULT ClearImageSources(uint in_AuxBusID, ulong in_gameObjectID);
    // 0x06000133  slot 65535  RVA 0x01EEE13C
    public static AKRESULT ClearImageSources(uint in_AuxBusID);
    // 0x06000134  slot 65535  RVA 0x01EEE1A0
    public static AKRESULT ClearImageSources();
    // 0x06000135  slot 65535  RVA 0x01EEE1FC
    public static AKRESULT RemoveGeometry(ulong in_SetID);
    // 0x06000136  slot 65535  RVA 0x01EEE260
    public static AKRESULT QueryReflectionPaths(ulong in_gameObjectID, uint in_positionIndex, UnityEngine.Vector3 out_listenerPos, UnityEngine.Vector3 out_emitterPos, AkReflectionPathInfoArray out_aPaths, uint io_uArraySize);
    // 0x06000137  slot 65535  RVA 0x01EEE31C
    public static AKRESULT RemoveRoom(ulong in_RoomID);
    // 0x06000138  slot 65535  RVA 0x01EEE380
    public static AKRESULT RemovePortal(ulong in_PortalID);
    // 0x06000139  slot 65535  RVA 0x01EEE3E4
    public static AKRESULT SetGameObjectInRoom(ulong in_gameObjectID, ulong in_CurrentRoomID);
    // 0x0600013A  slot 65535  RVA 0x01EEE458
    public static AKRESULT SetReflectionsOrder(uint in_uReflectionsOrder, bool in_bUpdatePaths);
    // 0x0600013B  slot 65535  RVA 0x01EEE4CC
    public static AKRESULT SetNumberOfPrimaryRays(uint in_uNbPrimaryRays);
    // 0x0600013C  slot 65535  RVA 0x01EEE530
    public static AKRESULT SetEarlyReflectionsAuxSend(ulong in_gameObjectID, uint in_auxBusID);
    // 0x0600013D  slot 65535  RVA 0x01EEE5A4
    public static AKRESULT SetEarlyReflectionsVolume(ulong in_gameObjectID, float in_fSendVolume);
    // 0x0600013E  slot 65535  RVA 0x01EEE618
    public static AKRESULT SetPortalObstructionAndOcclusion(ulong in_PortalID, float in_fObstruction, float in_fOcclusion);
    // 0x0600013F  slot 65535  RVA 0x01EEE694
    public static AKRESULT SetGameObjectToPortalObstruction(ulong in_gameObjectID, ulong in_PortalID, float in_fObstruction);
    // 0x06000140  slot 65535  RVA 0x01EEE718
    public static AKRESULT SetPortalToPortalObstruction(ulong in_PortalID0, ulong in_PortalID1, float in_fObstruction);
    // 0x06000141  slot 65535  RVA 0x01EEE79C
    public static AKRESULT QueryWetDiffraction(ulong in_portal, float out_wetDiffraction);
    // 0x06000142  slot 65535  RVA 0x01EEE810
    public static AKRESULT QueryDiffractionPaths(ulong in_gameObjectID, uint in_positionIndex, UnityEngine.Vector3 out_listenerPos, UnityEngine.Vector3 out_emitterPos, AkDiffractionPathInfoArray out_aPaths, uint io_uArraySize);
    // 0x06000143  slot 65535  RVA 0x01EEE8CC
    public static AKRESULT ResetStochasticEngine();
    // 0x06000144  slot 65535  RVA 0x01EEE928
    public static AKRESULT GetFastPathSettings(AkInitSettings in_settings, AkPlatformInitSettings in_pfSettings);
    // 0x06000145  slot 65535  RVA 0x01ED4438
    public static void SetErrorLogger(ErrorLoggerInteropDelegate logger);
    // 0x06000146  slot 65535  RVA 0x01ED460C
    public static void SetErrorLogger();
    // 0x06000147  slot 65535  RVA 0x01EBF8E0
    public static void SetAudioInputCallbacks(AudioSamplesInteropDelegate getAudioSamples, AudioFormatInteropDelegate getAudioFormat);
    // 0x06000148  slot 65535  RVA 0x01EEE9EC
    public static AKRESULT Init(AkInitializationSettings settings);
    // 0x06000149  slot 65535  RVA 0x01EEEA78
    public static AKRESULT InitSpatialAudio(AkSpatialAudioInitSettings settings);
    // 0x0600014A  slot 65535  RVA 0x01EEEAF0
    public static AKRESULT InitCommunication(AkCommunicationSettings settings);
    // 0x0600014B  slot 65535  RVA 0x01EEEB7C
    public static void Term();
    // 0x0600014C  slot 65535  RVA 0x01EEEBD8
    public static AKRESULT RegisterGameObjInternal(ulong in_GameObj);
    // 0x0600014D  slot 65535  RVA 0x01EEEC3C
    public static AKRESULT UnregisterGameObjInternal(ulong in_GameObj);
    // 0x0600014E  slot 65535  RVA 0x01EEECA0
    public static AKRESULT RegisterGameObjInternal_WithName(ulong in_GameObj, string in_pszObjName);
    // 0x0600014F  slot 65535  RVA 0x01EEED14
    public static AKRESULT SetBasePath(string in_pszBasePath);
    // 0x06000150  slot 65535  RVA 0x01EEED78
    public static AKRESULT SetCurrentLanguage(string in_pszAudioSrcPath);
    // 0x06000151  slot 65535  RVA 0x01EEEDDC
    public static AKRESULT LoadFilePackage(string in_pszFilePackageName, uint out_uPackageID);
    // 0x06000152  slot 65535  RVA 0x01EEEE50
    public static AKRESULT AddBasePath(string in_pszBasePath);
    // 0x06000153  slot 65535  RVA 0x01EEEEB4
    public static AKRESULT SetGameName(string in_GameName);
    // 0x06000154  slot 65535  RVA 0x01EEEF18
    public static AKRESULT SetDecodedBankPath(string in_DecodedPath);
    // 0x06000155  slot 65535  RVA 0x01EEEF7C
    public static AKRESULT LoadAndDecodeBank(string in_pszString, bool in_bSaveDecodedBank, uint out_bankID);
    // 0x06000156  slot 65535  RVA 0x01EEEFF8
    public static AKRESULT LoadAndDecodeBankFromMemory(System.IntPtr in_BankData, uint in_BankDataSize, bool in_bSaveDecodedBank, string in_DecodedBankName, bool in_bIsLanguageSpecific, uint out_bankID);
    // 0x06000157  slot 65535  RVA 0x01EEF09C
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x06000158  slot 65535  RVA 0x01EEF21C
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x06000159  slot 65535  RVA 0x01EEF38C
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600015A  slot 65535  RVA 0x01EEF4CC
    public static uint PostEventOnRoom(string in_pszEventName, ulong in_roomID);
    // 0x0600015B  slot 65535  RVA 0x01EEF584
    public static string GetCurrentLanguage();
    // 0x0600015C  slot 65535  RVA 0x01EEF61C
    public static AKRESULT UnloadFilePackage(uint in_uPackageID);
    // 0x0600015D  slot 65535  RVA 0x01EEF680
    public static AKRESULT UnloadAllFilePackages();
    // 0x0600015E  slot 65535  RVA 0x01EEF6DC
    public static AKRESULT SetObjectPosition(ulong in_GameObjectID, UnityEngine.Vector3 Pos, UnityEngine.Vector3 Front, UnityEngine.Vector3 Top);
    // 0x0600015F  slot 65535  RVA 0x01EEF7E8
    public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, uint io_pcPositions, bool in_bExtrapolate);
    // 0x06000160  slot 65535  RVA 0x01EEF88C
    public static AKRESULT GetSourceMultiplePlayPositions(uint in_PlayingID, uint[] out_audioNodeID, uint[] out_mediaID, int[] out_msTime, uint io_pcPositions);
    // 0x06000161  slot 65535  RVA 0x01EEF920
    public static AKRESULT SetListeners(ulong in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners);
    // 0x06000162  slot 65535  RVA 0x01EEF99C
    public static AKRESULT SetDefaultListeners(ulong[] in_pListenerObjs, uint in_uNumListeners);
    // 0x06000163  slot 65535  RVA 0x01EEFA10
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, ulong out_pDeviceID, ulong[] in_pListenerIDs, uint in_uNumListeners);
    // 0x06000164  slot 65535  RVA 0x01EEFAC4
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, ulong out_pDeviceID, ulong[] in_pListenerIDs);
    // 0x06000165  slot 65535  RVA 0x01EEFB68
    public static AKRESULT AddOutput(AkOutputSettings in_Settings, ulong out_pDeviceID);
    // 0x06000166  slot 65535  RVA 0x01EEFC04
    public static AKRESULT AddOutput(AkOutputSettings in_Settings);
    // 0x06000167  slot 65535  RVA 0x01EEFC90
    public static void GetDefaultStreamSettings(AkStreamMgrSettings out_settings);
    // 0x06000168  slot 65535  RVA 0x01EEFD08
    public static void GetDefaultDeviceSettings(AkDeviceSettings out_settings);
    // 0x06000169  slot 65535  RVA 0x01EEFD94
    public static void GetDefaultMusicSettings(AkMusicSettings out_settings);
    // 0x0600016A  slot 65535  RVA 0x01EEFE20
    public static void GetDefaultInitSettings(AkInitSettings out_settings);
    // 0x0600016B  slot 65535  RVA 0x01EEFEAC
    public static void GetDefaultPlatformInitSettings(AkPlatformInitSettings out_settings);
    // 0x0600016C  slot 65535  RVA 0x01EEFF38
    public static uint GetMajorMinorVersion();
    // 0x0600016D  slot 65535  RVA 0x01EEFF94
    public static uint GetSubminorBuildVersion();
    // 0x0600016E  slot 65535  RVA 0x01EEFFF0
    public static void StartResourceMonitoring();
    // 0x0600016F  slot 65535  RVA 0x01EF004C
    public static void StopResourceMonitoring();
    // 0x06000170  slot 65535  RVA 0x01EF00A8
    public static void GetResourceMonitorDataSummary(AkResourceMonitorDataSummary resourceMonitorDataSummary);
    // 0x06000171  slot 65535  RVA 0x01EF0134
    public static void StartDeviceCapture(ulong in_idOutputDeviceID);
    // 0x06000172  slot 65535  RVA 0x01EF0198
    public static void StopDeviceCapture(ulong in_idOutputDeviceID);
    // 0x06000173  slot 65535  RVA 0x01EF01FC
    public static void ClearCaptureData();
    // 0x06000174  slot 65535  RVA 0x01EF0258
    public static uint UpdateCaptureSampleCount(ulong in_idOutputDeviceID);
    // 0x06000175  slot 65535  RVA 0x01EF02BC
    public static uint GetCaptureSamples(ulong in_idOutputDeviceID, float[] out_pSamples, uint in_uBufferSize);
    // 0x06000176  slot 65535  RVA 0x01EF0338
    public static AKRESULT SetRoomPortal(ulong in_PortalID, ulong FrontRoom, ulong BackRoom, AkTransform Transform, AkExtent Extent, bool bEnabled, string in_pName);
    // 0x06000177  slot 65535  RVA 0x01EF041C
    public static AKRESULT SetRoom(ulong in_RoomID, AkRoomParams in_roomParams, ulong GeometryID, string in_pName);
    // 0x06000178  slot 65535  RVA 0x01EF04D0
    public static AKRESULT RegisterSpatialAudioListener(ulong in_gameObjectID);
    // 0x06000179  slot 65535  RVA 0x01EF0534
    public static AKRESULT UnregisterSpatialAudioListener(ulong in_gameObjectID);
    // 0x0600017A  slot 65535  RVA 0x01EF0598
    public static AKRESULT SetGeometry(ulong in_GeomSetID, AkTriangleArray Triangles, uint NumTriangles, UnityEngine.Vector3[] Vertices, uint NumVertices, AkAcousticSurfaceArray Surfaces, uint NumSurfaces, ulong RoomID, bool EnableDiffraction, bool EnableDiffractionOnBoundaryEdges, bool EnableTriangles);
    // 0x0600017B  slot 65535  RVA 0x01EF06F4
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x0600017C  slot 65535  RVA 0x01EF0874
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x0600017D  slot 65535  RVA 0x01EF09E4
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600017E  slot 65535  RVA 0x01EF0B24
    public static uint PostEventOnRoom(uint in_eventID, ulong in_roomID);
    // 0x0600017F  slot 65535  RVA 0x01ECD14C
    public static string StringFromIntPtrOSString(System.IntPtr ptr);
    // 0x06000180  slot 65535  RVA 0x01EBDC40
    public static string StringFromIntPtrString(System.IntPtr ptr);
    // 0x06000181  slot 65535  RVA 0x01EF0BDC
    public static string StringFromIntPtrWString(System.IntPtr ptr);
    // 0x06000182  slot 65535  RVA 0x01EF0C40
    private static ulong InternalGameObjectHash(UnityEngine.GameObject gameObject);
    // 0x06000183  slot 65535  RVA 0x01EF0CD0
    public static void set_GameObjectHash(GameObjectHashFunction value);
    // 0x06000184  slot 65535  RVA 0x01EC0EA8
    public static ulong GetAkGameObjectID(UnityEngine.GameObject gameObject);
    // 0x06000185  slot 65535  RVA 0x01EF0D80
    public static AKRESULT RegisterGameObj(UnityEngine.GameObject gameObject);
    // 0x06000186  slot 65535  RVA 0x01EF0EE4
    public static AKRESULT RegisterGameObj(UnityEngine.GameObject gameObject, string name);
    // 0x06000187  slot 65535  RVA 0x01EF0FA8
    public static AKRESULT UnregisterGameObj(UnityEngine.GameObject gameObject);
    // 0x06000188  slot 65535  RVA 0x01EF110C
    public static string get_WwiseVersion();
    // 0x06000189  slot 65535  RVA 0x01EF1304
    public static AKRESULT SetObjectPosition(UnityEngine.GameObject gameObject, UnityEngine.Transform transform);
    // 0x0600018A  slot 65535  RVA 0x01EF1448
    public static AKRESULT SetObjectPosition(UnityEngine.GameObject gameObject, float posX, float posY, float posZ, float frontX, float frontY, float frontZ, float topX, float topY, float topZ);
    // 0x0600018B  slot 65535  RVA 0x01EC1B10
    public static void PreGameObjectAPICall(UnityEngine.GameObject gameObject, ulong id);
    // 0x0600018C  slot 65535  RVA 0x01EF1558
    private static void PreGameObjectAPICallUserHook(UnityEngine.GameObject gameObject, ulong id);
    // 0x0600018D  slot 65535  RVA 0x01EF0E34
    private static void PostRegisterGameObjUserHook(AKRESULT result, UnityEngine.GameObject gameObject, ulong id);
    // 0x0600018E  slot 65535  RVA 0x01EF105C
    private static void PostUnregisterGameObjUserHook(AKRESULT result, UnityEngine.GameObject gameObject, ulong id);
    // 0x0600018F  slot 65535  RVA 0x01EF1618
    public static uint DynamicSequenceOpen(UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, AkDynamicSequenceType in_eDynamicSequenceType);
    // 0x06000190  slot 65535  RVA 0x01EF179C
    public static uint DynamicSequenceOpen(UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x06000191  slot 65535  RVA 0x01EF1918
    public static uint DynamicSequenceOpen(UnityEngine.GameObject in_gameObjectID);
    // 0x06000192  slot 65535  RVA 0x01EF1A04
    public static uint PostEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x06000193  slot 65535  RVA 0x01EF1BC8
    public static uint PostEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x06000194  slot 65535  RVA 0x01EBF3B8
    public static uint PostEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x06000195  slot 65535  RVA 0x01EF1D7C
    public static uint PostEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID);
    // 0x06000196  slot 65535  RVA 0x01EF1E78
    public static uint PostEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources, uint in_PlayingID);
    // 0x06000197  slot 65535  RVA 0x01EF203C
    public static uint PostEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x06000198  slot 65535  RVA 0x01EBF75C
    public static uint PostEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x06000199  slot 65535  RVA 0x01EF21F0
    public static uint PostEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID);
    // 0x0600019A  slot 65535  RVA 0x01EF22EC
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID);
    // 0x0600019B  slot 65535  RVA 0x01EF23D4
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x0600019C  slot 65535  RVA 0x01EF24AC
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration);
    // 0x0600019D  slot 65535  RVA 0x01EF257C
    public static AKRESULT ExecuteActionOnEvent(uint in_eventID, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID);
    // 0x0600019E  slot 65535  RVA 0x01EF263C
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve, uint in_PlayingID);
    // 0x0600019F  slot 65535  RVA 0x01EF2724
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060001A0  slot 65535  RVA 0x01EF27FC
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID, int in_uTransitionDuration);
    // 0x060001A1  slot 65535  RVA 0x01EF28CC
    public static AKRESULT ExecuteActionOnEvent(string in_pszEventName, AkActionOnEventType in_ActionType, UnityEngine.GameObject in_gameObjectID);
    // 0x060001A2  slot 65535  RVA 0x01EF298C
    public static AKRESULT PostMIDIOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, AkMIDIPostArray in_pPosts, ushort in_uNumPosts);
    // 0x060001A3  slot 65535  RVA 0x01EF2A68
    public static AKRESULT StopMIDIOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001A4  slot 65535  RVA 0x01EF2B20
    public static AKRESULT StopMIDIOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_playingID);
    // 0x060001A5  slot 65535  RVA 0x01EF2BE0
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x060001A6  slot 65535  RVA 0x01EF2CB8
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker);
    // 0x060001A7  slot 65535  RVA 0x01EF2D88
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, int in_iPosition);
    // 0x060001A8  slot 65535  RVA 0x01EF2E48
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x060001A9  slot 65535  RVA 0x01EF2F20
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, int in_iPosition, bool in_bSeekToNearestMarker);
    // 0x060001AA  slot 65535  RVA 0x01EF2FF0
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, int in_iPosition);
    // 0x060001AB  slot 65535  RVA 0x01EF30B0
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x060001AC  slot 65535  RVA 0x01EF3190
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker);
    // 0x060001AD  slot 65535  RVA 0x01EF3260
    public static AKRESULT SeekOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, float in_fPercent);
    // 0x060001AE  slot 65535  RVA 0x01EF3328
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker, uint in_PlayingID);
    // 0x060001AF  slot 65535  RVA 0x01EF3408
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, float in_fPercent, bool in_bSeekToNearestMarker);
    // 0x060001B0  slot 65535  RVA 0x01EF34D8
    public static AKRESULT SeekOnEvent(string in_pszEventName, UnityEngine.GameObject in_gameObjectID, float in_fPercent);
    // 0x060001B1  slot 65535  RVA 0x01EF35A0
    public static void CancelEventCallbackGameObject(UnityEngine.GameObject in_gameObjectID);
    // 0x060001B2  slot 65535  RVA 0x01EF3648
    public static void StopAll(UnityEngine.GameObject in_gameObjectID);
    // 0x060001B3  slot 65535  RVA 0x01EF36F0
    public static AKRESULT SendPluginCustomGameData(uint in_busID, UnityEngine.GameObject in_busObjectID, AkPluginType in_eType, uint in_uCompanyID, uint in_uPluginID, System.IntPtr in_pData, uint in_uSizeInBytes);
    // 0x060001B4  slot 65535  RVA 0x01EF37E0
    public static AKRESULT SetMultiplePositions(UnityEngine.GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType);
    // 0x060001B5  slot 65535  RVA 0x01EF38B0
    public static AKRESULT SetMultiplePositions(UnityEngine.GameObject in_GameObjectID, AkPositionArray in_pPositions, ushort in_NumPositions);
    // 0x060001B6  slot 65535  RVA 0x01EF3970
    public static AKRESULT SetMultiplePositions(UnityEngine.GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions, AkMultiPositionType in_eMultiPositionType);
    // 0x060001B7  slot 65535  RVA 0x01EF3A40
    public static AKRESULT SetMultiplePositions(UnityEngine.GameObject in_GameObjectID, AkChannelEmitterArray in_pPositions, ushort in_NumPositions);
    // 0x060001B8  slot 65535  RVA 0x01EF3B00
    public static AKRESULT SetScalingFactor(UnityEngine.GameObject in_GameObjectID, float in_fAttenuationScalingFactor);
    // 0x060001B9  slot 65535  RVA 0x01EF3BB0
    public static AKRESULT AddListener(UnityEngine.GameObject in_emitterGameObj, UnityEngine.GameObject in_listenerGameObj);
    // 0x060001BA  slot 65535  RVA 0x01EF3C80
    public static AKRESULT RemoveListener(UnityEngine.GameObject in_emitterGameObj, UnityEngine.GameObject in_listenerGameObj);
    // 0x060001BB  slot 65535  RVA 0x01EF3D50
    public static AKRESULT AddDefaultListener(UnityEngine.GameObject in_listenerGameObj);
    // 0x060001BC  slot 65535  RVA 0x01EF3DF8
    public static AKRESULT RemoveDefaultListener(UnityEngine.GameObject in_listenerGameObj);
    // 0x060001BD  slot 65535  RVA 0x01EF3EA0
    public static AKRESULT ResetListenersToDefault(UnityEngine.GameObject in_emitterGameObj);
    // 0x060001BE  slot 65535  RVA 0x01EF3F48
    public static AKRESULT SetListenerSpatialization(UnityEngine.GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig, float[] in_pVolumeOffsets);
    // 0x060001BF  slot 65535  RVA 0x01EF4040
    public static AKRESULT SetListenerSpatialization(UnityEngine.GameObject in_uListenerID, bool in_bSpatialized, AkChannelConfig in_channelConfig);
    // 0x060001C0  slot 65535  RVA 0x01EF4128
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060001C1  slot 65535  RVA 0x01EF4210
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060001C2  slot 65535  RVA 0x01EF42F0
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration);
    // 0x060001C3  slot 65535  RVA 0x01EF43C0
    public static AKRESULT SetRTPCValue(uint in_rtpcID, float in_value, UnityEngine.GameObject in_gameObjectID);
    // 0x060001C4  slot 65535  RVA 0x01EF4488
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060001C5  slot 65535  RVA 0x01EF4570
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060001C6  slot 65535  RVA 0x01EF4650
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration);
    // 0x060001C7  slot 65535  RVA 0x01EF4720
    public static AKRESULT SetRTPCValue(string in_pszRtpcName, float in_value, UnityEngine.GameObject in_gameObjectID);
    // 0x060001C8  slot 65535  RVA 0x01EF47E8
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060001C9  slot 65535  RVA 0x01EF48C0
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060001CA  slot 65535  RVA 0x01EF4990
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration);
    // 0x060001CB  slot 65535  RVA 0x01EF4A50
    public static AKRESULT ResetRTPCValue(uint in_rtpcID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001CC  slot 65535  RVA 0x01EF4B08
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve, bool in_bBypassInternalValueInterpolation);
    // 0x060001CD  slot 65535  RVA 0x01EF4BE0
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration, AkCurveInterpolation in_eFadeCurve);
    // 0x060001CE  slot 65535  RVA 0x01EF4CB0
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, UnityEngine.GameObject in_gameObjectID, int in_uValueChangeDuration);
    // 0x060001CF  slot 65535  RVA 0x01EF4D70
    public static AKRESULT ResetRTPCValue(string in_pszRtpcName, UnityEngine.GameObject in_gameObjectID);
    // 0x060001D0  slot 65535  RVA 0x01EF4E28
    public static AKRESULT SetSwitch(uint in_switchGroup, uint in_switchState, UnityEngine.GameObject in_gameObjectID);
    // 0x060001D1  slot 65535  RVA 0x01EF4EE8
    public static AKRESULT SetSwitch(string in_pszSwitchGroup, string in_pszSwitchState, UnityEngine.GameObject in_gameObjectID);
    // 0x060001D2  slot 65535  RVA 0x01EF4FA8
    public static AKRESULT PostTrigger(uint in_triggerID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001D3  slot 65535  RVA 0x01EF5060
    public static AKRESULT PostTrigger(string in_pszTrigger, UnityEngine.GameObject in_gameObjectID);
    // 0x060001D4  slot 65535  RVA 0x01EF5118
    public static AKRESULT SetGameObjectAuxSendValues(UnityEngine.GameObject in_gameObjectID, AkAuxSendArray in_aAuxSendValues, uint in_uNumSendValues);
    // 0x060001D5  slot 65535  RVA 0x01EF51E4
    public static AKRESULT SetGameObjectOutputBusVolume(UnityEngine.GameObject in_emitterObjID, UnityEngine.GameObject in_listenerObjID, float in_fControlValue);
    // 0x060001D6  slot 65535  RVA 0x01EF52C4
    public static AKRESULT SetObjectObstructionAndOcclusion(UnityEngine.GameObject in_EmitterID, UnityEngine.GameObject in_ListenerID, float in_fObstructionLevel, float in_fOcclusionLevel);
    // 0x060001D7  slot 65535  RVA 0x01EF53AC
    public static AKRESULT SetMultipleObstructionAndOcclusion(UnityEngine.GameObject in_EmitterID, UnityEngine.GameObject in_uListenerID, AkObstructionOcclusionValuesArray in_fObstructionOcclusionValues, uint in_uNumOcclusionObstruction);
    // 0x060001D8  slot 65535  RVA 0x01EF54AC
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus);
    // 0x060001D9  slot 65535  RVA 0x01EF5594
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID, uint in_audioNodeID);
    // 0x060001DA  slot 65535  RVA 0x01EF566C
    public static AKRESULT PostCode(AkMonitorErrorCode in_eError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID);
    // 0x060001DB  slot 65535  RVA 0x01EF573C
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID, uint in_audioNodeID, bool in_bIsBus);
    // 0x060001DC  slot 65535  RVA 0x01EF5824
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID, uint in_audioNodeID);
    // 0x060001DD  slot 65535  RVA 0x01EF58FC
    public static AKRESULT PostString(string in_pszError, AkMonitorErrorLevel in_eErrorLevel, uint in_playingID, UnityEngine.GameObject in_gameObjID);
    // 0x060001DE  slot 65535  RVA 0x01EF59CC
    public static AKRESULT GetPosition(UnityEngine.GameObject in_GameObjectID, AkTransform out_rPosition);
    // 0x060001DF  slot 65535  RVA 0x01EF5A8C
    public static AKRESULT GetListenerPosition(UnityEngine.GameObject in_uIndex, AkTransform out_rPosition);
    // 0x060001E0  slot 65535  RVA 0x01EF5B58
    public static AKRESULT GetRTPCValue(uint in_rtpcID, UnityEngine.GameObject in_gameObjectID, uint in_playingID, float out_rValue, int io_rValueType);
    // 0x060001E1  slot 65535  RVA 0x01EF5C30
    public static AKRESULT GetRTPCValue(string in_pszRtpcName, UnityEngine.GameObject in_gameObjectID, uint in_playingID, float out_rValue, int io_rValueType);
    // 0x060001E2  slot 65535  RVA 0x01EF5D08
    public static AKRESULT GetSwitch(uint in_switchGroup, UnityEngine.GameObject in_gameObjectID, uint out_rSwitchState);
    // 0x060001E3  slot 65535  RVA 0x01EF5DC8
    public static AKRESULT GetSwitch(string in_pstrSwitchGroupName, UnityEngine.GameObject in_GameObj, uint out_rSwitchState);
    // 0x060001E4  slot 65535  RVA 0x01EF5E80
    public static AKRESULT GetGameObjectAuxSendValues(UnityEngine.GameObject in_gameObjectID, AkAuxSendArray out_paAuxSendValues, uint io_ruNumSendValues);
    // 0x060001E5  slot 65535  RVA 0x01EF5F4C
    public static AKRESULT GetGameObjectDryLevelValue(UnityEngine.GameObject in_EmitterID, UnityEngine.GameObject in_ListenerID, float out_rfControlValue);
    // 0x060001E6  slot 65535  RVA 0x01EF6024
    public static AKRESULT GetObjectObstructionAndOcclusion(UnityEngine.GameObject in_EmitterID, UnityEngine.GameObject in_ListenerID, float out_rfObstructionLevel, float out_rfOcclusionLevel);
    // 0x060001E7  slot 65535  RVA 0x01EF610C
    public static bool GetIsGameObjectActive(UnityEngine.GameObject in_GameObjId);
    // 0x060001E8  slot 65535  RVA 0x01EF61B4
    public static float GetMaxRadius(UnityEngine.GameObject in_GameObjId);
    // 0x060001E9  slot 65535  RVA 0x01EF625C
    public static AKRESULT GetPlayingIDsFromGameObject(UnityEngine.GameObject in_GameObjId, uint io_ruNumIDs, uint[] out_aPlayingIDs);
    // 0x060001EA  slot 65535  RVA 0x01EF631C
    public static AKRESULT SetImageSource(uint in_srcID, AkImageSourceSettings in_info, uint in_AuxBusID, ulong in_roomID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001EB  slot 65535  RVA 0x01EF641C
    public static AKRESULT RemoveImageSource(uint in_srcID, uint in_AuxBusID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001EC  slot 65535  RVA 0x01EF64DC
    public static AKRESULT ClearImageSources(uint in_AuxBusID, UnityEngine.GameObject in_gameObjectID);
    // 0x060001ED  slot 65535  RVA 0x01EF6594
    public static AKRESULT QueryReflectionPaths(UnityEngine.GameObject in_gameObjectID, uint in_positionIndex, UnityEngine.Vector3 out_listenerPos, UnityEngine.Vector3 out_emitterPos, AkReflectionPathInfoArray out_aPaths, uint io_uArraySize);
    // 0x060001EE  slot 65535  RVA 0x01EF6694
    public static AKRESULT SetGameObjectInRoom(UnityEngine.GameObject in_gameObjectID, ulong in_CurrentRoomID);
    // 0x060001EF  slot 65535  RVA 0x01EF674C
    public static AKRESULT SetEarlyReflectionsAuxSend(UnityEngine.GameObject in_gameObjectID, uint in_auxBusID);
    // 0x060001F0  slot 65535  RVA 0x01EF6804
    public static AKRESULT SetEarlyReflectionsVolume(UnityEngine.GameObject in_gameObjectID, float in_fSendVolume);
    // 0x060001F1  slot 65535  RVA 0x01EF68BC
    public static AKRESULT QueryDiffractionPaths(UnityEngine.GameObject in_gameObjectID, uint in_positionIndex, UnityEngine.Vector3 out_listenerPos, UnityEngine.Vector3 out_emitterPos, AkDiffractionPathInfoArray out_aPaths, uint io_uArraySize);
    // 0x060001F2  slot 65535  RVA 0x01EF69BC
    public static AKRESULT RegisterGameObjInternal(UnityEngine.GameObject in_GameObj);
    // 0x060001F3  slot 65535  RVA 0x01EF6A5C
    public static AKRESULT UnregisterGameObjInternal(UnityEngine.GameObject in_GameObj);
    // 0x060001F4  slot 65535  RVA 0x01EF6AFC
    public static AKRESULT RegisterGameObjInternal_WithName(UnityEngine.GameObject in_GameObj, string in_pszObjName);
    // 0x060001F5  slot 65535  RVA 0x01EF6BAC
    public static AKRESULT SetObjectPosition(UnityEngine.GameObject in_GameObjectID, UnityEngine.Vector3 Pos, UnityEngine.Vector3 Front, UnityEngine.Vector3 Top);
    // 0x060001F6  slot 65535  RVA 0x01EF6CB4
    public static AKRESULT SetListeners(UnityEngine.GameObject in_emitterGameObj, ulong[] in_pListenerGameObjs, uint in_uNumListeners);
    // 0x060001F7  slot 65535  RVA 0x01EF6D74
    public static AKRESULT RegisterSpatialAudioListener(UnityEngine.GameObject in_gameObjectID);
    // 0x060001F8  slot 65535  RVA 0x01EF6E1C
    public static AKRESULT UnregisterSpatialAudioListener(UnityEngine.GameObject in_gameObjectID);
    // 0x060001F9  slot 65535  RVA 0x01EF6EC4
    public void .ctor();
    // 0x060001FA  slot 65535  RVA 0x01EF6ECC
    private static void .cctor();
    // 0x17000001
    public T AK_INVALID_PIPELINE_ID { get; set; }
    // 0x17000002
    public T AK_INVALID_AUDIO_OBJECT_ID { get; set; }
    // 0x17000003
    public T AK_SOUNDBANK_VERSION { get; set; }
    // 0x17000004
    public T AK_INT { get; set; }
    // 0x17000005
    public T AK_FLOAT { get; set; }
    // 0x17000006
    public T AK_INTERLEAVED { get; set; }
    // 0x17000007
    public T AK_NONINTERLEAVED { get; set; }
    // 0x17000008
    public T AK_LE_NATIVE_BITSPERSAMPLE { get; set; }
    // 0x17000009
    public T AK_LE_NATIVE_SAMPLETYPE { get; set; }
    // 0x1700000A
    public TProcessor AK_LE_NATIVE_INTERLEAVE { get; set; }
    // 0x1700000B
    public T AK_INVALID_MIDI_CHANNEL { get; set; }
    // 0x1700000C
    public T AK_INVALID_MIDI_NOTE { get; set; }
    // 0x1700000D
    public TResult kDefaultMaxPathLength { get; set; }
    // 0x1700000E
    public TResult kDefaultDiffractionMaxEdges { get; set; }
    // 0x1700000F
    public T kDefaultDiffractionMaxPaths { get; set; }
    // 0x17000010
    public T kMaxDiffraction { get; set; }
    // 0x17000011
    public InstanceType kDiffractionMaxEdges { get; set; }
    // 0x17000012
    public FieldType kDiffractionMaxPaths { get; set; }
    // 0x17000013
    public FieldType kPortalToPortalDiffractionMaxPaths { get; set; }
    // 0x17000014
    public void GameObjectHash { get; set; }
    // 0x17000015
    public T WwiseVersion { get; set; }
  }

  // token 0x02000005
  public sealed enum AkAudioAPI
  {
    // 0x04000179
    int value__;
    // 0x0400017A
    AkAudioAPI AkAudioAPI_AAudio;
    // 0x0400017B
    AkAudioAPI AkAudioAPI_OpenSL_ES;
    // 0x0400017C
    AkAudioAPI AkAudioAPI_Default;
  }

  // token 0x02000007
  public sealed enum AkCommSystem
  {
    // 0x0400017F
    int value__;
    // 0x04000180
    AkCommSystem AkCommSystem_Socket;
    // 0x04000181
    AkCommSystem AkCommSystem_HTCS;
  }

  // token 0x02000006
  public class AkCommunicationSettings
  {
    // 0x0400017D
    System.IntPtr swigCPtr;
    // 0x0400017E
    bool swigCMemOwn;
    // 0x06000201  slot 65535  RVA 0x01ECC604
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000202  slot 65535  RVA 0x01ECC644
    internal static System.IntPtr getCPtr(AkCommunicationSettings obj);
    // 0x06000203  slot 5  RVA 0x01ECC690
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000204  slot 1  RVA 0x01ECC730
    protected virtual void Finalize();
    // 0x06000205  slot 4  RVA 0x01ECC6B8
    public virtual sealed void Dispose();
    // 0x06000206  slot 6  RVA 0x01ECC7A4
    protected virtual void Dispose(bool disposing);
    // 0x06000207  slot 65535  RVA 0x01EC5570
    public void .ctor();
    // 0x06000208  slot 65535  RVA 0x01ECACBC
    public void set_uPoolSize(uint value);
    // 0x06000209  slot 65535  RVA 0x01ECC920
    public uint get_uPoolSize();
    // 0x0600020A  slot 65535  RVA 0x01ECAD34
    public void set_uDiscoveryBroadcastPort(ushort value);
    // 0x0600020B  slot 65535  RVA 0x01ECC988
    public ushort get_uDiscoveryBroadcastPort();
    // 0x0600020C  slot 65535  RVA 0x01ECADAC
    public void set_uCommandPort(ushort value);
    // 0x0600020D  slot 65535  RVA 0x01ECC9F0
    public ushort get_uCommandPort();
    // 0x0600020E  slot 65535  RVA 0x01ECAE24
    public void set_uNotificationPort(ushort value);
    // 0x0600020F  slot 65535  RVA 0x01ECCA58
    public ushort get_uNotificationPort();
    // 0x06000210  slot 65535  RVA 0x01ECAF14
    public void set_commSystem(AkCommSystem value);
    // 0x06000211  slot 65535  RVA 0x01ECCAC0
    public AkCommSystem get_commSystem();
    // 0x06000212  slot 65535  RVA 0x01ECAE9C
    public void set_bInitSystemLib(bool value);
    // 0x06000213  slot 65535  RVA 0x01ECCB28
    public bool get_bInitSystemLib();
    // 0x06000214  slot 65535  RVA 0x01ECAF8C
    public void set_szAppNetworkName(string value);
    // 0x06000215  slot 65535  RVA 0x01ECCB90
    public string get_szAppNetworkName();
    // 0x17000016
    public T uPoolSize { get; set; }
    // 0x17000017
    public T uDiscoveryBroadcastPort { get; set; }
    // 0x17000018
    public TProcessor uCommandPort { get; set; }
    // 0x17000019
    public FieldType uNotificationPort { get; set; }
    // 0x1700001A
    public ReturnType commSystem { get; set; }
    // 0x1700001B
    public FieldType bInitSystemLib { get; set; }
    // 0x1700001C
    public FieldType szAppNetworkName { get; set; }
  }

  // token 0x02000008
  public class AkPlatformInitSettings
  {
    // 0x04000182
    System.IntPtr swigCPtr;
    // 0x04000183
    bool swigCMemOwn;
    // 0x06000216  slot 65535  RVA 0x01ED3640
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000217  slot 65535  RVA 0x01ED35F4
    internal static System.IntPtr getCPtr(AkPlatformInitSettings obj);
    // 0x06000218  slot 5  RVA 0x01EDB174
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000219  slot 1  RVA 0x01EDB214
    protected virtual void Finalize();
    // 0x0600021A  slot 4  RVA 0x01EDB19C
    public virtual sealed void Dispose();
    // 0x0600021B  slot 6  RVA 0x01EDB288
    protected virtual void Dispose(bool disposing);
    // 0x0600021C  slot 65535  RVA 0x01EDB404
    public void set_threadLEngine(AkThreadProperties value);
    // 0x0600021D  slot 65535  RVA 0x01EDB490
    public AkThreadProperties get_threadLEngine();
    // 0x0600021E  slot 65535  RVA 0x01EDB554
    public void set_threadOutputMgr(AkThreadProperties value);
    // 0x0600021F  slot 65535  RVA 0x01EDB5E0
    public AkThreadProperties get_threadOutputMgr();
    // 0x06000220  slot 65535  RVA 0x01EDB6A4
    public void set_threadBankManager(AkThreadProperties value);
    // 0x06000221  slot 65535  RVA 0x01EDB730
    public AkThreadProperties get_threadBankManager();
    // 0x06000222  slot 65535  RVA 0x01EDB7F4
    public void set_threadMonitor(AkThreadProperties value);
    // 0x06000223  slot 65535  RVA 0x01EDB880
    public AkThreadProperties get_threadMonitor();
    // 0x06000224  slot 65535  RVA 0x01EDB944
    public void set_eAudioAPI(AkAudioAPI value);
    // 0x06000225  slot 65535  RVA 0x01EDB9BC
    public AkAudioAPI get_eAudioAPI();
    // 0x06000226  slot 65535  RVA 0x01ECC338
    public void set_uSampleRate(uint value);
    // 0x06000227  slot 65535  RVA 0x01EDBA24
    public uint get_uSampleRate();
    // 0x06000228  slot 65535  RVA 0x01ECC3EC
    public void set_uNumRefillsInVoice(ushort value);
    // 0x06000229  slot 65535  RVA 0x01EDBA8C
    public ushort get_uNumRefillsInVoice();
    // 0x0600022A  slot 65535  RVA 0x01EDBAF4
    public void set_bRoundFrameSizeToHWSize(bool value);
    // 0x0600022B  slot 65535  RVA 0x01EDBB6C
    public bool get_bRoundFrameSizeToHWSize();
    // 0x0600022C  slot 65535  RVA 0x01EDBBD4
    public void set_bVerboseSink(bool value);
    // 0x0600022D  slot 65535  RVA 0x01EDBC4C
    public bool get_bVerboseSink();
    // 0x1700001D
    public T threadLEngine { get; set; }
    // 0x1700001E
    public T threadOutputMgr { get; set; }
    // 0x1700001F
    public T threadBankManager { get; set; }
    // 0x17000020
    public ArrayType threadMonitor { get; set; }
    // 0x17000021
    public ReturnType eAudioAPI { get; set; }
    // 0x17000022
    public FieldType uSampleRate { get; set; }
    // 0x17000023
    public FieldType uNumRefillsInVoice { get; set; }
    // 0x17000024
    public ReturnType bRoundFrameSizeToHWSize { get; set; }
    // 0x17000025
    public ReturnType bVerboseSink { get; set; }
  }

  // token 0x02000009
  internal class AkSoundEnginePINVOKE
  {
    // 0x0600022E  slot 65535  RVA 0x02E879B8
    private static void .cctor();
    // 0x0600022F  slot 65535  RVA 0x02E879BC
    public static uint CSharp_AK_INVALID_PIPELINE_ID_get();
    // 0x06000230  slot 65535  RVA 0x02E87A30
    public static ulong CSharp_AK_INVALID_AUDIO_OBJECT_ID_get();
    // 0x06000231  slot 65535  RVA 0x02E87AA4
    public static uint CSharp_AK_SOUNDBANK_VERSION_get();
    // 0x06000232  slot 65535  RVA 0x02E87B18
    public static void CSharp_AkAudioSettings_uNumSamplesPerFrame_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000233  slot 65535  RVA 0x02E87BA8
    public static uint CSharp_AkAudioSettings_uNumSamplesPerFrame_get(System.IntPtr jarg1);
    // 0x06000234  slot 65535  RVA 0x02E87C28
    public static void CSharp_AkAudioSettings_uNumSamplesPerSecond_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000235  slot 65535  RVA 0x02E87CB8
    public static uint CSharp_AkAudioSettings_uNumSamplesPerSecond_get(System.IntPtr jarg1);
    // 0x06000236  slot 65535  RVA 0x02E87D38
    public static System.IntPtr CSharp_new_AkAudioSettings();
    // 0x06000237  slot 65535  RVA 0x02E87DAC
    public static void CSharp_delete_AkAudioSettings(System.IntPtr jarg1);
    // 0x06000238  slot 65535  RVA 0x02E87E2C
    public static void CSharp_AkDeviceDescription_idDevice_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000239  slot 65535  RVA 0x02E87EBC
    public static uint CSharp_AkDeviceDescription_idDevice_get(System.IntPtr jarg1);
    // 0x0600023A  slot 65535  RVA 0x02E87F3C
    public static void CSharp_AkDeviceDescription_deviceName_set(System.IntPtr jarg1, string jarg2);
    // 0x0600023B  slot 65535  RVA 0x02E87FE0
    public static System.IntPtr CSharp_AkDeviceDescription_deviceName_get(System.IntPtr jarg1);
    // 0x0600023C  slot 65535  RVA 0x02E88060
    public static void CSharp_AkDeviceDescription_deviceStateMask_set(System.IntPtr jarg1, int jarg2);
    // 0x0600023D  slot 65535  RVA 0x02E880F0
    public static int CSharp_AkDeviceDescription_deviceStateMask_get(System.IntPtr jarg1);
    // 0x0600023E  slot 65535  RVA 0x02E88170
    public static void CSharp_AkDeviceDescription_isDefaultDevice_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600023F  slot 65535  RVA 0x02E88200
    public static bool CSharp_AkDeviceDescription_isDefaultDevice_get(System.IntPtr jarg1);
    // 0x06000240  slot 65535  RVA 0x02E88288
    public static void CSharp_AkDeviceDescription_Clear(System.IntPtr jarg1);
    // 0x06000241  slot 65535  RVA 0x02E88308
    public static int CSharp_AkDeviceDescription_GetSizeOf();
    // 0x06000242  slot 65535  RVA 0x02E8837C
    public static void CSharp_AkDeviceDescription_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000243  slot 65535  RVA 0x02E8840C
    public static System.IntPtr CSharp_new_AkDeviceDescription();
    // 0x06000244  slot 65535  RVA 0x02E88480
    public static void CSharp_delete_AkDeviceDescription(System.IntPtr jarg1);
    // 0x06000245  slot 65535  RVA 0x02E88500
    public static UnityEngine.Vector3 CSharp_AkTransform_Position(System.IntPtr jarg1);
    // 0x06000246  slot 65535  RVA 0x02E88580
    public static UnityEngine.Vector3 CSharp_AkTransform_OrientationFront(System.IntPtr jarg1);
    // 0x06000247  slot 65535  RVA 0x02E88600
    public static UnityEngine.Vector3 CSharp_AkTransform_OrientationTop(System.IntPtr jarg1);
    // 0x06000248  slot 65535  RVA 0x02E88680
    public static void CSharp_AkTransform_Set__SWIG_0(System.IntPtr jarg1, UnityEngine.Vector3 jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4);
    // 0x06000249  slot 65535  RVA 0x02E88760
    public static void CSharp_AkTransform_Set__SWIG_1(System.IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7, float jarg8, float jarg9, float jarg10);
    // 0x0600024A  slot 65535  RVA 0x02E88848
    public static void CSharp_AkTransform_SetPosition__SWIG_0(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x0600024B  slot 65535  RVA 0x02E888F0
    public static void CSharp_AkTransform_SetPosition__SWIG_1(System.IntPtr jarg1, float jarg2, float jarg3, float jarg4);
    // 0x0600024C  slot 65535  RVA 0x02E88998
    public static void CSharp_AkTransform_SetOrientation__SWIG_0(System.IntPtr jarg1, UnityEngine.Vector3 jarg2, UnityEngine.Vector3 jarg3);
    // 0x0600024D  slot 65535  RVA 0x02E88A60
    public static void CSharp_AkTransform_SetOrientation__SWIG_1(System.IntPtr jarg1, float jarg2, float jarg3, float jarg4, float jarg5, float jarg6, float jarg7);
    // 0x0600024E  slot 65535  RVA 0x02E88B28
    public static System.IntPtr CSharp_new_AkTransform();
    // 0x0600024F  slot 65535  RVA 0x02E88B9C
    public static void CSharp_delete_AkTransform(System.IntPtr jarg1);
    // 0x06000250  slot 65535  RVA 0x02E88C1C
    public static void CSharp_AkObstructionOcclusionValues_occlusion_set(System.IntPtr jarg1, float jarg2);
    // 0x06000251  slot 65535  RVA 0x02E88CAC
    public static float CSharp_AkObstructionOcclusionValues_occlusion_get(System.IntPtr jarg1);
    // 0x06000252  slot 65535  RVA 0x02E88D2C
    public static void CSharp_AkObstructionOcclusionValues_obstruction_set(System.IntPtr jarg1, float jarg2);
    // 0x06000253  slot 65535  RVA 0x02E88DBC
    public static float CSharp_AkObstructionOcclusionValues_obstruction_get(System.IntPtr jarg1);
    // 0x06000254  slot 65535  RVA 0x02E88E3C
    public static void CSharp_AkObstructionOcclusionValues_Clear(System.IntPtr jarg1);
    // 0x06000255  slot 65535  RVA 0x02E88EBC
    public static int CSharp_AkObstructionOcclusionValues_GetSizeOf();
    // 0x06000256  slot 65535  RVA 0x02E88F30
    public static void CSharp_AkObstructionOcclusionValues_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000257  slot 65535  RVA 0x02E88FC0
    public static System.IntPtr CSharp_new_AkObstructionOcclusionValues();
    // 0x06000258  slot 65535  RVA 0x02E89034
    public static void CSharp_delete_AkObstructionOcclusionValues(System.IntPtr jarg1);
    // 0x06000259  slot 65535  RVA 0x02E890B4
    public static void CSharp_AkChannelEmitter_position_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600025A  slot 65535  RVA 0x02E89144
    public static System.IntPtr CSharp_AkChannelEmitter_position_get(System.IntPtr jarg1);
    // 0x0600025B  slot 65535  RVA 0x02E891C4
    public static void CSharp_AkChannelEmitter_uInputChannels_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600025C  slot 65535  RVA 0x02E89254
    public static uint CSharp_AkChannelEmitter_uInputChannels_get(System.IntPtr jarg1);
    // 0x0600025D  slot 65535  RVA 0x02E892D4
    public static void CSharp_delete_AkChannelEmitter(System.IntPtr jarg1);
    // 0x0600025E  slot 65535  RVA 0x02E89354
    public static void CSharp_AkAuxSendValue_listenerID_set(System.IntPtr jarg1, ulong jarg2);
    // 0x0600025F  slot 65535  RVA 0x02E893E4
    public static ulong CSharp_AkAuxSendValue_listenerID_get(System.IntPtr jarg1);
    // 0x06000260  slot 65535  RVA 0x02E89464
    public static void CSharp_AkAuxSendValue_auxBusID_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000261  slot 65535  RVA 0x02E894F4
    public static uint CSharp_AkAuxSendValue_auxBusID_get(System.IntPtr jarg1);
    // 0x06000262  slot 65535  RVA 0x02E89574
    public static void CSharp_AkAuxSendValue_fControlValue_set(System.IntPtr jarg1, float jarg2);
    // 0x06000263  slot 65535  RVA 0x02E89604
    public static float CSharp_AkAuxSendValue_fControlValue_get(System.IntPtr jarg1);
    // 0x06000264  slot 65535  RVA 0x02E89684
    public static void CSharp_AkAuxSendValue_Set(System.IntPtr jarg1, ulong jarg2, uint jarg3, float jarg4);
    // 0x06000265  slot 65535  RVA 0x02E8972C
    public static bool CSharp_AkAuxSendValue_IsSame(System.IntPtr jarg1, ulong jarg2, uint jarg3);
    // 0x06000266  slot 65535  RVA 0x02E897CC
    public static int CSharp_AkAuxSendValue_GetSizeOf();
    // 0x06000267  slot 65535  RVA 0x02E89840
    public static void CSharp_delete_AkAuxSendValue(System.IntPtr jarg1);
    // 0x06000268  slot 65535  RVA 0x02E898C0
    public static System.IntPtr CSharp_new_AkRamp__SWIG_0();
    // 0x06000269  slot 65535  RVA 0x02E89934
    public static System.IntPtr CSharp_new_AkRamp__SWIG_1(float jarg1, float jarg2);
    // 0x0600026A  slot 65535  RVA 0x02E899C4
    public static void CSharp_AkRamp_fPrev_set(System.IntPtr jarg1, float jarg2);
    // 0x0600026B  slot 65535  RVA 0x02E89A54
    public static float CSharp_AkRamp_fPrev_get(System.IntPtr jarg1);
    // 0x0600026C  slot 65535  RVA 0x02E89AD4
    public static void CSharp_AkRamp_fNext_set(System.IntPtr jarg1, float jarg2);
    // 0x0600026D  slot 65535  RVA 0x02E89B64
    public static float CSharp_AkRamp_fNext_get(System.IntPtr jarg1);
    // 0x0600026E  slot 65535  RVA 0x02E89BE4
    public static void CSharp_delete_AkRamp(System.IntPtr jarg1);
    // 0x0600026F  slot 65535  RVA 0x02E89C64
    public static ushort CSharp_AK_INT_get();
    // 0x06000270  slot 65535  RVA 0x02E89CD8
    public static ushort CSharp_AK_FLOAT_get();
    // 0x06000271  slot 65535  RVA 0x02E89D4C
    public static byte CSharp_AK_INTERLEAVED_get();
    // 0x06000272  slot 65535  RVA 0x02E89DC0
    public static byte CSharp_AK_NONINTERLEAVED_get();
    // 0x06000273  slot 65535  RVA 0x02E89E34
    public static uint CSharp_AK_LE_NATIVE_BITSPERSAMPLE_get();
    // 0x06000274  slot 65535  RVA 0x02E89EA8
    public static uint CSharp_AK_LE_NATIVE_SAMPLETYPE_get();
    // 0x06000275  slot 65535  RVA 0x02E89F1C
    public static uint CSharp_AK_LE_NATIVE_INTERLEAVE_get();
    // 0x06000276  slot 65535  RVA 0x02E89F90
    public static void CSharp_AkAudioFormat_uSampleRate_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000277  slot 65535  RVA 0x02E8A020
    public static uint CSharp_AkAudioFormat_uSampleRate_get(System.IntPtr jarg1);
    // 0x06000278  slot 65535  RVA 0x02E8A0A0
    public static void CSharp_AkAudioFormat_channelConfig_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000279  slot 65535  RVA 0x02E8A130
    public static System.IntPtr CSharp_AkAudioFormat_channelConfig_get(System.IntPtr jarg1);
    // 0x0600027A  slot 65535  RVA 0x02E8A1B0
    public static void CSharp_AkAudioFormat_uBitsPerSample_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600027B  slot 65535  RVA 0x02E8A240
    public static uint CSharp_AkAudioFormat_uBitsPerSample_get(System.IntPtr jarg1);
    // 0x0600027C  slot 65535  RVA 0x02E8A2C0
    public static void CSharp_AkAudioFormat_uBlockAlign_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600027D  slot 65535  RVA 0x02E8A350
    public static uint CSharp_AkAudioFormat_uBlockAlign_get(System.IntPtr jarg1);
    // 0x0600027E  slot 65535  RVA 0x02E8A3D0
    public static void CSharp_AkAudioFormat_uTypeID_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600027F  slot 65535  RVA 0x02E8A460
    public static uint CSharp_AkAudioFormat_uTypeID_get(System.IntPtr jarg1);
    // 0x06000280  slot 65535  RVA 0x02E8A4E0
    public static void CSharp_AkAudioFormat_uInterleaveID_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000281  slot 65535  RVA 0x02E8A570
    public static uint CSharp_AkAudioFormat_uInterleaveID_get(System.IntPtr jarg1);
    // 0x06000282  slot 65535  RVA 0x02E8A5F0
    public static uint CSharp_AkAudioFormat_GetNumChannels(System.IntPtr jarg1);
    // 0x06000283  slot 65535  RVA 0x02E8A670
    public static uint CSharp_AkAudioFormat_GetBitsPerSample(System.IntPtr jarg1);
    // 0x06000284  slot 65535  RVA 0x02E8A6F0
    public static uint CSharp_AkAudioFormat_GetBlockAlign(System.IntPtr jarg1);
    // 0x06000285  slot 65535  RVA 0x02E8A770
    public static uint CSharp_AkAudioFormat_GetTypeID(System.IntPtr jarg1);
    // 0x06000286  slot 65535  RVA 0x02E8A7F0
    public static uint CSharp_AkAudioFormat_GetInterleaveID(System.IntPtr jarg1);
    // 0x06000287  slot 65535  RVA 0x02E8A870
    public static void CSharp_AkAudioFormat_SetAll(System.IntPtr jarg1, uint jarg2, System.IntPtr jarg3, uint jarg4, uint jarg5, uint jarg6, uint jarg7);
    // 0x06000288  slot 65535  RVA 0x02E8A938
    public static System.IntPtr CSharp_new_AkAudioFormat();
    // 0x06000289  slot 65535  RVA 0x02E8A9AC
    public static void CSharp_delete_AkAudioFormat(System.IntPtr jarg1);
    // 0x0600028A  slot 65535  RVA 0x02E8AA2C
    public static System.IntPtr CSharp_new_Ak3dData();
    // 0x0600028B  slot 65535  RVA 0x02E8AAA0
    public static void CSharp_Ak3dData_xform_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600028C  slot 65535  RVA 0x02E8AB30
    public static System.IntPtr CSharp_Ak3dData_xform_get(System.IntPtr jarg1);
    // 0x0600028D  slot 65535  RVA 0x02E8ABB0
    public static void CSharp_Ak3dData_spread_set(System.IntPtr jarg1, float jarg2);
    // 0x0600028E  slot 65535  RVA 0x02E8AC40
    public static float CSharp_Ak3dData_spread_get(System.IntPtr jarg1);
    // 0x0600028F  slot 65535  RVA 0x02E8ACC0
    public static void CSharp_Ak3dData_focus_set(System.IntPtr jarg1, float jarg2);
    // 0x06000290  slot 65535  RVA 0x02E8AD50
    public static float CSharp_Ak3dData_focus_get(System.IntPtr jarg1);
    // 0x06000291  slot 65535  RVA 0x02E8ADD0
    public static void CSharp_Ak3dData_uEmitterChannelMask_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000292  slot 65535  RVA 0x02E8AE60
    public static uint CSharp_Ak3dData_uEmitterChannelMask_get(System.IntPtr jarg1);
    // 0x06000293  slot 65535  RVA 0x02E8AEE0
    public static void CSharp_delete_Ak3dData(System.IntPtr jarg1);
    // 0x06000294  slot 65535  RVA 0x02E8AF60
    public static System.IntPtr CSharp_new_AkBehavioralPositioningData();
    // 0x06000295  slot 65535  RVA 0x02E8AFD4
    public static void CSharp_AkBehavioralPositioningData_center_set(System.IntPtr jarg1, float jarg2);
    // 0x06000296  slot 65535  RVA 0x02E8B064
    public static float CSharp_AkBehavioralPositioningData_center_get(System.IntPtr jarg1);
    // 0x06000297  slot 65535  RVA 0x02E8B0E4
    public static void CSharp_AkBehavioralPositioningData_panLR_set(System.IntPtr jarg1, float jarg2);
    // 0x06000298  slot 65535  RVA 0x02E8B174
    public static float CSharp_AkBehavioralPositioningData_panLR_get(System.IntPtr jarg1);
    // 0x06000299  slot 65535  RVA 0x02E8B1F4
    public static void CSharp_AkBehavioralPositioningData_panBF_set(System.IntPtr jarg1, float jarg2);
    // 0x0600029A  slot 65535  RVA 0x02E8B284
    public static float CSharp_AkBehavioralPositioningData_panBF_get(System.IntPtr jarg1);
    // 0x0600029B  slot 65535  RVA 0x02E8B304
    public static void CSharp_AkBehavioralPositioningData_panDU_set(System.IntPtr jarg1, float jarg2);
    // 0x0600029C  slot 65535  RVA 0x02E8B394
    public static float CSharp_AkBehavioralPositioningData_panDU_get(System.IntPtr jarg1);
    // 0x0600029D  slot 65535  RVA 0x02E8B414
    public static void CSharp_AkBehavioralPositioningData_panSpatMix_set(System.IntPtr jarg1, float jarg2);
    // 0x0600029E  slot 65535  RVA 0x02E8B4A4
    public static float CSharp_AkBehavioralPositioningData_panSpatMix_get(System.IntPtr jarg1);
    // 0x0600029F  slot 65535  RVA 0x02E8B524
    public static void CSharp_AkBehavioralPositioningData_spatMode_set(System.IntPtr jarg1, int jarg2);
    // 0x060002A0  slot 65535  RVA 0x02E8B5B4
    public static int CSharp_AkBehavioralPositioningData_spatMode_get(System.IntPtr jarg1);
    // 0x060002A1  slot 65535  RVA 0x02E8B634
    public static void CSharp_AkBehavioralPositioningData_panType_set(System.IntPtr jarg1, int jarg2);
    // 0x060002A2  slot 65535  RVA 0x02E8B6C4
    public static int CSharp_AkBehavioralPositioningData_panType_get(System.IntPtr jarg1);
    // 0x060002A3  slot 65535  RVA 0x02E8B744
    public static void CSharp_AkBehavioralPositioningData_enableHeightSpread_set(System.IntPtr jarg1, bool jarg2);
    // 0x060002A4  slot 65535  RVA 0x02E8B7D4
    public static bool CSharp_AkBehavioralPositioningData_enableHeightSpread_get(System.IntPtr jarg1);
    // 0x060002A5  slot 65535  RVA 0x02E8B85C
    public static void CSharp_delete_AkBehavioralPositioningData(System.IntPtr jarg1);
    // 0x060002A6  slot 65535  RVA 0x02E8B8DC
    public static void CSharp_AkPositioningData_threeD_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002A7  slot 65535  RVA 0x02E8B96C
    public static System.IntPtr CSharp_AkPositioningData_threeD_get(System.IntPtr jarg1);
    // 0x060002A8  slot 65535  RVA 0x02E8B9EC
    public static void CSharp_AkPositioningData_behavioral_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002A9  slot 65535  RVA 0x02E8BA7C
    public static System.IntPtr CSharp_AkPositioningData_behavioral_get(System.IntPtr jarg1);
    // 0x060002AA  slot 65535  RVA 0x02E8BAFC
    public static System.IntPtr CSharp_new_AkPositioningData();
    // 0x060002AB  slot 65535  RVA 0x02E8BB70
    public static void CSharp_delete_AkPositioningData(System.IntPtr jarg1);
    // 0x060002AC  slot 65535  RVA 0x02E8BBF0
    public static void CSharp_Ak3DAudioSinkCapabilities_channelConfig_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002AD  slot 65535  RVA 0x02E8BC80
    public static System.IntPtr CSharp_Ak3DAudioSinkCapabilities_channelConfig_get(System.IntPtr jarg1);
    // 0x060002AE  slot 65535  RVA 0x02E8BD00
    public static void CSharp_Ak3DAudioSinkCapabilities_uMaxSystemAudioObjects_set(System.IntPtr jarg1, uint jarg2);
    // 0x060002AF  slot 65535  RVA 0x02E8BD90
    public static uint CSharp_Ak3DAudioSinkCapabilities_uMaxSystemAudioObjects_get(System.IntPtr jarg1);
    // 0x060002B0  slot 65535  RVA 0x02E8BE10
    public static void CSharp_Ak3DAudioSinkCapabilities_uAvailableSystemAudioObjects_set(System.IntPtr jarg1, uint jarg2);
    // 0x060002B1  slot 65535  RVA 0x02E8BEA0
    public static uint CSharp_Ak3DAudioSinkCapabilities_uAvailableSystemAudioObjects_get(System.IntPtr jarg1);
    // 0x060002B2  slot 65535  RVA 0x02E8BF20
    public static void CSharp_Ak3DAudioSinkCapabilities_bPassthrough_set(System.IntPtr jarg1, bool jarg2);
    // 0x060002B3  slot 65535  RVA 0x02E8BFB0
    public static bool CSharp_Ak3DAudioSinkCapabilities_bPassthrough_get(System.IntPtr jarg1);
    // 0x060002B4  slot 65535  RVA 0x02E8C038
    public static void CSharp_Ak3DAudioSinkCapabilities_bMultiChannelObjects_set(System.IntPtr jarg1, bool jarg2);
    // 0x060002B5  slot 65535  RVA 0x02E8C0C8
    public static bool CSharp_Ak3DAudioSinkCapabilities_bMultiChannelObjects_get(System.IntPtr jarg1);
    // 0x060002B6  slot 65535  RVA 0x02E8C150
    public static System.IntPtr CSharp_new_Ak3DAudioSinkCapabilities();
    // 0x060002B7  slot 65535  RVA 0x02E8C1C4
    public static void CSharp_delete_Ak3DAudioSinkCapabilities(System.IntPtr jarg1);
    // 0x060002B8  slot 65535  RVA 0x02E8C244
    public static void CSharp_AkIterator_pItem_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002B9  slot 65535  RVA 0x02E8C2D4
    public static System.IntPtr CSharp_AkIterator_pItem_get(System.IntPtr jarg1);
    // 0x060002BA  slot 65535  RVA 0x02E8C354
    public static System.IntPtr CSharp_AkIterator_NextIter(System.IntPtr jarg1);
    // 0x060002BB  slot 65535  RVA 0x02E8C3D4
    public static System.IntPtr CSharp_AkIterator_PrevIter(System.IntPtr jarg1);
    // 0x060002BC  slot 65535  RVA 0x02E8C454
    public static System.IntPtr CSharp_AkIterator_GetItem(System.IntPtr jarg1);
    // 0x060002BD  slot 65535  RVA 0x02E8C4D4
    public static bool CSharp_AkIterator_IsEqualTo(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002BE  slot 65535  RVA 0x02E8C56C
    public static bool CSharp_AkIterator_IsDifferentFrom(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002BF  slot 65535  RVA 0x02E8C604
    public static System.IntPtr CSharp_new_AkIterator();
    // 0x060002C0  slot 65535  RVA 0x02E8C678
    public static void CSharp_delete_AkIterator(System.IntPtr jarg1);
    // 0x060002C1  slot 65535  RVA 0x02E8C6F8
    public static System.IntPtr CSharp_new_AkPlaylistItem__SWIG_0();
    // 0x060002C2  slot 65535  RVA 0x02E8C76C
    public static System.IntPtr CSharp_new_AkPlaylistItem__SWIG_1(System.IntPtr jarg1);
    // 0x060002C3  slot 65535  RVA 0x02E8C7EC
    public static void CSharp_delete_AkPlaylistItem(System.IntPtr jarg1);
    // 0x060002C4  slot 65535  RVA 0x02E8C86C
    public static System.IntPtr CSharp_AkPlaylistItem_Assign(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002C5  slot 65535  RVA 0x02E8C8FC
    public static bool CSharp_AkPlaylistItem_IsEqualTo(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002C6  slot 65535  RVA 0x02E8C994
    public static int CSharp_AkPlaylistItem_SetExternalSources(System.IntPtr jarg1, uint jarg2, System.IntPtr jarg3);
    // 0x060002C7  slot 65535  RVA 0x02E8CA2C
    public static void CSharp_AkPlaylistItem_audioNodeID_set(System.IntPtr jarg1, uint jarg2);
    // 0x060002C8  slot 65535  RVA 0x02E8CABC
    public static uint CSharp_AkPlaylistItem_audioNodeID_get(System.IntPtr jarg1);
    // 0x060002C9  slot 65535  RVA 0x02E8CB3C
    public static void CSharp_AkPlaylistItem_msDelay_set(System.IntPtr jarg1, int jarg2);
    // 0x060002CA  slot 65535  RVA 0x02E8CBCC
    public static int CSharp_AkPlaylistItem_msDelay_get(System.IntPtr jarg1);
    // 0x060002CB  slot 65535  RVA 0x02E8CC4C
    public static void CSharp_AkPlaylistItem_pCustomInfo_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002CC  slot 65535  RVA 0x02E8CCDC
    public static System.IntPtr CSharp_AkPlaylistItem_pCustomInfo_get(System.IntPtr jarg1);
    // 0x060002CD  slot 65535  RVA 0x02E8CD5C
    public static System.IntPtr CSharp_new_AkPlaylistArray();
    // 0x060002CE  slot 65535  RVA 0x02E8CDD0
    public static void CSharp_delete_AkPlaylistArray(System.IntPtr jarg1);
    // 0x060002CF  slot 65535  RVA 0x02E8CE50
    public static System.IntPtr CSharp_AkPlaylistArray_Begin(System.IntPtr jarg1);
    // 0x060002D0  slot 65535  RVA 0x02E8CED0
    public static System.IntPtr CSharp_AkPlaylistArray_End(System.IntPtr jarg1);
    // 0x060002D1  slot 65535  RVA 0x02E8CF50
    public static System.IntPtr CSharp_AkPlaylistArray_FindEx(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002D2  slot 65535  RVA 0x02E8CFE0
    public static System.IntPtr CSharp_AkPlaylistArray_Erase__SWIG_0(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002D3  slot 65535  RVA 0x02E8D070
    public static void CSharp_AkPlaylistArray_Erase__SWIG_1(System.IntPtr jarg1, uint jarg2);
    // 0x060002D4  slot 65535  RVA 0x02E8D100
    public static System.IntPtr CSharp_AkPlaylistArray_EraseSwap__SWIG_0(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002D5  slot 65535  RVA 0x02E8D190
    public static void CSharp_AkPlaylistArray_EraseSwap__SWIG_1(System.IntPtr jarg1, uint jarg2);
    // 0x060002D6  slot 65535  RVA 0x02E8D220
    public static bool CSharp_AkPlaylistArray_IsGrowingAllowed(System.IntPtr jarg1);
    // 0x060002D7  slot 65535  RVA 0x02E8D2A8
    public static int CSharp_AkPlaylistArray_Reserve(System.IntPtr jarg1, uint jarg2);
    // 0x060002D8  slot 65535  RVA 0x02E8D338
    public static uint CSharp_AkPlaylistArray_Reserved(System.IntPtr jarg1);
    // 0x060002D9  slot 65535  RVA 0x02E8D3B8
    public static void CSharp_AkPlaylistArray_Term(System.IntPtr jarg1);
    // 0x060002DA  slot 65535  RVA 0x02E8D438
    public static uint CSharp_AkPlaylistArray_Length(System.IntPtr jarg1);
    // 0x060002DB  slot 65535  RVA 0x02E8D4B8
    public static System.IntPtr CSharp_AkPlaylistArray_Data(System.IntPtr jarg1);
    // 0x060002DC  slot 65535  RVA 0x02E8D538
    public static bool CSharp_AkPlaylistArray_IsEmpty(System.IntPtr jarg1);
    // 0x060002DD  slot 65535  RVA 0x02E8D5C0
    public static System.IntPtr CSharp_AkPlaylistArray_Exists(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002DE  slot 65535  RVA 0x02E8D650
    public static System.IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_0(System.IntPtr jarg1);
    // 0x060002DF  slot 65535  RVA 0x02E8D6D0
    public static System.IntPtr CSharp_AkPlaylistArray_AddLast__SWIG_1(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002E0  slot 65535  RVA 0x02E8D760
    public static System.IntPtr CSharp_AkPlaylistArray_Last(System.IntPtr jarg1);
    // 0x060002E1  slot 65535  RVA 0x02E8D7E0
    public static void CSharp_AkPlaylistArray_RemoveLast(System.IntPtr jarg1);
    // 0x060002E2  slot 65535  RVA 0x02E8D860
    public static int CSharp_AkPlaylistArray_Remove(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002E3  slot 65535  RVA 0x02E8D8F0
    public static int CSharp_AkPlaylistArray_RemoveSwap(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002E4  slot 65535  RVA 0x02E8D980
    public static void CSharp_AkPlaylistArray_RemoveAll(System.IntPtr jarg1);
    // 0x060002E5  slot 65535  RVA 0x02E8DA00
    public static System.IntPtr CSharp_AkPlaylistArray_ItemAtIndex(System.IntPtr jarg1, uint jarg2);
    // 0x060002E6  slot 65535  RVA 0x02E8DA90
    public static System.IntPtr CSharp_AkPlaylistArray_Insert(System.IntPtr jarg1, uint jarg2);
    // 0x060002E7  slot 65535  RVA 0x02E8DB20
    public static bool CSharp_AkPlaylistArray_GrowArray__SWIG_0(System.IntPtr jarg1);
    // 0x060002E8  slot 65535  RVA 0x02E8DBA8
    public static bool CSharp_AkPlaylistArray_GrowArray__SWIG_1(System.IntPtr jarg1, uint jarg2);
    // 0x060002E9  slot 65535  RVA 0x02E8DC40
    public static bool CSharp_AkPlaylistArray_Resize(System.IntPtr jarg1, uint jarg2);
    // 0x060002EA  slot 65535  RVA 0x02E8DCD8
    public static void CSharp_AkPlaylistArray_Transfer(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002EB  slot 65535  RVA 0x02E8DD68
    public static int CSharp_AkPlaylistArray_Copy(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060002EC  slot 65535  RVA 0x02E8DDF8
    public static int CSharp_AkPlaylist_Enqueue__SWIG_0(System.IntPtr jarg1, uint jarg2, int jarg3, System.IntPtr jarg4, uint jarg5, System.IntPtr jarg6);
    // 0x060002ED  slot 65535  RVA 0x02E8DEB8
    public static int CSharp_AkPlaylist_Enqueue__SWIG_1(System.IntPtr jarg1, uint jarg2, int jarg3, System.IntPtr jarg4, uint jarg5);
    // 0x060002EE  slot 65535  RVA 0x02E8DF68
    public static int CSharp_AkPlaylist_Enqueue__SWIG_2(System.IntPtr jarg1, uint jarg2, int jarg3, System.IntPtr jarg4);
    // 0x060002EF  slot 65535  RVA 0x02E8E010
    public static int CSharp_AkPlaylist_Enqueue__SWIG_3(System.IntPtr jarg1, uint jarg2, int jarg3);
    // 0x060002F0  slot 65535  RVA 0x02E8E0A8
    public static int CSharp_AkPlaylist_Enqueue__SWIG_4(System.IntPtr jarg1, uint jarg2);
    // 0x060002F1  slot 65535  RVA 0x02E8E138
    public static System.IntPtr CSharp_new_AkPlaylist();
    // 0x060002F2  slot 65535  RVA 0x02E8E1AC
    public static void CSharp_delete_AkPlaylist(System.IntPtr jarg1);
    // 0x060002F3  slot 65535  RVA 0x02E8E22C
    public static uint CSharp_DynamicSequenceOpen__SWIG_0(ulong jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4, int jarg5);
    // 0x060002F4  slot 65535  RVA 0x02E8E2DC
    public static uint CSharp_DynamicSequenceOpen__SWIG_1(ulong jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4);
    // 0x060002F5  slot 65535  RVA 0x02E8E384
    public static uint CSharp_DynamicSequenceOpen__SWIG_2(ulong jarg1);
    // 0x060002F6  slot 65535  RVA 0x02E8E404
    public static int CSharp_DynamicSequenceClose(uint jarg1);
    // 0x060002F7  slot 65535  RVA 0x02E8E484
    public static int CSharp_DynamicSequencePlay__SWIG_0(uint jarg1, int jarg2, int jarg3);
    // 0x060002F8  slot 65535  RVA 0x02E8E51C
    public static int CSharp_DynamicSequencePlay__SWIG_1(uint jarg1, int jarg2);
    // 0x060002F9  slot 65535  RVA 0x02E8E5AC
    public static int CSharp_DynamicSequencePlay__SWIG_2(uint jarg1);
    // 0x060002FA  slot 65535  RVA 0x02E8E62C
    public static int CSharp_DynamicSequencePause__SWIG_0(uint jarg1, int jarg2, int jarg3);
    // 0x060002FB  slot 65535  RVA 0x02E8E6C4
    public static int CSharp_DynamicSequencePause__SWIG_1(uint jarg1, int jarg2);
    // 0x060002FC  slot 65535  RVA 0x02E8E754
    public static int CSharp_DynamicSequencePause__SWIG_2(uint jarg1);
    // 0x060002FD  slot 65535  RVA 0x02E8E7D4
    public static int CSharp_DynamicSequenceResume__SWIG_0(uint jarg1, int jarg2, int jarg3);
    // 0x060002FE  slot 65535  RVA 0x02E8E86C
    public static int CSharp_DynamicSequenceResume__SWIG_1(uint jarg1, int jarg2);
    // 0x060002FF  slot 65535  RVA 0x02E8E8FC
    public static int CSharp_DynamicSequenceResume__SWIG_2(uint jarg1);
    // 0x06000300  slot 65535  RVA 0x02E8E97C
    public static int CSharp_DynamicSequenceStop__SWIG_0(uint jarg1, int jarg2, int jarg3);
    // 0x06000301  slot 65535  RVA 0x02E8EA14
    public static int CSharp_DynamicSequenceStop__SWIG_1(uint jarg1, int jarg2);
    // 0x06000302  slot 65535  RVA 0x02E8EAA4
    public static int CSharp_DynamicSequenceStop__SWIG_2(uint jarg1);
    // 0x06000303  slot 65535  RVA 0x02E8EB24
    public static int CSharp_DynamicSequenceBreak(uint jarg1);
    // 0x06000304  slot 65535  RVA 0x02E8EBA4
    public static int CSharp_Seek__SWIG_0(uint jarg1, int jarg2, bool jarg3);
    // 0x06000305  slot 65535  RVA 0x02E8EC3C
    public static int CSharp_Seek__SWIG_1(uint jarg1, float jarg2, bool jarg3);
    // 0x06000306  slot 65535  RVA 0x02E8ECDC
    public static int CSharp_DynamicSequenceGetPauseTimes(uint jarg1, uint jarg2, uint jarg3);
    // 0x06000307  slot 65535  RVA 0x02E8ED74
    public static System.IntPtr CSharp_DynamicSequenceLockPlaylist(uint jarg1);
    // 0x06000308  slot 65535  RVA 0x02E8EDF4
    public static int CSharp_DynamicSequenceUnlockPlaylist(uint jarg1);
    // 0x06000309  slot 65535  RVA 0x02E8EE74
    public static System.IntPtr CSharp_new_AkOutputSettings__SWIG_0();
    // 0x0600030A  slot 65535  RVA 0x02E8EEE8
    public static System.IntPtr CSharp_new_AkOutputSettings__SWIG_1(string jarg1, uint jarg2, System.IntPtr jarg3, int jarg4);
    // 0x0600030B  slot 65535  RVA 0x02E8EFA8
    public static System.IntPtr CSharp_new_AkOutputSettings__SWIG_2(string jarg1, uint jarg2, System.IntPtr jarg3);
    // 0x0600030C  slot 65535  RVA 0x02E8F058
    public static System.IntPtr CSharp_new_AkOutputSettings__SWIG_3(string jarg1, uint jarg2);
    // 0x0600030D  slot 65535  RVA 0x02E8F100
    public static System.IntPtr CSharp_new_AkOutputSettings__SWIG_4(string jarg1);
    // 0x0600030E  slot 65535  RVA 0x02E8F198
    public static void CSharp_AkOutputSettings_audioDeviceShareset_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600030F  slot 65535  RVA 0x02E8F228
    public static uint CSharp_AkOutputSettings_audioDeviceShareset_get(System.IntPtr jarg1);
    // 0x06000310  slot 65535  RVA 0x02E8F2A8
    public static void CSharp_AkOutputSettings_idDevice_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000311  slot 65535  RVA 0x02E8F338
    public static uint CSharp_AkOutputSettings_idDevice_get(System.IntPtr jarg1);
    // 0x06000312  slot 65535  RVA 0x02E8F3B8
    public static void CSharp_AkOutputSettings_ePanningRule_set(System.IntPtr jarg1, int jarg2);
    // 0x06000313  slot 65535  RVA 0x02E8F448
    public static int CSharp_AkOutputSettings_ePanningRule_get(System.IntPtr jarg1);
    // 0x06000314  slot 65535  RVA 0x02E8F4C8
    public static void CSharp_AkOutputSettings_channelConfig_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000315  slot 65535  RVA 0x02E8F558
    public static System.IntPtr CSharp_AkOutputSettings_channelConfig_get(System.IntPtr jarg1);
    // 0x06000316  slot 65535  RVA 0x02E8F5D8
    public static void CSharp_delete_AkOutputSettings(System.IntPtr jarg1);
    // 0x06000317  slot 65535  RVA 0x02E8F658
    public static void CSharp_AkTaskContext_uIdxThread_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000318  slot 65535  RVA 0x02E8F6E8
    public static uint CSharp_AkTaskContext_uIdxThread_get(System.IntPtr jarg1);
    // 0x06000319  slot 65535  RVA 0x02E8F768
    public static System.IntPtr CSharp_new_AkTaskContext();
    // 0x0600031A  slot 65535  RVA 0x02E8F7DC
    public static void CSharp_delete_AkTaskContext(System.IntPtr jarg1);
    // 0x0600031B  slot 65535  RVA 0x02E8F85C
    public static void CSharp_AkInitSettings_uMaxNumPaths_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600031C  slot 65535  RVA 0x02E8F8EC
    public static uint CSharp_AkInitSettings_uMaxNumPaths_get(System.IntPtr jarg1);
    // 0x0600031D  slot 65535  RVA 0x02E8F96C
    public static void CSharp_AkInitSettings_uCommandQueueSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600031E  slot 65535  RVA 0x02E8F9FC
    public static uint CSharp_AkInitSettings_uCommandQueueSize_get(System.IntPtr jarg1);
    // 0x0600031F  slot 65535  RVA 0x02E8FA7C
    public static void CSharp_AkInitSettings_bEnableGameSyncPreparation_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000320  slot 65535  RVA 0x02E8FB0C
    public static bool CSharp_AkInitSettings_bEnableGameSyncPreparation_get(System.IntPtr jarg1);
    // 0x06000321  slot 65535  RVA 0x02E8FB94
    public static void CSharp_AkInitSettings_uContinuousPlaybackLookAhead_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000322  slot 65535  RVA 0x02E8FC24
    public static uint CSharp_AkInitSettings_uContinuousPlaybackLookAhead_get(System.IntPtr jarg1);
    // 0x06000323  slot 65535  RVA 0x02E8FCA4
    public static void CSharp_AkInitSettings_uNumSamplesPerFrame_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000324  slot 65535  RVA 0x02E8FD34
    public static uint CSharp_AkInitSettings_uNumSamplesPerFrame_get(System.IntPtr jarg1);
    // 0x06000325  slot 65535  RVA 0x02E8FDB4
    public static void CSharp_AkInitSettings_uMonitorQueuePoolSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000326  slot 65535  RVA 0x02E8FE44
    public static uint CSharp_AkInitSettings_uMonitorQueuePoolSize_get(System.IntPtr jarg1);
    // 0x06000327  slot 65535  RVA 0x02E8FEC4
    public static void CSharp_AkInitSettings_settingsMainOutput_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000328  slot 65535  RVA 0x02E8FF54
    public static System.IntPtr CSharp_AkInitSettings_settingsMainOutput_get(System.IntPtr jarg1);
    // 0x06000329  slot 65535  RVA 0x02E8FFD4
    public static void CSharp_AkInitSettings_uMaxHardwareTimeoutMs_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600032A  slot 65535  RVA 0x02E90064
    public static uint CSharp_AkInitSettings_uMaxHardwareTimeoutMs_get(System.IntPtr jarg1);
    // 0x0600032B  slot 65535  RVA 0x02E900E4
    public static void CSharp_AkInitSettings_bUseSoundBankMgrThread_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600032C  slot 65535  RVA 0x02E90174
    public static bool CSharp_AkInitSettings_bUseSoundBankMgrThread_get(System.IntPtr jarg1);
    // 0x0600032D  slot 65535  RVA 0x02E901FC
    public static void CSharp_AkInitSettings_bUseLEngineThread_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600032E  slot 65535  RVA 0x02E9028C
    public static bool CSharp_AkInitSettings_bUseLEngineThread_get(System.IntPtr jarg1);
    // 0x0600032F  slot 65535  RVA 0x02E90314
    public static void CSharp_AkInitSettings_szPluginDLLPath_set(System.IntPtr jarg1, string jarg2);
    // 0x06000330  slot 65535  RVA 0x02E903B8
    public static System.IntPtr CSharp_AkInitSettings_szPluginDLLPath_get(System.IntPtr jarg1);
    // 0x06000331  slot 65535  RVA 0x02E90438
    public static void CSharp_AkInitSettings_eFloorPlane_set(System.IntPtr jarg1, int jarg2);
    // 0x06000332  slot 65535  RVA 0x02E904C8
    public static int CSharp_AkInitSettings_eFloorPlane_get(System.IntPtr jarg1);
    // 0x06000333  slot 65535  RVA 0x02E90548
    public static void CSharp_AkInitSettings_fGameUnitsToMeters_set(System.IntPtr jarg1, float jarg2);
    // 0x06000334  slot 65535  RVA 0x02E905D8
    public static float CSharp_AkInitSettings_fGameUnitsToMeters_get(System.IntPtr jarg1);
    // 0x06000335  slot 65535  RVA 0x02E90658
    public static void CSharp_AkInitSettings_uBankReadBufferSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000336  slot 65535  RVA 0x02E906E8
    public static uint CSharp_AkInitSettings_uBankReadBufferSize_get(System.IntPtr jarg1);
    // 0x06000337  slot 65535  RVA 0x02E90768
    public static void CSharp_AkInitSettings_fDebugOutOfRangeLimit_set(System.IntPtr jarg1, float jarg2);
    // 0x06000338  slot 65535  RVA 0x02E907F8
    public static float CSharp_AkInitSettings_fDebugOutOfRangeLimit_get(System.IntPtr jarg1);
    // 0x06000339  slot 65535  RVA 0x02E90878
    public static void CSharp_AkInitSettings_bDebugOutOfRangeCheckEnabled_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600033A  slot 65535  RVA 0x02E90908
    public static bool CSharp_AkInitSettings_bDebugOutOfRangeCheckEnabled_get(System.IntPtr jarg1);
    // 0x0600033B  slot 65535  RVA 0x02E90990
    public static void CSharp_delete_AkInitSettings(System.IntPtr jarg1);
    // 0x0600033C  slot 65535  RVA 0x02E90A10
    public static void CSharp_AkSourceSettings_sourceID_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600033D  slot 65535  RVA 0x02E90AA0
    public static uint CSharp_AkSourceSettings_sourceID_get(System.IntPtr jarg1);
    // 0x0600033E  slot 65535  RVA 0x02E90B20
    public static void CSharp_AkSourceSettings_pMediaMemory_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600033F  slot 65535  RVA 0x02E90BB0
    public static System.IntPtr CSharp_AkSourceSettings_pMediaMemory_get(System.IntPtr jarg1);
    // 0x06000340  slot 65535  RVA 0x02E90C30
    public static void CSharp_AkSourceSettings_uMediaSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000341  slot 65535  RVA 0x02E90CC0
    public static uint CSharp_AkSourceSettings_uMediaSize_get(System.IntPtr jarg1);
    // 0x06000342  slot 65535  RVA 0x02E90D40
    public static void CSharp_AkSourceSettings_Clear(System.IntPtr jarg1);
    // 0x06000343  slot 65535  RVA 0x02E90DC0
    public static int CSharp_AkSourceSettings_GetSizeOf();
    // 0x06000344  slot 65535  RVA 0x02E90E34
    public static void CSharp_AkSourceSettings_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000345  slot 65535  RVA 0x02E90EC4
    public static System.IntPtr CSharp_new_AkSourceSettings();
    // 0x06000346  slot 65535  RVA 0x02E90F38
    public static void CSharp_delete_AkSourceSettings(System.IntPtr jarg1);
    // 0x06000347  slot 65535  RVA 0x02E90FB8
    public static bool CSharp_IsInitialized();
    // 0x06000348  slot 65535  RVA 0x02E91034
    public static int CSharp_GetAudioSettings(System.IntPtr jarg1);
    // 0x06000349  slot 65535  RVA 0x02E910B4
    public static System.IntPtr CSharp_GetSpeakerConfiguration__SWIG_0(ulong jarg1);
    // 0x0600034A  slot 65535  RVA 0x02E91134
    public static System.IntPtr CSharp_GetSpeakerConfiguration__SWIG_1();
    // 0x0600034B  slot 65535  RVA 0x02E911A8
    public static int CSharp_GetOutputDeviceConfiguration(ulong jarg1, System.IntPtr jarg2, System.IntPtr jarg3);
    // 0x0600034C  slot 65535  RVA 0x02E91240
    public static int CSharp_GetPanningRule__SWIG_0(int jarg1, ulong jarg2);
    // 0x0600034D  slot 65535  RVA 0x02E912D0
    public static int CSharp_GetPanningRule__SWIG_1(int jarg1);
    // 0x0600034E  slot 65535  RVA 0x02E91350
    public static int CSharp_SetPanningRule__SWIG_0(int jarg1, ulong jarg2);
    // 0x0600034F  slot 65535  RVA 0x02E913E0
    public static int CSharp_SetPanningRule__SWIG_1(int jarg1);
    // 0x06000350  slot 65535  RVA 0x02E91460
    public static int CSharp_GetSpeakerAngles__SWIG_0(float[] jarg1, uint jarg2, float jarg3, ulong jarg4);
    // 0x06000351  slot 65535  RVA 0x02E91510
    public static int CSharp_GetSpeakerAngles__SWIG_1(float[] jarg1, uint jarg2, float jarg3);
    // 0x06000352  slot 65535  RVA 0x02E915B0
    public static int CSharp_SetSpeakerAngles__SWIG_0(float[] jarg1, uint jarg2, float jarg3, ulong jarg4);
    // 0x06000353  slot 65535  RVA 0x02E91660
    public static int CSharp_SetSpeakerAngles__SWIG_1(float[] jarg1, uint jarg2, float jarg3);
    // 0x06000354  slot 65535  RVA 0x02E91708
    public static int CSharp_SetVolumeThreshold(float jarg1);
    // 0x06000355  slot 65535  RVA 0x02E91790
    public static int CSharp_SetMaxNumVoicesLimit(ushort jarg1);
    // 0x06000356  slot 65535  RVA 0x02E91810
    public static int CSharp_RenderAudio__SWIG_0(bool jarg1);
    // 0x06000357  slot 65535  RVA 0x02E91890
    public static int CSharp_RenderAudio__SWIG_1();
    // 0x06000358  slot 65535  RVA 0x02E91904
    public static int CSharp_RegisterPluginDLL__SWIG_0(string jarg1, string jarg2);
    // 0x06000359  slot 65535  RVA 0x02E919C4
    public static int CSharp_RegisterPluginDLL__SWIG_1(string jarg1);
    // 0x0600035A  slot 65535  RVA 0x02E91A5C
    public static uint CSharp_GetIDFromString(string jarg1);
    // 0x0600035B  slot 65535  RVA 0x02E91AF4
    public static uint CSharp_PostEvent__SWIG_0(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7, uint jarg8);
    // 0x0600035C  slot 65535  RVA 0x02E91BCC
    public static uint CSharp_PostEvent__SWIG_1(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7);
    // 0x0600035D  slot 65535  RVA 0x02E91C94
    public static uint CSharp_PostEvent__SWIG_2(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x0600035E  slot 65535  RVA 0x02E91D44
    public static uint CSharp_PostEvent__SWIG_3(uint jarg1, ulong jarg2);
    // 0x0600035F  slot 65535  RVA 0x02E91DD4
    public static uint CSharp_PostEvent__SWIG_4(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7, uint jarg8);
    // 0x06000360  slot 65535  RVA 0x02E91EC4
    public static uint CSharp_PostEvent__SWIG_5(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7);
    // 0x06000361  slot 65535  RVA 0x02E91FA4
    public static uint CSharp_PostEvent__SWIG_6(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x06000362  slot 65535  RVA 0x02E9206C
    public static uint CSharp_PostEvent__SWIG_7(string jarg1, ulong jarg2);
    // 0x06000363  slot 65535  RVA 0x02E92114
    public static int CSharp_ExecuteActionOnEvent__SWIG_0(uint jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);
    // 0x06000364  slot 65535  RVA 0x02E921D4
    public static int CSharp_ExecuteActionOnEvent__SWIG_1(uint jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5);
    // 0x06000365  slot 65535  RVA 0x02E92284
    public static int CSharp_ExecuteActionOnEvent__SWIG_2(uint jarg1, int jarg2, ulong jarg3, int jarg4);
    // 0x06000366  slot 65535  RVA 0x02E9232C
    public static int CSharp_ExecuteActionOnEvent__SWIG_3(uint jarg1, int jarg2, ulong jarg3);
    // 0x06000367  slot 65535  RVA 0x02E923C4
    public static int CSharp_ExecuteActionOnEvent__SWIG_4(uint jarg1, int jarg2);
    // 0x06000368  slot 65535  RVA 0x02E92454
    public static int CSharp_ExecuteActionOnEvent__SWIG_5(string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5, uint jarg6);
    // 0x06000369  slot 65535  RVA 0x02E9252C
    public static int CSharp_ExecuteActionOnEvent__SWIG_6(string jarg1, int jarg2, ulong jarg3, int jarg4, int jarg5);
    // 0x0600036A  slot 65535  RVA 0x02E925F4
    public static int CSharp_ExecuteActionOnEvent__SWIG_7(string jarg1, int jarg2, ulong jarg3, int jarg4);
    // 0x0600036B  slot 65535  RVA 0x02E926B4
    public static int CSharp_ExecuteActionOnEvent__SWIG_8(string jarg1, int jarg2, ulong jarg3);
    // 0x0600036C  slot 65535  RVA 0x02E92764
    public static int CSharp_ExecuteActionOnEvent__SWIG_9(string jarg1, int jarg2);
    // 0x0600036D  slot 65535  RVA 0x02E9280C
    public static uint CSharp_PostMIDIOnEvent__SWIG_0(uint jarg1, ulong jarg2, System.IntPtr jarg3, ushort jarg4, bool jarg5, uint jarg6, System.IntPtr jarg7, System.IntPtr jarg8, uint jarg9);
    // 0x0600036E  slot 65535  RVA 0x02E928EC
    public static uint CSharp_PostMIDIOnEvent__SWIG_1(uint jarg1, ulong jarg2, System.IntPtr jarg3, ushort jarg4, bool jarg5, uint jarg6, System.IntPtr jarg7, System.IntPtr jarg8);
    // 0x0600036F  slot 65535  RVA 0x02E929C4
    public static uint CSharp_PostMIDIOnEvent__SWIG_2(uint jarg1, ulong jarg2, System.IntPtr jarg3, ushort jarg4, bool jarg5);
    // 0x06000370  slot 65535  RVA 0x02E92A74
    public static uint CSharp_PostMIDIOnEvent__SWIG_3(uint jarg1, ulong jarg2, System.IntPtr jarg3, ushort jarg4);
    // 0x06000371  slot 65535  RVA 0x02E92B1C
    public static int CSharp_StopMIDIOnEvent__SWIG_0(uint jarg1, ulong jarg2, uint jarg3);
    // 0x06000372  slot 65535  RVA 0x02E92BB4
    public static int CSharp_StopMIDIOnEvent__SWIG_1(uint jarg1, ulong jarg2);
    // 0x06000373  slot 65535  RVA 0x02E92C44
    public static int CSharp_StopMIDIOnEvent__SWIG_2(uint jarg1);
    // 0x06000374  slot 65535  RVA 0x02E92CC4
    public static int CSharp_StopMIDIOnEvent__SWIG_3();
    // 0x06000375  slot 65535  RVA 0x02E92D38
    public static int CSharp_PinEventInStreamCache__SWIG_0(uint jarg1, sbyte jarg2, sbyte jarg3);
    // 0x06000376  slot 65535  RVA 0x02E92DD0
    public static int CSharp_PinEventInStreamCache__SWIG_1(string jarg1, sbyte jarg2, sbyte jarg3);
    // 0x06000377  slot 65535  RVA 0x02E92E80
    public static int CSharp_UnpinEventInStreamCache__SWIG_0(uint jarg1);
    // 0x06000378  slot 65535  RVA 0x02E92F00
    public static int CSharp_UnpinEventInStreamCache__SWIG_1(string jarg1);
    // 0x06000379  slot 65535  RVA 0x02E92F98
    public static int CSharp_GetBufferStatusForPinnedEvent__SWIG_0(uint jarg1, float jarg2, int jarg3);
    // 0x0600037A  slot 65535  RVA 0x02E93030
    public static int CSharp_GetBufferStatusForPinnedEvent__SWIG_1(string jarg1, float jarg2, int jarg3);
    // 0x0600037B  slot 65535  RVA 0x02E930E0
    public static int CSharp_SeekOnEvent__SWIG_0(uint jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);
    // 0x0600037C  slot 65535  RVA 0x02E93190
    public static int CSharp_SeekOnEvent__SWIG_1(uint jarg1, ulong jarg2, int jarg3, bool jarg4);
    // 0x0600037D  slot 65535  RVA 0x02E93238
    public static int CSharp_SeekOnEvent__SWIG_2(uint jarg1, ulong jarg2, int jarg3);
    // 0x0600037E  slot 65535  RVA 0x02E932D0
    public static int CSharp_SeekOnEvent__SWIG_3(string jarg1, ulong jarg2, int jarg3, bool jarg4, uint jarg5);
    // 0x0600037F  slot 65535  RVA 0x02E93398
    public static int CSharp_SeekOnEvent__SWIG_4(string jarg1, ulong jarg2, int jarg3, bool jarg4);
    // 0x06000380  slot 65535  RVA 0x02E93458
    public static int CSharp_SeekOnEvent__SWIG_5(string jarg1, ulong jarg2, int jarg3);
    // 0x06000381  slot 65535  RVA 0x02E93508
    public static int CSharp_SeekOnEvent__SWIG_6(uint jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);
    // 0x06000382  slot 65535  RVA 0x02E935C0
    public static int CSharp_SeekOnEvent__SWIG_7(uint jarg1, ulong jarg2, float jarg3, bool jarg4);
    // 0x06000383  slot 65535  RVA 0x02E93668
    public static int CSharp_SeekOnEvent__SWIG_8(uint jarg1, ulong jarg2, float jarg3);
    // 0x06000384  slot 65535  RVA 0x02E93708
    public static int CSharp_SeekOnEvent__SWIG_9(string jarg1, ulong jarg2, float jarg3, bool jarg4, uint jarg5);
    // 0x06000385  slot 65535  RVA 0x02E937D8
    public static int CSharp_SeekOnEvent__SWIG_10(string jarg1, ulong jarg2, float jarg3, bool jarg4);
    // 0x06000386  slot 65535  RVA 0x02E93898
    public static int CSharp_SeekOnEvent__SWIG_11(string jarg1, ulong jarg2, float jarg3);
    // 0x06000387  slot 65535  RVA 0x02E93950
    public static void CSharp_CancelEventCallbackCookie(System.IntPtr jarg1);
    // 0x06000388  slot 65535  RVA 0x02E939D0
    public static void CSharp_CancelEventCallbackGameObject(ulong jarg1);
    // 0x06000389  slot 65535  RVA 0x02E93A50
    public static void CSharp_CancelEventCallback(uint jarg1);
    // 0x0600038A  slot 65535  RVA 0x02E93AD0
    public static int CSharp_GetSourcePlayPosition__SWIG_0(uint jarg1, int jarg2, bool jarg3);
    // 0x0600038B  slot 65535  RVA 0x02E93B68
    public static int CSharp_GetSourcePlayPosition__SWIG_1(uint jarg1, int jarg2);
    // 0x0600038C  slot 65535  RVA 0x02E93BF8
    public static int CSharp_GetSourceStreamBuffering(uint jarg1, int jarg2, int jarg3);
    // 0x0600038D  slot 65535  RVA 0x02E93C90
    public static void CSharp_StopAll__SWIG_0(ulong jarg1);
    // 0x0600038E  slot 65535  RVA 0x02E93D10
    public static void CSharp_StopAll__SWIG_1();
    // 0x0600038F  slot 65535  RVA 0x02E93D80
    public static void CSharp_StopPlayingID__SWIG_0(uint jarg1, int jarg2, int jarg3);
    // 0x06000390  slot 65535  RVA 0x02E93E18
    public static void CSharp_StopPlayingID__SWIG_1(uint jarg1, int jarg2);
    // 0x06000391  slot 65535  RVA 0x02E93EA8
    public static void CSharp_StopPlayingID__SWIG_2(uint jarg1);
    // 0x06000392  slot 65535  RVA 0x02E93F28
    public static void CSharp_ExecuteActionOnPlayingID__SWIG_0(int jarg1, uint jarg2, int jarg3, int jarg4);
    // 0x06000393  slot 65535  RVA 0x02E93FD0
    public static void CSharp_ExecuteActionOnPlayingID__SWIG_1(int jarg1, uint jarg2, int jarg3);
    // 0x06000394  slot 65535  RVA 0x02E94068
    public static void CSharp_ExecuteActionOnPlayingID__SWIG_2(int jarg1, uint jarg2);
    // 0x06000395  slot 65535  RVA 0x02E940F8
    public static void CSharp_SetRandomSeed(uint jarg1);
    // 0x06000396  slot 65535  RVA 0x02E94178
    public static void CSharp_MuteBackgroundMusic(bool jarg1);
    // 0x06000397  slot 65535  RVA 0x02E941F8
    public static bool CSharp_GetBackgroundMusicMute();
    // 0x06000398  slot 65535  RVA 0x02E94274
    public static int CSharp_SendPluginCustomGameData(uint jarg1, ulong jarg2, int jarg3, uint jarg4, uint jarg5, System.IntPtr jarg6, uint jarg7);
    // 0x06000399  slot 65535  RVA 0x02E9433C
    public static int CSharp_UnregisterAllGameObj();
    // 0x0600039A  slot 65535  RVA 0x02E943B0
    public static int CSharp_SetMultiplePositions__SWIG_0(ulong jarg1, System.IntPtr jarg2, ushort jarg3, int jarg4);
    // 0x0600039B  slot 65535  RVA 0x02E94458
    public static int CSharp_SetMultiplePositions__SWIG_1(ulong jarg1, System.IntPtr jarg2, ushort jarg3);
    // 0x0600039C  slot 65535  RVA 0x02E944F0
    public static int CSharp_SetMultiplePositions__SWIG_2(ulong jarg1, System.IntPtr jarg2, ushort jarg3, int jarg4);
    // 0x0600039D  slot 65535  RVA 0x02E94598
    public static int CSharp_SetMultiplePositions__SWIG_3(ulong jarg1, System.IntPtr jarg2, ushort jarg3);
    // 0x0600039E  slot 65535  RVA 0x02E94630
    public static int CSharp_SetScalingFactor(ulong jarg1, float jarg2);
    // 0x0600039F  slot 65535  RVA 0x02E946C0
    public static int CSharp_ClearBanks();
    // 0x060003A0  slot 65535  RVA 0x02E94734
    public static int CSharp_SetBankLoadIOSettings(float jarg1, sbyte jarg2);
    // 0x060003A1  slot 65535  RVA 0x02E947C4
    public static int CSharp_LoadBank__SWIG_0(string jarg1, uint jarg2);
    // 0x060003A2  slot 65535  RVA 0x02E9486C
    public static int CSharp_LoadBank__SWIG_1(uint jarg1);
    // 0x060003A3  slot 65535  RVA 0x02E948EC
    public static int CSharp_LoadBankMemoryView__SWIG_0(System.IntPtr jarg1, uint jarg2, uint jarg3);
    // 0x060003A4  slot 65535  RVA 0x02E94984
    public static int CSharp_LoadBankMemoryCopy__SWIG_0(System.IntPtr jarg1, uint jarg2, uint jarg3);
    // 0x060003A5  slot 65535  RVA 0x02E94A1C
    public static int CSharp_LoadBank__SWIG_2(string jarg1, System.IntPtr jarg2, System.IntPtr jarg3, uint jarg4);
    // 0x060003A6  slot 65535  RVA 0x02E94ADC
    public static int CSharp_LoadBank__SWIG_3(uint jarg1, System.IntPtr jarg2, System.IntPtr jarg3);
    // 0x060003A7  slot 65535  RVA 0x02E94B74
    public static int CSharp_LoadBankMemoryView__SWIG_1(System.IntPtr jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4, uint jarg5);
    // 0x060003A8  slot 65535  RVA 0x02E94C24
    public static int CSharp_LoadBankMemoryCopy__SWIG_1(System.IntPtr jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4, uint jarg5);
    // 0x060003A9  slot 65535  RVA 0x02E94CD4
    public static int CSharp_UnloadBank__SWIG_0(string jarg1, System.IntPtr jarg2);
    // 0x060003AA  slot 65535  RVA 0x02E94D7C
    public static int CSharp_UnloadBank__SWIG_1(uint jarg1, System.IntPtr jarg2);
    // 0x060003AB  slot 65535  RVA 0x02E94E0C
    public static int CSharp_UnloadBank__SWIG_2(string jarg1, System.IntPtr jarg2, System.IntPtr jarg3, System.IntPtr jarg4);
    // 0x060003AC  slot 65535  RVA 0x02E94ECC
    public static int CSharp_UnloadBank__SWIG_3(uint jarg1, System.IntPtr jarg2, System.IntPtr jarg3, System.IntPtr jarg4);
    // 0x060003AD  slot 65535  RVA 0x02E94F74
    public static void CSharp_CancelBankCallbackCookie(System.IntPtr jarg1);
    // 0x060003AE  slot 65535  RVA 0x02E94FF4
    public static int CSharp_PrepareBank__SWIG_0(int jarg1, string jarg2, int jarg3);
    // 0x060003AF  slot 65535  RVA 0x02E950A8
    public static int CSharp_PrepareBank__SWIG_1(int jarg1, string jarg2);
    // 0x060003B0  slot 65535  RVA 0x02E95154
    public static int CSharp_PrepareBank__SWIG_2(int jarg1, uint jarg2, int jarg3);
    // 0x060003B1  slot 65535  RVA 0x02E951EC
    public static int CSharp_PrepareBank__SWIG_3(int jarg1, uint jarg2);
    // 0x060003B2  slot 65535  RVA 0x02E9527C
    public static int CSharp_PrepareBank__SWIG_4(int jarg1, string jarg2, System.IntPtr jarg3, System.IntPtr jarg4, int jarg5);
    // 0x060003B3  slot 65535  RVA 0x02E95348
    public static int CSharp_PrepareBank__SWIG_5(int jarg1, string jarg2, System.IntPtr jarg3, System.IntPtr jarg4);
    // 0x060003B4  slot 65535  RVA 0x02E9540C
    public static int CSharp_PrepareBank__SWIG_6(int jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4, int jarg5);
    // 0x060003B5  slot 65535  RVA 0x02E954BC
    public static int CSharp_PrepareBank__SWIG_7(int jarg1, uint jarg2, System.IntPtr jarg3, System.IntPtr jarg4);
    // 0x060003B6  slot 65535  RVA 0x02E95564
    public static int CSharp_ClearPreparedEvents();
    // 0x060003B7  slot 65535  RVA 0x02E955D8
    public static int CSharp_PrepareEvent__SWIG_0(int jarg1, System.IntPtr jarg2, uint jarg3);
    // 0x060003B8  slot 65535  RVA 0x02E95670
    public static int CSharp_PrepareEvent__SWIG_1(int jarg1, uint[] jarg2, uint jarg3);
    // 0x060003B9  slot 65535  RVA 0x02E95710
    public static int CSharp_PrepareEvent__SWIG_2(int jarg1, System.IntPtr jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x060003BA  slot 65535  RVA 0x02E957C0
    public static int CSharp_PrepareEvent__SWIG_3(int jarg1, uint[] jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x060003BB  slot 65535  RVA 0x02E95878
    public static int CSharp_SetMedia(System.IntPtr jarg1, uint jarg2);
    // 0x060003BC  slot 65535  RVA 0x02E95908
    public static int CSharp_UnsetMedia(System.IntPtr jarg1, uint jarg2);
    // 0x060003BD  slot 65535  RVA 0x02E95998
    public static int CSharp_PrepareGameSyncs__SWIG_0(int jarg1, int jarg2, string jarg3, System.IntPtr jarg4, uint jarg5);
    // 0x060003BE  slot 65535  RVA 0x02E95A64
    public static int CSharp_PrepareGameSyncs__SWIG_1(int jarg1, int jarg2, uint jarg3, uint[] jarg4, uint jarg5);
    // 0x060003BF  slot 65535  RVA 0x02E95B1C
    public static int CSharp_PrepareGameSyncs__SWIG_2(int jarg1, int jarg2, string jarg3, System.IntPtr jarg4, uint jarg5, System.IntPtr jarg6, System.IntPtr jarg7);
    // 0x060003C0  slot 65535  RVA 0x02E95C00
    public static int CSharp_PrepareGameSyncs__SWIG_3(int jarg1, int jarg2, uint jarg3, uint[] jarg4, uint jarg5, System.IntPtr jarg6, System.IntPtr jarg7);
    // 0x060003C1  slot 65535  RVA 0x02E95CD0
    public static int CSharp_AddListener(ulong jarg1, ulong jarg2);
    // 0x060003C2  slot 65535  RVA 0x02E95D60
    public static int CSharp_RemoveListener(ulong jarg1, ulong jarg2);
    // 0x060003C3  slot 65535  RVA 0x02E95DF0
    public static int CSharp_AddDefaultListener(ulong jarg1);
    // 0x060003C4  slot 65535  RVA 0x02E95E70
    public static int CSharp_RemoveDefaultListener(ulong jarg1);
    // 0x060003C5  slot 65535  RVA 0x02E95EF0
    public static int CSharp_ResetListenersToDefault(ulong jarg1);
    // 0x060003C6  slot 65535  RVA 0x02E95F70
    public static int CSharp_SetListenerSpatialization__SWIG_0(ulong jarg1, bool jarg2, System.IntPtr jarg3, float[] jarg4);
    // 0x060003C7  slot 65535  RVA 0x02E96020
    public static int CSharp_SetListenerSpatialization__SWIG_1(ulong jarg1, bool jarg2, System.IntPtr jarg3);
    // 0x060003C8  slot 65535  RVA 0x02E960B8
    public static int CSharp_SetRTPCValue__SWIG_0(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);
    // 0x060003C9  slot 65535  RVA 0x02E96178
    public static int CSharp_SetRTPCValue__SWIG_1(uint jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);
    // 0x060003CA  slot 65535  RVA 0x02E96230
    public static int CSharp_SetRTPCValue__SWIG_2(uint jarg1, float jarg2, ulong jarg3, int jarg4);
    // 0x060003CB  slot 65535  RVA 0x02E962D8
    public static int CSharp_SetRTPCValue__SWIG_3(uint jarg1, float jarg2, ulong jarg3);
    // 0x060003CC  slot 65535  RVA 0x02E96378
    public static int CSharp_SetRTPCValue__SWIG_4(uint jarg1, float jarg2);
    // 0x060003CD  slot 65535  RVA 0x02E96408
    public static int CSharp_SetRTPCValue__SWIG_5(string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5, bool jarg6);
    // 0x060003CE  slot 65535  RVA 0x02E964E0
    public static int CSharp_SetRTPCValue__SWIG_6(string jarg1, float jarg2, ulong jarg3, int jarg4, int jarg5);
    // 0x060003CF  slot 65535  RVA 0x02E965B0
    public static int CSharp_SetRTPCValue__SWIG_7(string jarg1, float jarg2, ulong jarg3, int jarg4);
    // 0x060003D0  slot 65535  RVA 0x02E96670
    public static int CSharp_SetRTPCValue__SWIG_8(string jarg1, float jarg2, ulong jarg3);
    // 0x060003D1  slot 65535  RVA 0x02E96728
    public static int CSharp_SetRTPCValue__SWIG_9(string jarg1, float jarg2);
    // 0x060003D2  slot 65535  RVA 0x02E967D0
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_0(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);
    // 0x060003D3  slot 65535  RVA 0x02E96890
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_1(uint jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);
    // 0x060003D4  slot 65535  RVA 0x02E96948
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_2(uint jarg1, float jarg2, uint jarg3, int jarg4);
    // 0x060003D5  slot 65535  RVA 0x02E969F0
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_3(uint jarg1, float jarg2, uint jarg3);
    // 0x060003D6  slot 65535  RVA 0x02E96A90
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_4(string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5, bool jarg6);
    // 0x060003D7  slot 65535  RVA 0x02E96B68
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_5(string jarg1, float jarg2, uint jarg3, int jarg4, int jarg5);
    // 0x060003D8  slot 65535  RVA 0x02E96C38
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_6(string jarg1, float jarg2, uint jarg3, int jarg4);
    // 0x060003D9  slot 65535  RVA 0x02E96CF8
    public static int CSharp_SetRTPCValueByPlayingID__SWIG_7(string jarg1, float jarg2, uint jarg3);
    // 0x060003DA  slot 65535  RVA 0x02E96DB0
    public static int CSharp_ResetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);
    // 0x060003DB  slot 65535  RVA 0x02E96E60
    public static int CSharp_ResetRTPCValue__SWIG_1(uint jarg1, ulong jarg2, int jarg3, int jarg4);
    // 0x060003DC  slot 65535  RVA 0x02E96F08
    public static int CSharp_ResetRTPCValue__SWIG_2(uint jarg1, ulong jarg2, int jarg3);
    // 0x060003DD  slot 65535  RVA 0x02E96FA0
    public static int CSharp_ResetRTPCValue__SWIG_3(uint jarg1, ulong jarg2);
    // 0x060003DE  slot 65535  RVA 0x02E97030
    public static int CSharp_ResetRTPCValue__SWIG_4(uint jarg1);
    // 0x060003DF  slot 65535  RVA 0x02E970B0
    public static int CSharp_ResetRTPCValue__SWIG_5(string jarg1, ulong jarg2, int jarg3, int jarg4, bool jarg5);
    // 0x060003E0  slot 65535  RVA 0x02E97178
    public static int CSharp_ResetRTPCValue__SWIG_6(string jarg1, ulong jarg2, int jarg3, int jarg4);
    // 0x060003E1  slot 65535  RVA 0x02E97238
    public static int CSharp_ResetRTPCValue__SWIG_7(string jarg1, ulong jarg2, int jarg3);
    // 0x060003E2  slot 65535  RVA 0x02E972E8
    public static int CSharp_ResetRTPCValue__SWIG_8(string jarg1, ulong jarg2);
    // 0x060003E3  slot 65535  RVA 0x02E97390
    public static int CSharp_ResetRTPCValue__SWIG_9(string jarg1);
    // 0x060003E4  slot 65535  RVA 0x02E97428
    public static int CSharp_SetSwitch__SWIG_0(uint jarg1, uint jarg2, ulong jarg3);
    // 0x060003E5  slot 65535  RVA 0x02E974C0
    public static int CSharp_SetSwitch__SWIG_1(string jarg1, string jarg2, ulong jarg3);
    // 0x060003E6  slot 65535  RVA 0x02E97584
    public static int CSharp_PostTrigger__SWIG_0(uint jarg1, ulong jarg2);
    // 0x060003E7  slot 65535  RVA 0x02E97614
    public static int CSharp_PostTrigger__SWIG_1(string jarg1, ulong jarg2);
    // 0x060003E8  slot 65535  RVA 0x02E976BC
    public static int CSharp_SetState__SWIG_0(uint jarg1, uint jarg2);
    // 0x060003E9  slot 65535  RVA 0x02E9774C
    public static int CSharp_SetState__SWIG_1(string jarg1, string jarg2);
    // 0x060003EA  slot 65535  RVA 0x02E9780C
    public static int CSharp_SetGameObjectAuxSendValues(ulong jarg1, System.IntPtr jarg2, uint jarg3);
    // 0x060003EB  slot 65535  RVA 0x02E978A4
    public static int CSharp_SetGameObjectOutputBusVolume(ulong jarg1, ulong jarg2, float jarg3);
    // 0x060003EC  slot 65535  RVA 0x02E97944
    public static int CSharp_SetActorMixerEffect(uint jarg1, uint jarg2, uint jarg3);
    // 0x060003ED  slot 65535  RVA 0x02E979DC
    public static int CSharp_SetBusEffect__SWIG_0(uint jarg1, uint jarg2, uint jarg3);
    // 0x060003EE  slot 65535  RVA 0x02E97A74
    public static int CSharp_SetBusEffect__SWIG_1(string jarg1, uint jarg2, uint jarg3);
    // 0x060003EF  slot 65535  RVA 0x02E97B24
    public static int CSharp_SetOutputDeviceEffect(ulong jarg1, uint jarg2, uint jarg3);
    // 0x060003F0  slot 65535  RVA 0x02E97BBC
    public static int CSharp_SetMixer__SWIG_0(uint jarg1, uint jarg2);
    // 0x060003F1  slot 65535  RVA 0x02E97C4C
    public static int CSharp_SetMixer__SWIG_1(string jarg1, uint jarg2);
    // 0x060003F2  slot 65535  RVA 0x02E97CF4
    public static int CSharp_SetBusConfig__SWIG_0(uint jarg1, System.IntPtr jarg2);
    // 0x060003F3  slot 65535  RVA 0x02E97D84
    public static int CSharp_SetBusConfig__SWIG_1(string jarg1, System.IntPtr jarg2);
    // 0x060003F4  slot 65535  RVA 0x02E97E2C
    public static int CSharp_SetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, float jarg3, float jarg4);
    // 0x060003F5  slot 65535  RVA 0x02E97ED4
    public static int CSharp_SetMultipleObstructionAndOcclusion(ulong jarg1, ulong jarg2, System.IntPtr jarg3, uint jarg4);
    // 0x060003F6  slot 65535  RVA 0x02E97F7C
    public static int CSharp_StartOutputCapture(string jarg1);
    // 0x060003F7  slot 65535  RVA 0x02E98014
    public static int CSharp_StopOutputCapture();
    // 0x060003F8  slot 65535  RVA 0x02E98088
    public static int CSharp_AddOutputCaptureMarker(string jarg1);
    // 0x060003F9  slot 65535  RVA 0x02E98120
    public static uint CSharp_GetSampleRate();
    // 0x060003FA  slot 65535  RVA 0x02E98194
    public static int CSharp_StartProfilerCapture(string jarg1);
    // 0x060003FB  slot 65535  RVA 0x02E9822C
    public static int CSharp_StopProfilerCapture();
    // 0x060003FC  slot 65535  RVA 0x02E982A0
    public static int CSharp_SetOfflineRenderingFrameTime(float jarg1);
    // 0x060003FD  slot 65535  RVA 0x02E98328
    public static int CSharp_SetOfflineRendering(bool jarg1);
    // 0x060003FE  slot 65535  RVA 0x02E983A8
    public static int CSharp_RemoveOutput(ulong jarg1);
    // 0x060003FF  slot 65535  RVA 0x02E98428
    public static int CSharp_ReplaceOutput__SWIG_0(System.IntPtr jarg1, ulong jarg2, ulong jarg3);
    // 0x06000400  slot 65535  RVA 0x02E984C0
    public static int CSharp_ReplaceOutput__SWIG_1(System.IntPtr jarg1, ulong jarg2);
    // 0x06000401  slot 65535  RVA 0x02E98550
    public static ulong CSharp_GetOutputID__SWIG_0(uint jarg1, uint jarg2);
    // 0x06000402  slot 65535  RVA 0x02E985E0
    public static ulong CSharp_GetOutputID__SWIG_1(string jarg1, uint jarg2);
    // 0x06000403  slot 65535  RVA 0x02E98688
    public static int CSharp_SetBusDevice__SWIG_0(uint jarg1, uint jarg2);
    // 0x06000404  slot 65535  RVA 0x02E98718
    public static int CSharp_SetBusDevice__SWIG_1(string jarg1, string jarg2);
    // 0x06000405  slot 65535  RVA 0x02E987D8
    public static int CSharp_GetDeviceList__SWIG_0(uint jarg1, uint jarg2, uint jarg3, System.IntPtr jarg4);
    // 0x06000406  slot 65535  RVA 0x02E98880
    public static int CSharp_GetDeviceList__SWIG_1(uint jarg1, uint jarg2, System.IntPtr jarg3);
    // 0x06000407  slot 65535  RVA 0x02E98918
    public static int CSharp_SetOutputVolume(ulong jarg1, float jarg2);
    // 0x06000408  slot 65535  RVA 0x02E989A8
    public static int CSharp_GetDeviceSpatialAudioSupport(uint jarg1);
    // 0x06000409  slot 65535  RVA 0x02E98A28
    public static int CSharp_Suspend__SWIG_0(bool jarg1);
    // 0x0600040A  slot 65535  RVA 0x02E98AA8
    public static int CSharp_Suspend__SWIG_1();
    // 0x0600040B  slot 65535  RVA 0x02E98B1C
    public static int CSharp_WakeupFromSuspend();
    // 0x0600040C  slot 65535  RVA 0x02E98B90
    public static uint CSharp_GetBufferTick();
    // 0x0600040D  slot 65535  RVA 0x02E98C04
    public static ulong CSharp_GetSampleTick();
    // 0x0600040E  slot 65535  RVA 0x02E98C78
    public static void CSharp_AkSegmentInfo_iCurrentPosition_set(System.IntPtr jarg1, int jarg2);
    // 0x0600040F  slot 65535  RVA 0x02E98D08
    public static int CSharp_AkSegmentInfo_iCurrentPosition_get(System.IntPtr jarg1);
    // 0x06000410  slot 65535  RVA 0x02E98D88
    public static void CSharp_AkSegmentInfo_iPreEntryDuration_set(System.IntPtr jarg1, int jarg2);
    // 0x06000411  slot 65535  RVA 0x02E98E18
    public static int CSharp_AkSegmentInfo_iPreEntryDuration_get(System.IntPtr jarg1);
    // 0x06000412  slot 65535  RVA 0x02E98E98
    public static void CSharp_AkSegmentInfo_iActiveDuration_set(System.IntPtr jarg1, int jarg2);
    // 0x06000413  slot 65535  RVA 0x02E98F28
    public static int CSharp_AkSegmentInfo_iActiveDuration_get(System.IntPtr jarg1);
    // 0x06000414  slot 65535  RVA 0x02E98FA8
    public static void CSharp_AkSegmentInfo_iPostExitDuration_set(System.IntPtr jarg1, int jarg2);
    // 0x06000415  slot 65535  RVA 0x02E99038
    public static int CSharp_AkSegmentInfo_iPostExitDuration_get(System.IntPtr jarg1);
    // 0x06000416  slot 65535  RVA 0x02E990B8
    public static void CSharp_AkSegmentInfo_iRemainingLookAheadTime_set(System.IntPtr jarg1, int jarg2);
    // 0x06000417  slot 65535  RVA 0x02E99148
    public static int CSharp_AkSegmentInfo_iRemainingLookAheadTime_get(System.IntPtr jarg1);
    // 0x06000418  slot 65535  RVA 0x02E991C8
    public static void CSharp_AkSegmentInfo_fBeatDuration_set(System.IntPtr jarg1, float jarg2);
    // 0x06000419  slot 65535  RVA 0x02E99258
    public static float CSharp_AkSegmentInfo_fBeatDuration_get(System.IntPtr jarg1);
    // 0x0600041A  slot 65535  RVA 0x02E992D8
    public static void CSharp_AkSegmentInfo_fBarDuration_set(System.IntPtr jarg1, float jarg2);
    // 0x0600041B  slot 65535  RVA 0x02E99368
    public static float CSharp_AkSegmentInfo_fBarDuration_get(System.IntPtr jarg1);
    // 0x0600041C  slot 65535  RVA 0x02E993E8
    public static void CSharp_AkSegmentInfo_fGridDuration_set(System.IntPtr jarg1, float jarg2);
    // 0x0600041D  slot 65535  RVA 0x02E99478
    public static float CSharp_AkSegmentInfo_fGridDuration_get(System.IntPtr jarg1);
    // 0x0600041E  slot 65535  RVA 0x02E994F8
    public static void CSharp_AkSegmentInfo_fGridOffset_set(System.IntPtr jarg1, float jarg2);
    // 0x0600041F  slot 65535  RVA 0x02E99588
    public static float CSharp_AkSegmentInfo_fGridOffset_get(System.IntPtr jarg1);
    // 0x06000420  slot 65535  RVA 0x02E99608
    public static System.IntPtr CSharp_new_AkSegmentInfo();
    // 0x06000421  slot 65535  RVA 0x02E9967C
    public static void CSharp_delete_AkSegmentInfo(System.IntPtr jarg1);
    // 0x06000422  slot 65535  RVA 0x02E996FC
    public static void CSharp_AkResourceMonitorDataSummary_totalCPU_set(System.IntPtr jarg1, float jarg2);
    // 0x06000423  slot 65535  RVA 0x02E9978C
    public static float CSharp_AkResourceMonitorDataSummary_totalCPU_get(System.IntPtr jarg1);
    // 0x06000424  slot 65535  RVA 0x02E9980C
    public static void CSharp_AkResourceMonitorDataSummary_pluginCPU_set(System.IntPtr jarg1, float jarg2);
    // 0x06000425  slot 65535  RVA 0x02E9989C
    public static float CSharp_AkResourceMonitorDataSummary_pluginCPU_get(System.IntPtr jarg1);
    // 0x06000426  slot 65535  RVA 0x02E9991C
    public static void CSharp_AkResourceMonitorDataSummary_physicalVoices_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000427  slot 65535  RVA 0x02E999AC
    public static uint CSharp_AkResourceMonitorDataSummary_physicalVoices_get(System.IntPtr jarg1);
    // 0x06000428  slot 65535  RVA 0x02E99A2C
    public static void CSharp_AkResourceMonitorDataSummary_virtualVoices_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000429  slot 65535  RVA 0x02E99ABC
    public static uint CSharp_AkResourceMonitorDataSummary_virtualVoices_get(System.IntPtr jarg1);
    // 0x0600042A  slot 65535  RVA 0x02E99B3C
    public static void CSharp_AkResourceMonitorDataSummary_totalVoices_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600042B  slot 65535  RVA 0x02E99BCC
    public static uint CSharp_AkResourceMonitorDataSummary_totalVoices_get(System.IntPtr jarg1);
    // 0x0600042C  slot 65535  RVA 0x02E99C4C
    public static void CSharp_AkResourceMonitorDataSummary_nbActiveEvents_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600042D  slot 65535  RVA 0x02E99CDC
    public static uint CSharp_AkResourceMonitorDataSummary_nbActiveEvents_get(System.IntPtr jarg1);
    // 0x0600042E  slot 65535  RVA 0x02E99D5C
    public static System.IntPtr CSharp_new_AkResourceMonitorDataSummary();
    // 0x0600042F  slot 65535  RVA 0x02E99DD0
    public static void CSharp_delete_AkResourceMonitorDataSummary(System.IntPtr jarg1);
    // 0x06000430  slot 65535  RVA 0x02E99E50
    public static byte CSharp_AK_INVALID_MIDI_CHANNEL_get();
    // 0x06000431  slot 65535  RVA 0x02E99EC4
    public static byte CSharp_AK_INVALID_MIDI_NOTE_get();
    // 0x06000432  slot 65535  RVA 0x02E99F38
    public static void CSharp_AkMIDIEvent_byChan_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000433  slot 65535  RVA 0x02E99FC8
    public static byte CSharp_AkMIDIEvent_byChan_get(System.IntPtr jarg1);
    // 0x06000434  slot 65535  RVA 0x02E9A048
    public static void CSharp_AkMIDIEvent_tGen_byParam1_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000435  slot 65535  RVA 0x02E9A0D8
    public static byte CSharp_AkMIDIEvent_tGen_byParam1_get(System.IntPtr jarg1);
    // 0x06000436  slot 65535  RVA 0x02E9A158
    public static void CSharp_AkMIDIEvent_tGen_byParam2_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000437  slot 65535  RVA 0x02E9A1E8
    public static byte CSharp_AkMIDIEvent_tGen_byParam2_get(System.IntPtr jarg1);
    // 0x06000438  slot 65535  RVA 0x02E9A268
    public static System.IntPtr CSharp_new_AkMIDIEvent_tGen();
    // 0x06000439  slot 65535  RVA 0x02E9A2DC
    public static void CSharp_delete_AkMIDIEvent_tGen(System.IntPtr jarg1);
    // 0x0600043A  slot 65535  RVA 0x02E9A35C
    public static void CSharp_AkMIDIEvent_tNoteOnOff_byNote_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600043B  slot 65535  RVA 0x02E9A3EC
    public static byte CSharp_AkMIDIEvent_tNoteOnOff_byNote_get(System.IntPtr jarg1);
    // 0x0600043C  slot 65535  RVA 0x02E9A46C
    public static void CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600043D  slot 65535  RVA 0x02E9A4FC
    public static byte CSharp_AkMIDIEvent_tNoteOnOff_byVelocity_get(System.IntPtr jarg1);
    // 0x0600043E  slot 65535  RVA 0x02E9A57C
    public static System.IntPtr CSharp_new_AkMIDIEvent_tNoteOnOff();
    // 0x0600043F  slot 65535  RVA 0x02E9A5F0
    public static void CSharp_delete_AkMIDIEvent_tNoteOnOff(System.IntPtr jarg1);
    // 0x06000440  slot 65535  RVA 0x02E9A670
    public static void CSharp_AkMIDIEvent_tCc_byCc_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000441  slot 65535  RVA 0x02E9A700
    public static byte CSharp_AkMIDIEvent_tCc_byCc_get(System.IntPtr jarg1);
    // 0x06000442  slot 65535  RVA 0x02E9A780
    public static void CSharp_AkMIDIEvent_tCc_byValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000443  slot 65535  RVA 0x02E9A810
    public static byte CSharp_AkMIDIEvent_tCc_byValue_get(System.IntPtr jarg1);
    // 0x06000444  slot 65535  RVA 0x02E9A890
    public static System.IntPtr CSharp_new_AkMIDIEvent_tCc();
    // 0x06000445  slot 65535  RVA 0x02E9A904
    public static void CSharp_delete_AkMIDIEvent_tCc(System.IntPtr jarg1);
    // 0x06000446  slot 65535  RVA 0x02E9A984
    public static void CSharp_AkMIDIEvent_tPitchBend_byValueLsb_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000447  slot 65535  RVA 0x02E9AA14
    public static byte CSharp_AkMIDIEvent_tPitchBend_byValueLsb_get(System.IntPtr jarg1);
    // 0x06000448  slot 65535  RVA 0x02E9AA94
    public static void CSharp_AkMIDIEvent_tPitchBend_byValueMsb_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000449  slot 65535  RVA 0x02E9AB24
    public static byte CSharp_AkMIDIEvent_tPitchBend_byValueMsb_get(System.IntPtr jarg1);
    // 0x0600044A  slot 65535  RVA 0x02E9ABA4
    public static System.IntPtr CSharp_new_AkMIDIEvent_tPitchBend();
    // 0x0600044B  slot 65535  RVA 0x02E9AC18
    public static void CSharp_delete_AkMIDIEvent_tPitchBend(System.IntPtr jarg1);
    // 0x0600044C  slot 65535  RVA 0x02E9AC98
    public static void CSharp_AkMIDIEvent_tNoteAftertouch_byNote_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600044D  slot 65535  RVA 0x02E9AD28
    public static byte CSharp_AkMIDIEvent_tNoteAftertouch_byNote_get(System.IntPtr jarg1);
    // 0x0600044E  slot 65535  RVA 0x02E9ADA8
    public static void CSharp_AkMIDIEvent_tNoteAftertouch_byValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600044F  slot 65535  RVA 0x02E9AE38
    public static byte CSharp_AkMIDIEvent_tNoteAftertouch_byValue_get(System.IntPtr jarg1);
    // 0x06000450  slot 65535  RVA 0x02E9AEB8
    public static System.IntPtr CSharp_new_AkMIDIEvent_tNoteAftertouch();
    // 0x06000451  slot 65535  RVA 0x02E9AF2C
    public static void CSharp_delete_AkMIDIEvent_tNoteAftertouch(System.IntPtr jarg1);
    // 0x06000452  slot 65535  RVA 0x02E9AFAC
    public static void CSharp_AkMIDIEvent_tChanAftertouch_byValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000453  slot 65535  RVA 0x02E9B03C
    public static byte CSharp_AkMIDIEvent_tChanAftertouch_byValue_get(System.IntPtr jarg1);
    // 0x06000454  slot 65535  RVA 0x02E9B0BC
    public static System.IntPtr CSharp_new_AkMIDIEvent_tChanAftertouch();
    // 0x06000455  slot 65535  RVA 0x02E9B130
    public static void CSharp_delete_AkMIDIEvent_tChanAftertouch(System.IntPtr jarg1);
    // 0x06000456  slot 65535  RVA 0x02E9B1B0
    public static void CSharp_AkMIDIEvent_tProgramChange_byProgramNum_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000457  slot 65535  RVA 0x02E9B240
    public static byte CSharp_AkMIDIEvent_tProgramChange_byProgramNum_get(System.IntPtr jarg1);
    // 0x06000458  slot 65535  RVA 0x02E9B2C0
    public static System.IntPtr CSharp_new_AkMIDIEvent_tProgramChange();
    // 0x06000459  slot 65535  RVA 0x02E9B334
    public static void CSharp_delete_AkMIDIEvent_tProgramChange(System.IntPtr jarg1);
    // 0x0600045A  slot 65535  RVA 0x02E9B3B4
    public static void CSharp_AkMIDIEvent_tWwiseCmd_uCmd_set(System.IntPtr jarg1, ushort jarg2);
    // 0x0600045B  slot 65535  RVA 0x02E9B444
    public static ushort CSharp_AkMIDIEvent_tWwiseCmd_uCmd_get(System.IntPtr jarg1);
    // 0x0600045C  slot 65535  RVA 0x02E9B4C4
    public static void CSharp_AkMIDIEvent_tWwiseCmd_uArg_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600045D  slot 65535  RVA 0x02E9B554
    public static uint CSharp_AkMIDIEvent_tWwiseCmd_uArg_get(System.IntPtr jarg1);
    // 0x0600045E  slot 65535  RVA 0x02E9B5D4
    public static System.IntPtr CSharp_new_AkMIDIEvent_tWwiseCmd();
    // 0x0600045F  slot 65535  RVA 0x02E9B648
    public static void CSharp_delete_AkMIDIEvent_tWwiseCmd(System.IntPtr jarg1);
    // 0x06000460  slot 65535  RVA 0x02E9B6C8
    public static void CSharp_AkMIDIEvent_Gen_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000461  slot 65535  RVA 0x02E9B758
    public static System.IntPtr CSharp_AkMIDIEvent_Gen_get(System.IntPtr jarg1);
    // 0x06000462  slot 65535  RVA 0x02E9B7D8
    public static void CSharp_AkMIDIEvent_Cc_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000463  slot 65535  RVA 0x02E9B868
    public static System.IntPtr CSharp_AkMIDIEvent_Cc_get(System.IntPtr jarg1);
    // 0x06000464  slot 65535  RVA 0x02E9B8E8
    public static void CSharp_AkMIDIEvent_NoteOnOff_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000465  slot 65535  RVA 0x02E9B978
    public static System.IntPtr CSharp_AkMIDIEvent_NoteOnOff_get(System.IntPtr jarg1);
    // 0x06000466  slot 65535  RVA 0x02E9B9F8
    public static void CSharp_AkMIDIEvent_PitchBend_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000467  slot 65535  RVA 0x02E9BA88
    public static System.IntPtr CSharp_AkMIDIEvent_PitchBend_get(System.IntPtr jarg1);
    // 0x06000468  slot 65535  RVA 0x02E9BB08
    public static void CSharp_AkMIDIEvent_NoteAftertouch_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000469  slot 65535  RVA 0x02E9BB98
    public static System.IntPtr CSharp_AkMIDIEvent_NoteAftertouch_get(System.IntPtr jarg1);
    // 0x0600046A  slot 65535  RVA 0x02E9BC18
    public static void CSharp_AkMIDIEvent_ChanAftertouch_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600046B  slot 65535  RVA 0x02E9BCA8
    public static System.IntPtr CSharp_AkMIDIEvent_ChanAftertouch_get(System.IntPtr jarg1);
    // 0x0600046C  slot 65535  RVA 0x02E9BD28
    public static void CSharp_AkMIDIEvent_ProgramChange_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600046D  slot 65535  RVA 0x02E9BDB8
    public static System.IntPtr CSharp_AkMIDIEvent_ProgramChange_get(System.IntPtr jarg1);
    // 0x0600046E  slot 65535  RVA 0x02E9BE38
    public static void CSharp_AkMIDIEvent_WwiseCmd_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600046F  slot 65535  RVA 0x02E9BEC8
    public static System.IntPtr CSharp_AkMIDIEvent_WwiseCmd_get(System.IntPtr jarg1);
    // 0x06000470  slot 65535  RVA 0x02E9BF48
    public static void CSharp_AkMIDIEvent_byType_set(System.IntPtr jarg1, int jarg2);
    // 0x06000471  slot 65535  RVA 0x02E9BFD8
    public static int CSharp_AkMIDIEvent_byType_get(System.IntPtr jarg1);
    // 0x06000472  slot 65535  RVA 0x02E9C058
    public static void CSharp_AkMIDIEvent_byOnOffNote_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000473  slot 65535  RVA 0x02E9C0E8
    public static byte CSharp_AkMIDIEvent_byOnOffNote_get(System.IntPtr jarg1);
    // 0x06000474  slot 65535  RVA 0x02E9C168
    public static void CSharp_AkMIDIEvent_byVelocity_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000475  slot 65535  RVA 0x02E9C1F8
    public static byte CSharp_AkMIDIEvent_byVelocity_get(System.IntPtr jarg1);
    // 0x06000476  slot 65535  RVA 0x02E9C278
    public static void CSharp_AkMIDIEvent_byCc_set(System.IntPtr jarg1, int jarg2);
    // 0x06000477  slot 65535  RVA 0x02E9C308
    public static int CSharp_AkMIDIEvent_byCc_get(System.IntPtr jarg1);
    // 0x06000478  slot 65535  RVA 0x02E9C388
    public static void CSharp_AkMIDIEvent_byCcValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000479  slot 65535  RVA 0x02E9C418
    public static byte CSharp_AkMIDIEvent_byCcValue_get(System.IntPtr jarg1);
    // 0x0600047A  slot 65535  RVA 0x02E9C498
    public static void CSharp_AkMIDIEvent_byValueLsb_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600047B  slot 65535  RVA 0x02E9C528
    public static byte CSharp_AkMIDIEvent_byValueLsb_get(System.IntPtr jarg1);
    // 0x0600047C  slot 65535  RVA 0x02E9C5A8
    public static void CSharp_AkMIDIEvent_byValueMsb_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600047D  slot 65535  RVA 0x02E9C638
    public static byte CSharp_AkMIDIEvent_byValueMsb_get(System.IntPtr jarg1);
    // 0x0600047E  slot 65535  RVA 0x02E9C6B8
    public static void CSharp_AkMIDIEvent_byAftertouchNote_set(System.IntPtr jarg1, byte jarg2);
    // 0x0600047F  slot 65535  RVA 0x02E9C748
    public static byte CSharp_AkMIDIEvent_byAftertouchNote_get(System.IntPtr jarg1);
    // 0x06000480  slot 65535  RVA 0x02E9C7C8
    public static void CSharp_AkMIDIEvent_byNoteAftertouchValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000481  slot 65535  RVA 0x02E9C858
    public static byte CSharp_AkMIDIEvent_byNoteAftertouchValue_get(System.IntPtr jarg1);
    // 0x06000482  slot 65535  RVA 0x02E9C8D8
    public static void CSharp_AkMIDIEvent_byChanAftertouchValue_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000483  slot 65535  RVA 0x02E9C968
    public static byte CSharp_AkMIDIEvent_byChanAftertouchValue_get(System.IntPtr jarg1);
    // 0x06000484  slot 65535  RVA 0x02E9C9E8
    public static void CSharp_AkMIDIEvent_byProgramNum_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000485  slot 65535  RVA 0x02E9CA78
    public static byte CSharp_AkMIDIEvent_byProgramNum_get(System.IntPtr jarg1);
    // 0x06000486  slot 65535  RVA 0x02E9CAF8
    public static void CSharp_AkMIDIEvent_uCmd_set(System.IntPtr jarg1, ushort jarg2);
    // 0x06000487  slot 65535  RVA 0x02E9CB88
    public static ushort CSharp_AkMIDIEvent_uCmd_get(System.IntPtr jarg1);
    // 0x06000488  slot 65535  RVA 0x02E9CC08
    public static void CSharp_AkMIDIEvent_uArg_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000489  slot 65535  RVA 0x02E9CC98
    public static uint CSharp_AkMIDIEvent_uArg_get(System.IntPtr jarg1);
    // 0x0600048A  slot 65535  RVA 0x02E9CD18
    public static System.IntPtr CSharp_new_AkMIDIEvent();
    // 0x0600048B  slot 65535  RVA 0x02E9CD8C
    public static void CSharp_delete_AkMIDIEvent(System.IntPtr jarg1);
    // 0x0600048C  slot 65535  RVA 0x02E9CE0C
    public static void CSharp_AkMIDIPost_uOffset_set(System.IntPtr jarg1, ulong jarg2);
    // 0x0600048D  slot 65535  RVA 0x02E9CE9C
    public static ulong CSharp_AkMIDIPost_uOffset_get(System.IntPtr jarg1);
    // 0x0600048E  slot 65535  RVA 0x02E9CF1C
    public static uint CSharp_AkMIDIPost_PostOnEvent__SWIG_0(System.IntPtr jarg1, uint jarg2, ulong jarg3, uint jarg4);
    // 0x0600048F  slot 65535  RVA 0x02E9CFC4
    public static uint CSharp_AkMIDIPost_PostOnEvent__SWIG_1(System.IntPtr jarg1, uint jarg2, ulong jarg3, uint jarg4, bool jarg5);
    // 0x06000490  slot 65535  RVA 0x02E9D074
    public static uint CSharp_AkMIDIPost_PostOnEvent__SWIG_2(System.IntPtr jarg1, uint jarg2, ulong jarg3, uint jarg4, bool jarg5, uint jarg6, System.IntPtr jarg7, System.IntPtr jarg8);
    // 0x06000491  slot 65535  RVA 0x02E9D14C
    public static uint CSharp_AkMIDIPost_PostOnEvent__SWIG_3(System.IntPtr jarg1, uint jarg2, ulong jarg3, uint jarg4, bool jarg5, uint jarg6, System.IntPtr jarg7, System.IntPtr jarg8, uint jarg9);
    // 0x06000492  slot 65535  RVA 0x02E9D22C
    public static void CSharp_AkMIDIPost_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000493  slot 65535  RVA 0x02E9D2BC
    public static int CSharp_AkMIDIPost_GetSizeOf();
    // 0x06000494  slot 65535  RVA 0x02E9D330
    public static System.IntPtr CSharp_new_AkMIDIPost();
    // 0x06000495  slot 65535  RVA 0x02E9D3A4
    public static void CSharp_delete_AkMIDIPost(System.IntPtr jarg1);
    // 0x06000496  slot 65535  RVA 0x02E9D424
    public static void CSharp_AkMusicSettings_fStreamingLookAheadRatio_set(System.IntPtr jarg1, float jarg2);
    // 0x06000497  slot 65535  RVA 0x02E9D4B4
    public static float CSharp_AkMusicSettings_fStreamingLookAheadRatio_get(System.IntPtr jarg1);
    // 0x06000498  slot 65535  RVA 0x02E9D534
    public static void CSharp_delete_AkMusicSettings(System.IntPtr jarg1);
    // 0x06000499  slot 65535  RVA 0x02E9D5B4
    public static int CSharp_GetPlayingSegmentInfo__SWIG_0(uint jarg1, System.IntPtr jarg2, bool jarg3);
    // 0x0600049A  slot 65535  RVA 0x02E9D64C
    public static int CSharp_GetPlayingSegmentInfo__SWIG_1(uint jarg1, System.IntPtr jarg2);
    // 0x0600049B  slot 65535  RVA 0x02E9D6DC
    public static System.IntPtr CSharp_AkSerializedCallbackHeader_pPackage_get(System.IntPtr jarg1);
    // 0x0600049C  slot 65535  RVA 0x02E9D75C
    public static uint CSharp_AkSerializedCallbackHeader_eType_get(System.IntPtr jarg1);
    // 0x0600049D  slot 65535  RVA 0x02E9D7DC
    public static System.IntPtr CSharp_AkSerializedCallbackHeader_GetData(System.IntPtr jarg1);
    // 0x0600049E  slot 65535  RVA 0x02E9D85C
    public static System.IntPtr CSharp_AkSerializedCallbackHeader_pNext_get(System.IntPtr jarg1);
    // 0x0600049F  slot 65535  RVA 0x02E9D8DC
    public static System.IntPtr CSharp_new_AkSerializedCallbackHeader();
    // 0x060004A0  slot 65535  RVA 0x02E9D950
    public static void CSharp_delete_AkSerializedCallbackHeader(System.IntPtr jarg1);
    // 0x060004A1  slot 65535  RVA 0x02E9D9D0
    public static System.IntPtr CSharp_AkCallbackInfo_pCookie_get(System.IntPtr jarg1);
    // 0x060004A2  slot 65535  RVA 0x02E9DA50
    public static ulong CSharp_AkCallbackInfo_gameObjID_get(System.IntPtr jarg1);
    // 0x060004A3  slot 65535  RVA 0x02E9DAD0
    public static System.IntPtr CSharp_new_AkCallbackInfo();
    // 0x060004A4  slot 65535  RVA 0x02E9DB44
    public static void CSharp_delete_AkCallbackInfo(System.IntPtr jarg1);
    // 0x060004A5  slot 65535  RVA 0x02E9DBC4
    public static uint CSharp_AkEventCallbackInfo_playingID_get(System.IntPtr jarg1);
    // 0x060004A6  slot 65535  RVA 0x02E9DC44
    public static uint CSharp_AkEventCallbackInfo_eventID_get(System.IntPtr jarg1);
    // 0x060004A7  slot 65535  RVA 0x02E9DCC4
    public static System.IntPtr CSharp_new_AkEventCallbackInfo();
    // 0x060004A8  slot 65535  RVA 0x02E9DD38
    public static void CSharp_delete_AkEventCallbackInfo(System.IntPtr jarg1);
    // 0x060004A9  slot 65535  RVA 0x02E9DDB8
    public static byte CSharp_AkMIDIEventCallbackInfo_byChan_get(System.IntPtr jarg1);
    // 0x060004AA  slot 65535  RVA 0x02E9DE38
    public static byte CSharp_AkMIDIEventCallbackInfo_byParam1_get(System.IntPtr jarg1);
    // 0x060004AB  slot 65535  RVA 0x02E9DEB8
    public static byte CSharp_AkMIDIEventCallbackInfo_byParam2_get(System.IntPtr jarg1);
    // 0x060004AC  slot 65535  RVA 0x02E9DF38
    public static int CSharp_AkMIDIEventCallbackInfo_byType_get(System.IntPtr jarg1);
    // 0x060004AD  slot 65535  RVA 0x02E9DFB8
    public static byte CSharp_AkMIDIEventCallbackInfo_byOnOffNote_get(System.IntPtr jarg1);
    // 0x060004AE  slot 65535  RVA 0x02E9E038
    public static byte CSharp_AkMIDIEventCallbackInfo_byVelocity_get(System.IntPtr jarg1);
    // 0x060004AF  slot 65535  RVA 0x02E9E0B8
    public static int CSharp_AkMIDIEventCallbackInfo_byCc_get(System.IntPtr jarg1);
    // 0x060004B0  slot 65535  RVA 0x02E9E138
    public static byte CSharp_AkMIDIEventCallbackInfo_byCcValue_get(System.IntPtr jarg1);
    // 0x060004B1  slot 65535  RVA 0x02E9E1B8
    public static byte CSharp_AkMIDIEventCallbackInfo_byValueLsb_get(System.IntPtr jarg1);
    // 0x060004B2  slot 65535  RVA 0x02E9E238
    public static byte CSharp_AkMIDIEventCallbackInfo_byValueMsb_get(System.IntPtr jarg1);
    // 0x060004B3  slot 65535  RVA 0x02E9E2B8
    public static byte CSharp_AkMIDIEventCallbackInfo_byAftertouchNote_get(System.IntPtr jarg1);
    // 0x060004B4  slot 65535  RVA 0x02E9E338
    public static byte CSharp_AkMIDIEventCallbackInfo_byNoteAftertouchValue_get(System.IntPtr jarg1);
    // 0x060004B5  slot 65535  RVA 0x02E9E3B8
    public static byte CSharp_AkMIDIEventCallbackInfo_byChanAftertouchValue_get(System.IntPtr jarg1);
    // 0x060004B6  slot 65535  RVA 0x02E9E438
    public static byte CSharp_AkMIDIEventCallbackInfo_byProgramNum_get(System.IntPtr jarg1);
    // 0x060004B7  slot 65535  RVA 0x02E9E4B8
    public static System.IntPtr CSharp_new_AkMIDIEventCallbackInfo();
    // 0x060004B8  slot 65535  RVA 0x02E9E52C
    public static void CSharp_delete_AkMIDIEventCallbackInfo(System.IntPtr jarg1);
    // 0x060004B9  slot 65535  RVA 0x02E9E5AC
    public static uint CSharp_AkMarkerCallbackInfo_uIdentifier_get(System.IntPtr jarg1);
    // 0x060004BA  slot 65535  RVA 0x02E9E62C
    public static uint CSharp_AkMarkerCallbackInfo_uPosition_get(System.IntPtr jarg1);
    // 0x060004BB  slot 65535  RVA 0x02E9E6AC
    public static System.IntPtr CSharp_AkMarkerCallbackInfo_strLabel_get(System.IntPtr jarg1);
    // 0x060004BC  slot 65535  RVA 0x02E9E72C
    public static System.IntPtr CSharp_new_AkMarkerCallbackInfo();
    // 0x060004BD  slot 65535  RVA 0x02E9E7A0
    public static void CSharp_delete_AkMarkerCallbackInfo(System.IntPtr jarg1);
    // 0x060004BE  slot 65535  RVA 0x02E9E820
    public static float CSharp_AkDurationCallbackInfo_fDuration_get(System.IntPtr jarg1);
    // 0x060004BF  slot 65535  RVA 0x02E9E8A0
    public static float CSharp_AkDurationCallbackInfo_fEstimatedDuration_get(System.IntPtr jarg1);
    // 0x060004C0  slot 65535  RVA 0x02E9E920
    public static uint CSharp_AkDurationCallbackInfo_audioNodeID_get(System.IntPtr jarg1);
    // 0x060004C1  slot 65535  RVA 0x02E9E9A0
    public static uint CSharp_AkDurationCallbackInfo_mediaID_get(System.IntPtr jarg1);
    // 0x060004C2  slot 65535  RVA 0x02E9EA20
    public static bool CSharp_AkDurationCallbackInfo_bStreaming_get(System.IntPtr jarg1);
    // 0x060004C3  slot 65535  RVA 0x02E9EAA8
    public static System.IntPtr CSharp_new_AkDurationCallbackInfo();
    // 0x060004C4  slot 65535  RVA 0x02E9EB1C
    public static void CSharp_delete_AkDurationCallbackInfo(System.IntPtr jarg1);
    // 0x060004C5  slot 65535  RVA 0x02E9EB9C
    public static uint CSharp_AkDynamicSequenceItemCallbackInfo_playingID_get(System.IntPtr jarg1);
    // 0x060004C6  slot 65535  RVA 0x02E9EC1C
    public static uint CSharp_AkDynamicSequenceItemCallbackInfo_audioNodeID_get(System.IntPtr jarg1);
    // 0x060004C7  slot 65535  RVA 0x02E9EC9C
    public static System.IntPtr CSharp_AkDynamicSequenceItemCallbackInfo_pCustomInfo_get(System.IntPtr jarg1);
    // 0x060004C8  slot 65535  RVA 0x02E9ED1C
    public static System.IntPtr CSharp_new_AkDynamicSequenceItemCallbackInfo();
    // 0x060004C9  slot 65535  RVA 0x02E9ED90
    public static void CSharp_delete_AkDynamicSequenceItemCallbackInfo(System.IntPtr jarg1);
    // 0x060004CA  slot 65535  RVA 0x02E9EE10
    public static uint CSharp_AkMusicSyncCallbackInfo_playingID_get(System.IntPtr jarg1);
    // 0x060004CB  slot 65535  RVA 0x02E9EE90
    public static int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iCurrentPosition_get(System.IntPtr jarg1);
    // 0x060004CC  slot 65535  RVA 0x02E9EF10
    public static int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPreEntryDuration_get(System.IntPtr jarg1);
    // 0x060004CD  slot 65535  RVA 0x02E9EF90
    public static int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iActiveDuration_get(System.IntPtr jarg1);
    // 0x060004CE  slot 65535  RVA 0x02E9F010
    public static int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iPostExitDuration_get(System.IntPtr jarg1);
    // 0x060004CF  slot 65535  RVA 0x02E9F090
    public static int CSharp_AkMusicSyncCallbackInfo_segmentInfo_iRemainingLookAheadTime_get(System.IntPtr jarg1);
    // 0x060004D0  slot 65535  RVA 0x02E9F110
    public static float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBeatDuration_get(System.IntPtr jarg1);
    // 0x060004D1  slot 65535  RVA 0x02E9F190
    public static float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fBarDuration_get(System.IntPtr jarg1);
    // 0x060004D2  slot 65535  RVA 0x02E9F210
    public static float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridDuration_get(System.IntPtr jarg1);
    // 0x060004D3  slot 65535  RVA 0x02E9F290
    public static float CSharp_AkMusicSyncCallbackInfo_segmentInfo_fGridOffset_get(System.IntPtr jarg1);
    // 0x060004D4  slot 65535  RVA 0x02E9F310
    public static int CSharp_AkMusicSyncCallbackInfo_musicSyncType_get(System.IntPtr jarg1);
    // 0x060004D5  slot 65535  RVA 0x02E9F390
    public static System.IntPtr CSharp_AkMusicSyncCallbackInfo_userCueName_get(System.IntPtr jarg1);
    // 0x060004D6  slot 65535  RVA 0x02E9F410
    public static System.IntPtr CSharp_new_AkMusicSyncCallbackInfo();
    // 0x060004D7  slot 65535  RVA 0x02E9F484
    public static void CSharp_delete_AkMusicSyncCallbackInfo(System.IntPtr jarg1);
    // 0x060004D8  slot 65535  RVA 0x02E9F504
    public static uint CSharp_AkMusicPlaylistCallbackInfo_playlistID_get(System.IntPtr jarg1);
    // 0x060004D9  slot 65535  RVA 0x02E9F584
    public static uint CSharp_AkMusicPlaylistCallbackInfo_uNumPlaylistItems_get(System.IntPtr jarg1);
    // 0x060004DA  slot 65535  RVA 0x02E9F604
    public static uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistSelection_get(System.IntPtr jarg1);
    // 0x060004DB  slot 65535  RVA 0x02E9F684
    public static uint CSharp_AkMusicPlaylistCallbackInfo_uPlaylistItemDone_get(System.IntPtr jarg1);
    // 0x060004DC  slot 65535  RVA 0x02E9F704
    public static System.IntPtr CSharp_new_AkMusicPlaylistCallbackInfo();
    // 0x060004DD  slot 65535  RVA 0x02E9F778
    public static void CSharp_delete_AkMusicPlaylistCallbackInfo(System.IntPtr jarg1);
    // 0x060004DE  slot 65535  RVA 0x02E9F7F8
    public static uint CSharp_AkBankCallbackInfo_bankID_get(System.IntPtr jarg1);
    // 0x060004DF  slot 65535  RVA 0x02E9F878
    public static System.IntPtr CSharp_AkBankCallbackInfo_inMemoryBankPtr_get(System.IntPtr jarg1);
    // 0x060004E0  slot 65535  RVA 0x02E9F8F8
    public static int CSharp_AkBankCallbackInfo_loadResult_get(System.IntPtr jarg1);
    // 0x060004E1  slot 65535  RVA 0x02E9F978
    public static System.IntPtr CSharp_new_AkBankCallbackInfo();
    // 0x060004E2  slot 65535  RVA 0x02E9F9EC
    public static void CSharp_delete_AkBankCallbackInfo(System.IntPtr jarg1);
    // 0x060004E3  slot 65535  RVA 0x02E9FA6C
    public static int CSharp_AkMonitoringCallbackInfo_errorCode_get(System.IntPtr jarg1);
    // 0x060004E4  slot 65535  RVA 0x02E9FAEC
    public static int CSharp_AkMonitoringCallbackInfo_errorLevel_get(System.IntPtr jarg1);
    // 0x060004E5  slot 65535  RVA 0x02E9FB6C
    public static uint CSharp_AkMonitoringCallbackInfo_playingID_get(System.IntPtr jarg1);
    // 0x060004E6  slot 65535  RVA 0x02E9FBEC
    public static ulong CSharp_AkMonitoringCallbackInfo_gameObjID_get(System.IntPtr jarg1);
    // 0x060004E7  slot 65535  RVA 0x02E9FC6C
    public static System.IntPtr CSharp_AkMonitoringCallbackInfo_message_get(System.IntPtr jarg1);
    // 0x060004E8  slot 65535  RVA 0x02E9FCEC
    public static System.IntPtr CSharp_new_AkMonitoringCallbackInfo();
    // 0x060004E9  slot 65535  RVA 0x02E9FD60
    public static void CSharp_delete_AkMonitoringCallbackInfo(System.IntPtr jarg1);
    // 0x060004EA  slot 65535  RVA 0x02E9FDE0
    public static bool CSharp_AkAudioInterruptionCallbackInfo_bEnterInterruption_get(System.IntPtr jarg1);
    // 0x060004EB  slot 65535  RVA 0x02E9FE68
    public static System.IntPtr CSharp_new_AkAudioInterruptionCallbackInfo();
    // 0x060004EC  slot 65535  RVA 0x02E9FEDC
    public static void CSharp_delete_AkAudioInterruptionCallbackInfo(System.IntPtr jarg1);
    // 0x060004ED  slot 65535  RVA 0x02E9FF5C
    public static bool CSharp_AkAudioSourceChangeCallbackInfo_bOtherAudioPlaying_get(System.IntPtr jarg1);
    // 0x060004EE  slot 65535  RVA 0x02E9FFE4
    public static System.IntPtr CSharp_new_AkAudioSourceChangeCallbackInfo();
    // 0x060004EF  slot 65535  RVA 0x02EA0058
    public static void CSharp_delete_AkAudioSourceChangeCallbackInfo(System.IntPtr jarg1);
    // 0x060004F0  slot 65535  RVA 0x02EA00D8
    public static int CSharp_AkCallbackSerializer_Init();
    // 0x060004F1  slot 65535  RVA 0x02EA014C
    public static void CSharp_AkCallbackSerializer_Term();
    // 0x060004F2  slot 65535  RVA 0x02EA01BC
    public static System.IntPtr CSharp_AkCallbackSerializer_Lock();
    // 0x060004F3  slot 65535  RVA 0x02EA0230
    public static void CSharp_AkCallbackSerializer_Unlock();
    // 0x060004F4  slot 65535  RVA 0x02EA02A0
    public static void CSharp_AkCallbackSerializer_SetLocalOutput(uint jarg1);
    // 0x060004F5  slot 65535  RVA 0x02EA0320
    public static int CSharp_AkCallbackSerializer_AudioSourceChangeCallbackFunc(bool jarg1, System.IntPtr jarg2);
    // 0x060004F6  slot 65535  RVA 0x02EA03B0
    public static System.IntPtr CSharp_new_AkCallbackSerializer();
    // 0x060004F7  slot 65535  RVA 0x02EA0424
    public static void CSharp_delete_AkCallbackSerializer(System.IntPtr jarg1);
    // 0x060004F8  slot 65535  RVA 0x02EA04A4
    public static int CSharp_PostCode__SWIG_0(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);
    // 0x060004F9  slot 65535  RVA 0x02EA0564
    public static int CSharp_PostCode__SWIG_1(int jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);
    // 0x060004FA  slot 65535  RVA 0x02EA0614
    public static int CSharp_PostCode__SWIG_2(int jarg1, int jarg2, uint jarg3, ulong jarg4);
    // 0x060004FB  slot 65535  RVA 0x02EA06BC
    public static int CSharp_PostCode__SWIG_3(int jarg1, int jarg2, uint jarg3);
    // 0x060004FC  slot 65535  RVA 0x02EA0754
    public static int CSharp_PostCode__SWIG_4(int jarg1, int jarg2);
    // 0x060004FD  slot 65535  RVA 0x02EA07E4
    public static int CSharp_PostString__SWIG_0(string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5, bool jarg6);
    // 0x060004FE  slot 65535  RVA 0x02EA08BC
    public static int CSharp_PostString__SWIG_1(string jarg1, int jarg2, uint jarg3, ulong jarg4, uint jarg5);
    // 0x060004FF  slot 65535  RVA 0x02EA0984
    public static int CSharp_PostString__SWIG_2(string jarg1, int jarg2, uint jarg3, ulong jarg4);
    // 0x06000500  slot 65535  RVA 0x02EA0A44
    public static int CSharp_PostString__SWIG_3(string jarg1, int jarg2, uint jarg3);
    // 0x06000501  slot 65535  RVA 0x02EA0AF4
    public static int CSharp_PostString__SWIG_4(string jarg1, int jarg2);
    // 0x06000502  slot 65535  RVA 0x02EA0B9C
    public static int CSharp_GetTimeStamp();
    // 0x06000503  slot 65535  RVA 0x02EA0C10
    public static void CSharp_MonitorStreamMgrInit(System.IntPtr jarg1);
    // 0x06000504  slot 65535  RVA 0x02EA0C90
    public static void CSharp_MonitorStreamingDeviceInit(uint jarg1, System.IntPtr jarg2);
    // 0x06000505  slot 65535  RVA 0x02EA0D20
    public static void CSharp_MonitorStreamingDeviceDestroyed(uint jarg1);
    // 0x06000506  slot 65535  RVA 0x02EA0DA0
    public static void CSharp_MonitorStreamMgrTerm();
    // 0x06000507  slot 65535  RVA 0x02EA0E10
    public static uint CSharp_GetNumNonZeroBits(uint jarg1);
    // 0x06000508  slot 65535  RVA 0x02EA0E90
    public static uint CSharp_GetNextPowerOfTwo(uint jarg1);
    // 0x06000509  slot 65535  RVA 0x02EA0F10
    public static uint CSharp_ROTL32(uint jarg1, uint jarg2);
    // 0x0600050A  slot 65535  RVA 0x02EA0F9C
    public static ulong CSharp_ROTL64(ulong jarg1, ulong jarg2);
    // 0x0600050B  slot 65535  RVA 0x02EA1028
    public static void CSharp_AkGetDefaultHighPriorityThreadProperties(System.IntPtr jarg1);
    // 0x0600050C  slot 65535  RVA 0x02EA10A8
    public static uint CSharp_ResolveDialogueEvent__SWIG_0(uint jarg1, uint[] jarg2, uint jarg3, uint jarg4);
    // 0x0600050D  slot 65535  RVA 0x02EA1158
    public static uint CSharp_ResolveDialogueEvent__SWIG_1(uint jarg1, uint[] jarg2, uint jarg3);
    // 0x0600050E  slot 65535  RVA 0x02EA11F8
    public static int CSharp_GetDialogueEventCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, int jarg3);
    // 0x0600050F  slot 65535  RVA 0x02EA1290
    public static int CSharp_GetDialogueEventCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, float jarg3);
    // 0x06000510  slot 65535  RVA 0x02EA1328
    public static void CSharp_AkPositioningInfo_fCenterPct_set(System.IntPtr jarg1, float jarg2);
    // 0x06000511  slot 65535  RVA 0x02EA13B8
    public static float CSharp_AkPositioningInfo_fCenterPct_get(System.IntPtr jarg1);
    // 0x06000512  slot 65535  RVA 0x02EA1438
    public static void CSharp_AkPositioningInfo_pannerType_set(System.IntPtr jarg1, int jarg2);
    // 0x06000513  slot 65535  RVA 0x02EA14C8
    public static int CSharp_AkPositioningInfo_pannerType_get(System.IntPtr jarg1);
    // 0x06000514  slot 65535  RVA 0x02EA1548
    public static void CSharp_AkPositioningInfo_e3dPositioningType_set(System.IntPtr jarg1, int jarg2);
    // 0x06000515  slot 65535  RVA 0x02EA15D8
    public static int CSharp_AkPositioningInfo_e3dPositioningType_get(System.IntPtr jarg1);
    // 0x06000516  slot 65535  RVA 0x02EA1658
    public static void CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000517  slot 65535  RVA 0x02EA16E8
    public static bool CSharp_AkPositioningInfo_bHoldEmitterPosAndOrient_get(System.IntPtr jarg1);
    // 0x06000518  slot 65535  RVA 0x02EA1770
    public static void CSharp_AkPositioningInfo_e3DSpatializationMode_set(System.IntPtr jarg1, int jarg2);
    // 0x06000519  slot 65535  RVA 0x02EA1800
    public static int CSharp_AkPositioningInfo_e3DSpatializationMode_get(System.IntPtr jarg1);
    // 0x0600051A  slot 65535  RVA 0x02EA1880
    public static void CSharp_AkPositioningInfo_bEnableAttenuation_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600051B  slot 65535  RVA 0x02EA1910
    public static bool CSharp_AkPositioningInfo_bEnableAttenuation_get(System.IntPtr jarg1);
    // 0x0600051C  slot 65535  RVA 0x02EA1998
    public static void CSharp_AkPositioningInfo_bUseConeAttenuation_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600051D  slot 65535  RVA 0x02EA1A28
    public static bool CSharp_AkPositioningInfo_bUseConeAttenuation_get(System.IntPtr jarg1);
    // 0x0600051E  slot 65535  RVA 0x02EA1AB0
    public static void CSharp_AkPositioningInfo_fInnerAngle_set(System.IntPtr jarg1, float jarg2);
    // 0x0600051F  slot 65535  RVA 0x02EA1B40
    public static float CSharp_AkPositioningInfo_fInnerAngle_get(System.IntPtr jarg1);
    // 0x06000520  slot 65535  RVA 0x02EA1BC0
    public static void CSharp_AkPositioningInfo_fOuterAngle_set(System.IntPtr jarg1, float jarg2);
    // 0x06000521  slot 65535  RVA 0x02EA1C50
    public static float CSharp_AkPositioningInfo_fOuterAngle_get(System.IntPtr jarg1);
    // 0x06000522  slot 65535  RVA 0x02EA1CD0
    public static void CSharp_AkPositioningInfo_fConeMaxAttenuation_set(System.IntPtr jarg1, float jarg2);
    // 0x06000523  slot 65535  RVA 0x02EA1D60
    public static float CSharp_AkPositioningInfo_fConeMaxAttenuation_get(System.IntPtr jarg1);
    // 0x06000524  slot 65535  RVA 0x02EA1DE0
    public static void CSharp_AkPositioningInfo_LPFCone_set(System.IntPtr jarg1, float jarg2);
    // 0x06000525  slot 65535  RVA 0x02EA1E70
    public static float CSharp_AkPositioningInfo_LPFCone_get(System.IntPtr jarg1);
    // 0x06000526  slot 65535  RVA 0x02EA1EF0
    public static void CSharp_AkPositioningInfo_HPFCone_set(System.IntPtr jarg1, float jarg2);
    // 0x06000527  slot 65535  RVA 0x02EA1F80
    public static float CSharp_AkPositioningInfo_HPFCone_get(System.IntPtr jarg1);
    // 0x06000528  slot 65535  RVA 0x02EA2000
    public static void CSharp_AkPositioningInfo_fMaxDistance_set(System.IntPtr jarg1, float jarg2);
    // 0x06000529  slot 65535  RVA 0x02EA2090
    public static float CSharp_AkPositioningInfo_fMaxDistance_get(System.IntPtr jarg1);
    // 0x0600052A  slot 65535  RVA 0x02EA2110
    public static void CSharp_AkPositioningInfo_fVolDryAtMaxDist_set(System.IntPtr jarg1, float jarg2);
    // 0x0600052B  slot 65535  RVA 0x02EA21A0
    public static float CSharp_AkPositioningInfo_fVolDryAtMaxDist_get(System.IntPtr jarg1);
    // 0x0600052C  slot 65535  RVA 0x02EA2220
    public static void CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_set(System.IntPtr jarg1, float jarg2);
    // 0x0600052D  slot 65535  RVA 0x02EA22B0
    public static float CSharp_AkPositioningInfo_fVolAuxGameDefAtMaxDist_get(System.IntPtr jarg1);
    // 0x0600052E  slot 65535  RVA 0x02EA2330
    public static void CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_set(System.IntPtr jarg1, float jarg2);
    // 0x0600052F  slot 65535  RVA 0x02EA23C0
    public static float CSharp_AkPositioningInfo_fVolAuxUserDefAtMaxDist_get(System.IntPtr jarg1);
    // 0x06000530  slot 65535  RVA 0x02EA2440
    public static void CSharp_AkPositioningInfo_LPFValueAtMaxDist_set(System.IntPtr jarg1, float jarg2);
    // 0x06000531  slot 65535  RVA 0x02EA24D0
    public static float CSharp_AkPositioningInfo_LPFValueAtMaxDist_get(System.IntPtr jarg1);
    // 0x06000532  slot 65535  RVA 0x02EA2550
    public static void CSharp_AkPositioningInfo_HPFValueAtMaxDist_set(System.IntPtr jarg1, float jarg2);
    // 0x06000533  slot 65535  RVA 0x02EA25E0
    public static float CSharp_AkPositioningInfo_HPFValueAtMaxDist_get(System.IntPtr jarg1);
    // 0x06000534  slot 65535  RVA 0x02EA2660
    public static System.IntPtr CSharp_new_AkPositioningInfo();
    // 0x06000535  slot 65535  RVA 0x02EA26D4
    public static void CSharp_delete_AkPositioningInfo(System.IntPtr jarg1);
    // 0x06000536  slot 65535  RVA 0x02EA2754
    public static void CSharp_AkObjectInfo_objID_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000537  slot 65535  RVA 0x02EA27E4
    public static uint CSharp_AkObjectInfo_objID_get(System.IntPtr jarg1);
    // 0x06000538  slot 65535  RVA 0x02EA2864
    public static void CSharp_AkObjectInfo_parentID_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000539  slot 65535  RVA 0x02EA28F4
    public static uint CSharp_AkObjectInfo_parentID_get(System.IntPtr jarg1);
    // 0x0600053A  slot 65535  RVA 0x02EA2974
    public static void CSharp_AkObjectInfo_iDepth_set(System.IntPtr jarg1, int jarg2);
    // 0x0600053B  slot 65535  RVA 0x02EA2A04
    public static int CSharp_AkObjectInfo_iDepth_get(System.IntPtr jarg1);
    // 0x0600053C  slot 65535  RVA 0x02EA2A84
    public static void CSharp_AkObjectInfo_Clear(System.IntPtr jarg1);
    // 0x0600053D  slot 65535  RVA 0x02EA2B04
    public static int CSharp_AkObjectInfo_GetSizeOf();
    // 0x0600053E  slot 65535  RVA 0x02EA2B78
    public static void CSharp_AkObjectInfo_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600053F  slot 65535  RVA 0x02EA2C08
    public static System.IntPtr CSharp_new_AkObjectInfo();
    // 0x06000540  slot 65535  RVA 0x02EA2C7C
    public static void CSharp_delete_AkObjectInfo(System.IntPtr jarg1);
    // 0x06000541  slot 65535  RVA 0x02EA2CFC
    public static int CSharp_GetPosition(ulong jarg1, System.IntPtr jarg2);
    // 0x06000542  slot 65535  RVA 0x02EA2D8C
    public static int CSharp_GetListenerPosition(ulong jarg1, System.IntPtr jarg2);
    // 0x06000543  slot 65535  RVA 0x02EA2E1C
    public static int CSharp_GetRTPCValue__SWIG_0(uint jarg1, ulong jarg2, uint jarg3, float jarg4, int jarg5);
    // 0x06000544  slot 65535  RVA 0x02EA2ECC
    public static int CSharp_GetRTPCValue__SWIG_1(string jarg1, ulong jarg2, uint jarg3, float jarg4, int jarg5);
    // 0x06000545  slot 65535  RVA 0x02EA2F94
    public static int CSharp_GetSwitch__SWIG_0(uint jarg1, ulong jarg2, uint jarg3);
    // 0x06000546  slot 65535  RVA 0x02EA302C
    public static int CSharp_GetSwitch__SWIG_1(string jarg1, ulong jarg2, uint jarg3);
    // 0x06000547  slot 65535  RVA 0x02EA30D8
    public static int CSharp_GetState__SWIG_0(uint jarg1, uint jarg2);
    // 0x06000548  slot 65535  RVA 0x02EA3168
    public static int CSharp_GetState__SWIG_1(string jarg1, uint jarg2);
    // 0x06000549  slot 65535  RVA 0x02EA3210
    public static int CSharp_GetGameObjectAuxSendValues(ulong jarg1, System.IntPtr jarg2, uint jarg3);
    // 0x0600054A  slot 65535  RVA 0x02EA32A8
    public static int CSharp_GetGameObjectDryLevelValue(ulong jarg1, ulong jarg2, float jarg3);
    // 0x0600054B  slot 65535  RVA 0x02EA3340
    public static int CSharp_GetObjectObstructionAndOcclusion(ulong jarg1, ulong jarg2, float jarg3, float jarg4);
    // 0x0600054C  slot 65535  RVA 0x02EA33E8
    public static int CSharp_QueryAudioObjectIDs__SWIG_0(uint jarg1, uint jarg2, System.IntPtr jarg3);
    // 0x0600054D  slot 65535  RVA 0x02EA3480
    public static int CSharp_QueryAudioObjectIDs__SWIG_1(string jarg1, uint jarg2, System.IntPtr jarg3);
    // 0x0600054E  slot 65535  RVA 0x02EA3530
    public static int CSharp_GetPositioningInfo(uint jarg1, System.IntPtr jarg2);
    // 0x0600054F  slot 65535  RVA 0x02EA35C0
    public static bool CSharp_GetIsGameObjectActive(ulong jarg1);
    // 0x06000550  slot 65535  RVA 0x02EA3648
    public static float CSharp_GetMaxRadius(ulong jarg1);
    // 0x06000551  slot 65535  RVA 0x02EA36C8
    public static uint CSharp_GetEventIDFromPlayingID(uint jarg1);
    // 0x06000552  slot 65535  RVA 0x02EA3748
    public static ulong CSharp_GetGameObjectFromPlayingID(uint jarg1);
    // 0x06000553  slot 65535  RVA 0x02EA37C8
    public static int CSharp_GetPlayingIDsFromGameObject(ulong jarg1, uint jarg2, uint[] jarg3);
    // 0x06000554  slot 65535  RVA 0x02EA38F0
    public static int CSharp_GetCustomPropertyValue__SWIG_0(uint jarg1, uint jarg2, int jarg3);
    // 0x06000555  slot 65535  RVA 0x02EA3988
    public static int CSharp_GetCustomPropertyValue__SWIG_1(uint jarg1, uint jarg2, float jarg3);
    // 0x06000556  slot 65535  RVA 0x02EA3A20
    public static void CSharp_AK_SPEAKER_SETUP_FIX_LEFT_TO_CENTER(uint jarg1);
    // 0x06000557  slot 65535  RVA 0x02EA3AA0
    public static void CSharp_AK_SPEAKER_SETUP_FIX_REAR_TO_SIDE(uint jarg1);
    // 0x06000558  slot 65535  RVA 0x02EA3B20
    public static void CSharp_AK_SPEAKER_SETUP_CONVERT_TO_SUPPORTED(uint jarg1);
    // 0x06000559  slot 65535  RVA 0x02EA3BA0
    public static byte CSharp_ChannelMaskToNumChannels(uint jarg1);
    // 0x0600055A  slot 65535  RVA 0x02EA3C20
    public static uint CSharp_ChannelMaskFromNumChannels(uint jarg1);
    // 0x0600055B  slot 65535  RVA 0x02EA3CA0
    public static byte CSharp_ChannelBitToIndex(uint jarg1, uint jarg2);
    // 0x0600055C  slot 65535  RVA 0x02EA3D30
    public static bool CSharp_HasSurroundChannels(uint jarg1);
    // 0x0600055D  slot 65535  RVA 0x02EA3DB8
    public static bool CSharp_HasStrictlyOnePairOfSurroundChannels(uint jarg1);
    // 0x0600055E  slot 65535  RVA 0x02EA3E40
    public static bool CSharp_HasSideAndRearChannels(uint jarg1);
    // 0x0600055F  slot 65535  RVA 0x02EA3EC8
    public static bool CSharp_HasHeightChannels(uint jarg1);
    // 0x06000560  slot 65535  RVA 0x02EA3F50
    public static uint CSharp_BackToSideChannels(uint jarg1);
    // 0x06000561  slot 65535  RVA 0x02EA3FD0
    public static uint CSharp_StdChannelIndexToDisplayIndex(int jarg1, uint jarg2, uint jarg3);
    // 0x06000562  slot 65535  RVA 0x02EA4068
    public static void CSharp_AkChannelConfig_uNumChannels_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000563  slot 65535  RVA 0x02EA40F8
    public static uint CSharp_AkChannelConfig_uNumChannels_get(System.IntPtr jarg1);
    // 0x06000564  slot 65535  RVA 0x02EA4178
    public static void CSharp_AkChannelConfig_eConfigType_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000565  slot 65535  RVA 0x02EA4208
    public static uint CSharp_AkChannelConfig_eConfigType_get(System.IntPtr jarg1);
    // 0x06000566  slot 65535  RVA 0x02EA4288
    public static void CSharp_AkChannelConfig_uChannelMask_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000567  slot 65535  RVA 0x02EA4318
    public static uint CSharp_AkChannelConfig_uChannelMask_get(System.IntPtr jarg1);
    // 0x06000568  slot 65535  RVA 0x02EA4398
    public static System.IntPtr CSharp_AkChannelConfig_Standard(uint jarg1);
    // 0x06000569  slot 65535  RVA 0x02EA4418
    public static System.IntPtr CSharp_AkChannelConfig_Anonymous(uint jarg1);
    // 0x0600056A  slot 65535  RVA 0x02EA4498
    public static System.IntPtr CSharp_AkChannelConfig_Ambisonic(uint jarg1);
    // 0x0600056B  slot 65535  RVA 0x02EA4518
    public static System.IntPtr CSharp_AkChannelConfig_Object();
    // 0x0600056C  slot 65535  RVA 0x02EA458C
    public static System.IntPtr CSharp_new_AkChannelConfig__SWIG_0();
    // 0x0600056D  slot 65535  RVA 0x02EA4600
    public static System.IntPtr CSharp_new_AkChannelConfig__SWIG_1(uint jarg1, uint jarg2);
    // 0x0600056E  slot 65535  RVA 0x02EA4690
    public static void CSharp_AkChannelConfig_Clear(System.IntPtr jarg1);
    // 0x0600056F  slot 65535  RVA 0x02EA4710
    public static void CSharp_AkChannelConfig_SetStandard(System.IntPtr jarg1, uint jarg2);
    // 0x06000570  slot 65535  RVA 0x02EA47A0
    public static void CSharp_AkChannelConfig_SetStandardOrAnonymous(System.IntPtr jarg1, uint jarg2, uint jarg3);
    // 0x06000571  slot 65535  RVA 0x02EA4838
    public static void CSharp_AkChannelConfig_SetAnonymous(System.IntPtr jarg1, uint jarg2);
    // 0x06000572  slot 65535  RVA 0x02EA48C8
    public static void CSharp_AkChannelConfig_SetAmbisonic(System.IntPtr jarg1, uint jarg2);
    // 0x06000573  slot 65535  RVA 0x02EA4958
    public static void CSharp_AkChannelConfig_SetObject(System.IntPtr jarg1);
    // 0x06000574  slot 65535  RVA 0x02EA49D8
    public static void CSharp_AkChannelConfig_SetSameAsMainMix(System.IntPtr jarg1);
    // 0x06000575  slot 65535  RVA 0x02EA4A58
    public static void CSharp_AkChannelConfig_SetSameAsPassthrough(System.IntPtr jarg1);
    // 0x06000576  slot 65535  RVA 0x02EA4AD8
    public static bool CSharp_AkChannelConfig_IsValid(System.IntPtr jarg1);
    // 0x06000577  slot 65535  RVA 0x02EA4B60
    public static uint CSharp_AkChannelConfig_Serialize(System.IntPtr jarg1);
    // 0x06000578  slot 65535  RVA 0x02EA4BE0
    public static void CSharp_AkChannelConfig_Deserialize(System.IntPtr jarg1, uint jarg2);
    // 0x06000579  slot 65535  RVA 0x02EA4C70
    public static System.IntPtr CSharp_AkChannelConfig_RemoveLFE(System.IntPtr jarg1);
    // 0x0600057A  slot 65535  RVA 0x02EA4CF0
    public static System.IntPtr CSharp_AkChannelConfig_RemoveCenter(System.IntPtr jarg1);
    // 0x0600057B  slot 65535  RVA 0x02EA4D70
    public static void CSharp_delete_AkChannelConfig(System.IntPtr jarg1);
    // 0x0600057C  slot 65535  RVA 0x02EA4DF0
    public static System.IntPtr CSharp_new_AkImageSourceParams__SWIG_0();
    // 0x0600057D  slot 65535  RVA 0x02EA4E64
    public static System.IntPtr CSharp_new_AkImageSourceParams__SWIG_1(UnityEngine.Vector3 jarg1, float jarg2, float jarg3);
    // 0x0600057E  slot 65535  RVA 0x02EA4F1C
    public static void CSharp_AkImageSourceParams_sourcePosition_set(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x0600057F  slot 65535  RVA 0x02EA4FC4
    public static UnityEngine.Vector3 CSharp_AkImageSourceParams_sourcePosition_get(System.IntPtr jarg1);
    // 0x06000580  slot 65535  RVA 0x02EA5044
    public static void CSharp_AkImageSourceParams_fDistanceScalingFactor_set(System.IntPtr jarg1, float jarg2);
    // 0x06000581  slot 65535  RVA 0x02EA50D4
    public static float CSharp_AkImageSourceParams_fDistanceScalingFactor_get(System.IntPtr jarg1);
    // 0x06000582  slot 65535  RVA 0x02EA5154
    public static void CSharp_AkImageSourceParams_fLevel_set(System.IntPtr jarg1, float jarg2);
    // 0x06000583  slot 65535  RVA 0x02EA51E4
    public static float CSharp_AkImageSourceParams_fLevel_get(System.IntPtr jarg1);
    // 0x06000584  slot 65535  RVA 0x02EA5264
    public static void CSharp_AkImageSourceParams_fDiffraction_set(System.IntPtr jarg1, float jarg2);
    // 0x06000585  slot 65535  RVA 0x02EA52F4
    public static float CSharp_AkImageSourceParams_fDiffraction_get(System.IntPtr jarg1);
    // 0x06000586  slot 65535  RVA 0x02EA5374
    public static void CSharp_AkImageSourceParams_uDiffractionEmitterSide_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000587  slot 65535  RVA 0x02EA5404
    public static byte CSharp_AkImageSourceParams_uDiffractionEmitterSide_get(System.IntPtr jarg1);
    // 0x06000588  slot 65535  RVA 0x02EA5484
    public static void CSharp_AkImageSourceParams_uDiffractionListenerSide_set(System.IntPtr jarg1, byte jarg2);
    // 0x06000589  slot 65535  RVA 0x02EA5514
    public static byte CSharp_AkImageSourceParams_uDiffractionListenerSide_get(System.IntPtr jarg1);
    // 0x0600058A  slot 65535  RVA 0x02EA5594
    public static void CSharp_delete_AkImageSourceParams(System.IntPtr jarg1);
    // 0x0600058B  slot 65535  RVA 0x02EA5614
    public static float CSharp_kDefaultMaxPathLength_get();
    // 0x0600058C  slot 65535  RVA 0x02EA5684
    public static uint CSharp_kDefaultDiffractionMaxEdges_get();
    // 0x0600058D  slot 65535  RVA 0x02EA56F8
    public static uint CSharp_kDefaultDiffractionMaxPaths_get();
    // 0x0600058E  slot 65535  RVA 0x02EA576C
    public static float CSharp_kMaxDiffraction_get();
    // 0x0600058F  slot 65535  RVA 0x02EA57DC
    public static uint CSharp_kDiffractionMaxEdges_get();
    // 0x06000590  slot 65535  RVA 0x02EA5850
    public static uint CSharp_kDiffractionMaxPaths_get();
    // 0x06000591  slot 65535  RVA 0x02EA58C4
    public static uint CSharp_kPortalToPortalDiffractionMaxPaths_get();
    // 0x06000592  slot 65535  RVA 0x02EA5938
    public static System.IntPtr CSharp_new_AkSpatialAudioInitSettings();
    // 0x06000593  slot 65535  RVA 0x02EA59AC
    public static void CSharp_AkSpatialAudioInitSettings_uMaxSoundPropagationDepth_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000594  slot 65535  RVA 0x02EA5A3C
    public static uint CSharp_AkSpatialAudioInitSettings_uMaxSoundPropagationDepth_get(System.IntPtr jarg1);
    // 0x06000595  slot 65535  RVA 0x02EA5ABC
    public static void CSharp_AkSpatialAudioInitSettings_fMovementThreshold_set(System.IntPtr jarg1, float jarg2);
    // 0x06000596  slot 65535  RVA 0x02EA5B4C
    public static float CSharp_AkSpatialAudioInitSettings_fMovementThreshold_get(System.IntPtr jarg1);
    // 0x06000597  slot 65535  RVA 0x02EA5BCC
    public static void CSharp_AkSpatialAudioInitSettings_uNumberOfPrimaryRays_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000598  slot 65535  RVA 0x02EA5C5C
    public static uint CSharp_AkSpatialAudioInitSettings_uNumberOfPrimaryRays_get(System.IntPtr jarg1);
    // 0x06000599  slot 65535  RVA 0x02EA5CDC
    public static void CSharp_AkSpatialAudioInitSettings_uMaxReflectionOrder_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600059A  slot 65535  RVA 0x02EA5D6C
    public static uint CSharp_AkSpatialAudioInitSettings_uMaxReflectionOrder_get(System.IntPtr jarg1);
    // 0x0600059B  slot 65535  RVA 0x02EA5DEC
    public static void CSharp_AkSpatialAudioInitSettings_fMaxPathLength_set(System.IntPtr jarg1, float jarg2);
    // 0x0600059C  slot 65535  RVA 0x02EA5E7C
    public static float CSharp_AkSpatialAudioInitSettings_fMaxPathLength_get(System.IntPtr jarg1);
    // 0x0600059D  slot 65535  RVA 0x02EA5EFC
    public static void CSharp_AkSpatialAudioInitSettings_fCPULimitPercentage_set(System.IntPtr jarg1, float jarg2);
    // 0x0600059E  slot 65535  RVA 0x02EA5F8C
    public static float CSharp_AkSpatialAudioInitSettings_fCPULimitPercentage_get(System.IntPtr jarg1);
    // 0x0600059F  slot 65535  RVA 0x02EA600C
    public static void CSharp_AkSpatialAudioInitSettings_bEnableDiffractionOnReflection_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005A0  slot 65535  RVA 0x02EA609C
    public static bool CSharp_AkSpatialAudioInitSettings_bEnableDiffractionOnReflection_get(System.IntPtr jarg1);
    // 0x060005A1  slot 65535  RVA 0x02EA6124
    public static void CSharp_AkSpatialAudioInitSettings_bEnableGeometricDiffractionAndTransmission_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005A2  slot 65535  RVA 0x02EA61B4
    public static bool CSharp_AkSpatialAudioInitSettings_bEnableGeometricDiffractionAndTransmission_get(System.IntPtr jarg1);
    // 0x060005A3  slot 65535  RVA 0x02EA623C
    public static void CSharp_AkSpatialAudioInitSettings_bCalcEmitterVirtualPosition_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005A4  slot 65535  RVA 0x02EA62CC
    public static bool CSharp_AkSpatialAudioInitSettings_bCalcEmitterVirtualPosition_get(System.IntPtr jarg1);
    // 0x060005A5  slot 65535  RVA 0x02EA6354
    public static void CSharp_AkSpatialAudioInitSettings_bUseObstruction_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005A6  slot 65535  RVA 0x02EA63E4
    public static bool CSharp_AkSpatialAudioInitSettings_bUseObstruction_get(System.IntPtr jarg1);
    // 0x060005A7  slot 65535  RVA 0x02EA646C
    public static void CSharp_AkSpatialAudioInitSettings_bUseOcclusion_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005A8  slot 65535  RVA 0x02EA64FC
    public static bool CSharp_AkSpatialAudioInitSettings_bUseOcclusion_get(System.IntPtr jarg1);
    // 0x060005A9  slot 65535  RVA 0x02EA6584
    public static void CSharp_delete_AkSpatialAudioInitSettings(System.IntPtr jarg1);
    // 0x060005AA  slot 65535  RVA 0x02EA6604
    public static System.IntPtr CSharp_new_AkImageSourceSettings__SWIG_0();
    // 0x060005AB  slot 65535  RVA 0x02EA6678
    public static System.IntPtr CSharp_new_AkImageSourceSettings__SWIG_1(UnityEngine.Vector3 jarg1, float jarg2, float jarg3);
    // 0x060005AC  slot 65535  RVA 0x02EA6730
    public static void CSharp_delete_AkImageSourceSettings(System.IntPtr jarg1);
    // 0x060005AD  slot 65535  RVA 0x02EA67B0
    public static void CSharp_AkImageSourceSettings_SetOneTexture(System.IntPtr jarg1, uint jarg2);
    // 0x060005AE  slot 65535  RVA 0x02EA6840
    public static void CSharp_AkImageSourceSettings_SetName(System.IntPtr jarg1, string jarg2);
    // 0x060005AF  slot 65535  RVA 0x02EA68E4
    public static void CSharp_AkImageSourceSettings_params__set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005B0  slot 65535  RVA 0x02EA6974
    public static System.IntPtr CSharp_AkImageSourceSettings_params__get(System.IntPtr jarg1);
    // 0x060005B1  slot 65535  RVA 0x02EA69F4
    public static System.IntPtr CSharp_new_AkExtent__SWIG_0();
    // 0x060005B2  slot 65535  RVA 0x02EA6A68
    public static System.IntPtr CSharp_new_AkExtent__SWIG_1(float jarg1, float jarg2, float jarg3);
    // 0x060005B3  slot 65535  RVA 0x02EA6B08
    public static void CSharp_AkExtent_halfWidth_set(System.IntPtr jarg1, float jarg2);
    // 0x060005B4  slot 65535  RVA 0x02EA6B98
    public static float CSharp_AkExtent_halfWidth_get(System.IntPtr jarg1);
    // 0x060005B5  slot 65535  RVA 0x02EA6C18
    public static void CSharp_AkExtent_halfHeight_set(System.IntPtr jarg1, float jarg2);
    // 0x060005B6  slot 65535  RVA 0x02EA6CA8
    public static float CSharp_AkExtent_halfHeight_get(System.IntPtr jarg1);
    // 0x060005B7  slot 65535  RVA 0x02EA6D28
    public static void CSharp_AkExtent_halfDepth_set(System.IntPtr jarg1, float jarg2);
    // 0x060005B8  slot 65535  RVA 0x02EA6DB8
    public static float CSharp_AkExtent_halfDepth_get(System.IntPtr jarg1);
    // 0x060005B9  slot 65535  RVA 0x02EA6E38
    public static void CSharp_delete_AkExtent(System.IntPtr jarg1);
    // 0x060005BA  slot 65535  RVA 0x02EA6EB8
    public static System.IntPtr CSharp_new_AkTriangle__SWIG_0();
    // 0x060005BB  slot 65535  RVA 0x02EA6F2C
    public static System.IntPtr CSharp_new_AkTriangle__SWIG_1(ushort jarg1, ushort jarg2, ushort jarg3, ushort jarg4);
    // 0x060005BC  slot 65535  RVA 0x02EA6FD4
    public static void CSharp_AkTriangle_point0_set(System.IntPtr jarg1, ushort jarg2);
    // 0x060005BD  slot 65535  RVA 0x02EA7064
    public static ushort CSharp_AkTriangle_point0_get(System.IntPtr jarg1);
    // 0x060005BE  slot 65535  RVA 0x02EA70E4
    public static void CSharp_AkTriangle_point1_set(System.IntPtr jarg1, ushort jarg2);
    // 0x060005BF  slot 65535  RVA 0x02EA7174
    public static ushort CSharp_AkTriangle_point1_get(System.IntPtr jarg1);
    // 0x060005C0  slot 65535  RVA 0x02EA71F4
    public static void CSharp_AkTriangle_point2_set(System.IntPtr jarg1, ushort jarg2);
    // 0x060005C1  slot 65535  RVA 0x02EA7284
    public static ushort CSharp_AkTriangle_point2_get(System.IntPtr jarg1);
    // 0x060005C2  slot 65535  RVA 0x02EA7304
    public static void CSharp_AkTriangle_surface_set(System.IntPtr jarg1, ushort jarg2);
    // 0x060005C3  slot 65535  RVA 0x02EA7394
    public static ushort CSharp_AkTriangle_surface_get(System.IntPtr jarg1);
    // 0x060005C4  slot 65535  RVA 0x02EA7414
    public static void CSharp_AkTriangle_Clear(System.IntPtr jarg1);
    // 0x060005C5  slot 65535  RVA 0x02EA7494
    public static int CSharp_AkTriangle_GetSizeOf();
    // 0x060005C6  slot 65535  RVA 0x02EA7508
    public static void CSharp_AkTriangle_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005C7  slot 65535  RVA 0x02EA7598
    public static void CSharp_delete_AkTriangle(System.IntPtr jarg1);
    // 0x060005C8  slot 65535  RVA 0x02EA7618
    public static System.IntPtr CSharp_new_AkAcousticSurface();
    // 0x060005C9  slot 65535  RVA 0x02EA768C
    public static void CSharp_AkAcousticSurface_textureID_set(System.IntPtr jarg1, uint jarg2);
    // 0x060005CA  slot 65535  RVA 0x02EA771C
    public static uint CSharp_AkAcousticSurface_textureID_get(System.IntPtr jarg1);
    // 0x060005CB  slot 65535  RVA 0x02EA779C
    public static void CSharp_AkAcousticSurface_transmissionLoss_set(System.IntPtr jarg1, float jarg2);
    // 0x060005CC  slot 65535  RVA 0x02EA782C
    public static float CSharp_AkAcousticSurface_transmissionLoss_get(System.IntPtr jarg1);
    // 0x060005CD  slot 65535  RVA 0x02EA78AC
    public static void CSharp_AkAcousticSurface_strName_set(System.IntPtr jarg1, string jarg2);
    // 0x060005CE  slot 65535  RVA 0x02EA7950
    public static System.IntPtr CSharp_AkAcousticSurface_strName_get(System.IntPtr jarg1);
    // 0x060005CF  slot 65535  RVA 0x02EA79D0
    public static void CSharp_AkAcousticSurface_Clear(System.IntPtr jarg1);
    // 0x060005D0  slot 65535  RVA 0x02EA7A50
    public static void CSharp_AkAcousticSurface_DeleteName(System.IntPtr jarg1);
    // 0x060005D1  slot 65535  RVA 0x02EA7AD0
    public static int CSharp_AkAcousticSurface_GetSizeOf();
    // 0x060005D2  slot 65535  RVA 0x02EA7B44
    public static void CSharp_AkAcousticSurface_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005D3  slot 65535  RVA 0x02EA7BD4
    public static void CSharp_delete_AkAcousticSurface(System.IntPtr jarg1);
    // 0x060005D4  slot 65535  RVA 0x02EA7C54
    public static void CSharp_AkReflectionPathInfo_imageSource_set(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x060005D5  slot 65535  RVA 0x02EA7CFC
    public static UnityEngine.Vector3 CSharp_AkReflectionPathInfo_imageSource_get(System.IntPtr jarg1);
    // 0x060005D6  slot 65535  RVA 0x02EA7D7C
    public static void CSharp_AkReflectionPathInfo_numPathPoints_set(System.IntPtr jarg1, uint jarg2);
    // 0x060005D7  slot 65535  RVA 0x02EA7E0C
    public static uint CSharp_AkReflectionPathInfo_numPathPoints_get(System.IntPtr jarg1);
    // 0x060005D8  slot 65535  RVA 0x02EA7E8C
    public static void CSharp_AkReflectionPathInfo_numReflections_set(System.IntPtr jarg1, uint jarg2);
    // 0x060005D9  slot 65535  RVA 0x02EA7F1C
    public static uint CSharp_AkReflectionPathInfo_numReflections_get(System.IntPtr jarg1);
    // 0x060005DA  slot 65535  RVA 0x02EA7F9C
    public static void CSharp_AkReflectionPathInfo_level_set(System.IntPtr jarg1, float jarg2);
    // 0x060005DB  slot 65535  RVA 0x02EA802C
    public static float CSharp_AkReflectionPathInfo_level_get(System.IntPtr jarg1);
    // 0x060005DC  slot 65535  RVA 0x02EA80AC
    public static void CSharp_AkReflectionPathInfo_isOccluded_set(System.IntPtr jarg1, bool jarg2);
    // 0x060005DD  slot 65535  RVA 0x02EA813C
    public static bool CSharp_AkReflectionPathInfo_isOccluded_get(System.IntPtr jarg1);
    // 0x060005DE  slot 65535  RVA 0x02EA81C4
    public static int CSharp_AkReflectionPathInfo_GetSizeOf();
    // 0x060005DF  slot 65535  RVA 0x02EA8238
    public static UnityEngine.Vector3 CSharp_AkReflectionPathInfo_GetPathPoint(System.IntPtr jarg1, uint jarg2);
    // 0x060005E0  slot 65535  RVA 0x02EA82C8
    public static System.IntPtr CSharp_AkReflectionPathInfo_GetAcousticSurface(System.IntPtr jarg1, uint jarg2);
    // 0x060005E1  slot 65535  RVA 0x02EA8358
    public static float CSharp_AkReflectionPathInfo_GetDiffraction(System.IntPtr jarg1, uint jarg2);
    // 0x060005E2  slot 65535  RVA 0x02EA83E8
    public static void CSharp_AkReflectionPathInfo_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005E3  slot 65535  RVA 0x02EA8478
    public static System.IntPtr CSharp_new_AkReflectionPathInfo();
    // 0x060005E4  slot 65535  RVA 0x02EA84EC
    public static void CSharp_delete_AkReflectionPathInfo(System.IntPtr jarg1);
    // 0x060005E5  slot 65535  RVA 0x02EA856C
    public static void CSharp_AkDiffractionPathInfo_emitterPos_set(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x060005E6  slot 65535  RVA 0x02EA8614
    public static UnityEngine.Vector3 CSharp_AkDiffractionPathInfo_emitterPos_get(System.IntPtr jarg1);
    // 0x060005E7  slot 65535  RVA 0x02EA8694
    public static void CSharp_AkDiffractionPathInfo_virtualPos_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005E8  slot 65535  RVA 0x02EA8724
    public static System.IntPtr CSharp_AkDiffractionPathInfo_virtualPos_get(System.IntPtr jarg1);
    // 0x060005E9  slot 65535  RVA 0x02EA87A4
    public static void CSharp_AkDiffractionPathInfo_nodeCount_set(System.IntPtr jarg1, uint jarg2);
    // 0x060005EA  slot 65535  RVA 0x02EA8834
    public static uint CSharp_AkDiffractionPathInfo_nodeCount_get(System.IntPtr jarg1);
    // 0x060005EB  slot 65535  RVA 0x02EA88B4
    public static void CSharp_AkDiffractionPathInfo_diffraction_set(System.IntPtr jarg1, float jarg2);
    // 0x060005EC  slot 65535  RVA 0x02EA8944
    public static float CSharp_AkDiffractionPathInfo_diffraction_get(System.IntPtr jarg1);
    // 0x060005ED  slot 65535  RVA 0x02EA89C4
    public static void CSharp_AkDiffractionPathInfo_transmissionLoss_set(System.IntPtr jarg1, float jarg2);
    // 0x060005EE  slot 65535  RVA 0x02EA8A54
    public static float CSharp_AkDiffractionPathInfo_transmissionLoss_get(System.IntPtr jarg1);
    // 0x060005EF  slot 65535  RVA 0x02EA8AD4
    public static void CSharp_AkDiffractionPathInfo_totLength_set(System.IntPtr jarg1, float jarg2);
    // 0x060005F0  slot 65535  RVA 0x02EA8B64
    public static float CSharp_AkDiffractionPathInfo_totLength_get(System.IntPtr jarg1);
    // 0x060005F1  slot 65535  RVA 0x02EA8BE4
    public static void CSharp_AkDiffractionPathInfo_obstructionValue_set(System.IntPtr jarg1, float jarg2);
    // 0x060005F2  slot 65535  RVA 0x02EA8C74
    public static float CSharp_AkDiffractionPathInfo_obstructionValue_get(System.IntPtr jarg1);
    // 0x060005F3  slot 65535  RVA 0x02EA8CF4
    public static int CSharp_AkDiffractionPathInfo_GetSizeOf();
    // 0x060005F4  slot 65535  RVA 0x02EA8D68
    public static UnityEngine.Vector3 CSharp_AkDiffractionPathInfo_GetNodes(System.IntPtr jarg1, uint jarg2);
    // 0x060005F5  slot 65535  RVA 0x02EA8DF8
    public static float CSharp_AkDiffractionPathInfo_GetAngles(System.IntPtr jarg1, uint jarg2);
    // 0x060005F6  slot 65535  RVA 0x02EA8E88
    public static ulong CSharp_AkDiffractionPathInfo_GetPortals(System.IntPtr jarg1, uint jarg2);
    // 0x060005F7  slot 65535  RVA 0x02EA8F18
    public static ulong CSharp_AkDiffractionPathInfo_GetRooms(System.IntPtr jarg1, uint jarg2);
    // 0x060005F8  slot 65535  RVA 0x02EA8FA8
    public static void CSharp_AkDiffractionPathInfo_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x060005F9  slot 65535  RVA 0x02EA9038
    public static System.IntPtr CSharp_new_AkDiffractionPathInfo();
    // 0x060005FA  slot 65535  RVA 0x02EA90AC
    public static void CSharp_delete_AkDiffractionPathInfo(System.IntPtr jarg1);
    // 0x060005FB  slot 65535  RVA 0x02EA912C
    public static System.IntPtr CSharp_new_AkRoomParams__SWIG_0();
    // 0x060005FC  slot 65535  RVA 0x02EA91A0
    public static System.IntPtr CSharp_new_AkRoomParams__SWIG_1(System.IntPtr jarg1);
    // 0x060005FD  slot 65535  RVA 0x02EA9220
    public static void CSharp_AkRoomParams_Front_set(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x060005FE  slot 65535  RVA 0x02EA92C8
    public static UnityEngine.Vector3 CSharp_AkRoomParams_Front_get(System.IntPtr jarg1);
    // 0x060005FF  slot 65535  RVA 0x02EA9348
    public static void CSharp_AkRoomParams_Up_set(System.IntPtr jarg1, UnityEngine.Vector3 jarg2);
    // 0x06000600  slot 65535  RVA 0x02EA93F0
    public static UnityEngine.Vector3 CSharp_AkRoomParams_Up_get(System.IntPtr jarg1);
    // 0x06000601  slot 65535  RVA 0x02EA9470
    public static void CSharp_AkRoomParams_ReverbAuxBus_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000602  slot 65535  RVA 0x02EA9500
    public static uint CSharp_AkRoomParams_ReverbAuxBus_get(System.IntPtr jarg1);
    // 0x06000603  slot 65535  RVA 0x02EA9580
    public static void CSharp_AkRoomParams_ReverbLevel_set(System.IntPtr jarg1, float jarg2);
    // 0x06000604  slot 65535  RVA 0x02EA9610
    public static float CSharp_AkRoomParams_ReverbLevel_get(System.IntPtr jarg1);
    // 0x06000605  slot 65535  RVA 0x02EA9690
    public static void CSharp_AkRoomParams_TransmissionLoss_set(System.IntPtr jarg1, float jarg2);
    // 0x06000606  slot 65535  RVA 0x02EA9720
    public static float CSharp_AkRoomParams_TransmissionLoss_get(System.IntPtr jarg1);
    // 0x06000607  slot 65535  RVA 0x02EA97A0
    public static void CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_set(System.IntPtr jarg1, float jarg2);
    // 0x06000608  slot 65535  RVA 0x02EA9830
    public static float CSharp_AkRoomParams_RoomGameObj_AuxSendLevelToSelf_get(System.IntPtr jarg1);
    // 0x06000609  slot 65535  RVA 0x02EA98B0
    public static void CSharp_AkRoomParams_RoomGameObj_KeepRegistered_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600060A  slot 65535  RVA 0x02EA9940
    public static bool CSharp_AkRoomParams_RoomGameObj_KeepRegistered_get(System.IntPtr jarg1);
    // 0x0600060B  slot 65535  RVA 0x02EA99C8
    public static void CSharp_delete_AkRoomParams(System.IntPtr jarg1);
    // 0x0600060C  slot 65535  RVA 0x02EA9A48
    public static int CSharp_SetGameObjectRadius(ulong jarg1, float jarg2, float jarg3);
    // 0x0600060D  slot 65535  RVA 0x02EA9AE0
    public static int CSharp_SetImageSource(uint jarg1, System.IntPtr jarg2, uint jarg3, ulong jarg4, ulong jarg5);
    // 0x0600060E  slot 65535  RVA 0x02EA9B90
    public static int CSharp_RemoveImageSource(uint jarg1, uint jarg2, ulong jarg3);
    // 0x0600060F  slot 65535  RVA 0x02EA9C28
    public static int CSharp_ClearImageSources__SWIG_0(uint jarg1, ulong jarg2);
    // 0x06000610  slot 65535  RVA 0x02EA9CB8
    public static int CSharp_ClearImageSources__SWIG_1(uint jarg1);
    // 0x06000611  slot 65535  RVA 0x02EA9D38
    public static int CSharp_ClearImageSources__SWIG_2();
    // 0x06000612  slot 65535  RVA 0x02EA9DAC
    public static int CSharp_RemoveGeometry(ulong jarg1);
    // 0x06000613  slot 65535  RVA 0x02EA9E2C
    public static int CSharp_QueryReflectionPaths(ulong jarg1, uint jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4, System.IntPtr jarg5, uint jarg6);
    // 0x06000614  slot 65535  RVA 0x02EA9EEC
    public static int CSharp_RemoveRoom(ulong jarg1);
    // 0x06000615  slot 65535  RVA 0x02EA9F6C
    public static int CSharp_RemovePortal(ulong jarg1);
    // 0x06000616  slot 65535  RVA 0x02EA9FEC
    public static int CSharp_SetGameObjectInRoom(ulong jarg1, ulong jarg2);
    // 0x06000617  slot 65535  RVA 0x02EAA07C
    public static int CSharp_SetReflectionsOrder(uint jarg1, bool jarg2);
    // 0x06000618  slot 65535  RVA 0x02EAA10C
    public static int CSharp_SetNumberOfPrimaryRays(uint jarg1);
    // 0x06000619  slot 65535  RVA 0x02EAA18C
    public static int CSharp_SetEarlyReflectionsAuxSend(ulong jarg1, uint jarg2);
    // 0x0600061A  slot 65535  RVA 0x02EAA21C
    public static int CSharp_SetEarlyReflectionsVolume(ulong jarg1, float jarg2);
    // 0x0600061B  slot 65535  RVA 0x02EAA2AC
    public static int CSharp_SetPortalObstructionAndOcclusion(ulong jarg1, float jarg2, float jarg3);
    // 0x0600061C  slot 65535  RVA 0x02EAA344
    public static int CSharp_SetGameObjectToPortalObstruction(ulong jarg1, ulong jarg2, float jarg3);
    // 0x0600061D  slot 65535  RVA 0x02EAA3E4
    public static int CSharp_SetPortalToPortalObstruction(ulong jarg1, ulong jarg2, float jarg3);
    // 0x0600061E  slot 65535  RVA 0x02EAA484
    public static int CSharp_QueryWetDiffraction(ulong jarg1, float jarg2);
    // 0x0600061F  slot 65535  RVA 0x02EAA514
    public static int CSharp_QueryDiffractionPaths(ulong jarg1, uint jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4, System.IntPtr jarg5, uint jarg6);
    // 0x06000620  slot 65535  RVA 0x02EAA5D4
    public static int CSharp_ResetStochasticEngine();
    // 0x06000621  slot 65535  RVA 0x02EAA648
    public static void CSharp_AkPlatformInitSettings_threadLEngine_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000622  slot 65535  RVA 0x02EAA6D8
    public static System.IntPtr CSharp_AkPlatformInitSettings_threadLEngine_get(System.IntPtr jarg1);
    // 0x06000623  slot 65535  RVA 0x02EAA758
    public static void CSharp_AkPlatformInitSettings_threadOutputMgr_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000624  slot 65535  RVA 0x02EAA7E8
    public static System.IntPtr CSharp_AkPlatformInitSettings_threadOutputMgr_get(System.IntPtr jarg1);
    // 0x06000625  slot 65535  RVA 0x02EAA868
    public static void CSharp_AkPlatformInitSettings_threadBankManager_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000626  slot 65535  RVA 0x02EAA8F8
    public static System.IntPtr CSharp_AkPlatformInitSettings_threadBankManager_get(System.IntPtr jarg1);
    // 0x06000627  slot 65535  RVA 0x02EAA978
    public static void CSharp_AkPlatformInitSettings_threadMonitor_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000628  slot 65535  RVA 0x02EAAA08
    public static System.IntPtr CSharp_AkPlatformInitSettings_threadMonitor_get(System.IntPtr jarg1);
    // 0x06000629  slot 65535  RVA 0x02EAAA88
    public static void CSharp_AkPlatformInitSettings_eAudioAPI_set(System.IntPtr jarg1, int jarg2);
    // 0x0600062A  slot 65535  RVA 0x02EAAB18
    public static int CSharp_AkPlatformInitSettings_eAudioAPI_get(System.IntPtr jarg1);
    // 0x0600062B  slot 65535  RVA 0x02EAAB98
    public static void CSharp_AkPlatformInitSettings_uSampleRate_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600062C  slot 65535  RVA 0x02EAAC28
    public static uint CSharp_AkPlatformInitSettings_uSampleRate_get(System.IntPtr jarg1);
    // 0x0600062D  slot 65535  RVA 0x02EAACA8
    public static void CSharp_AkPlatformInitSettings_uNumRefillsInVoice_set(System.IntPtr jarg1, ushort jarg2);
    // 0x0600062E  slot 65535  RVA 0x02EAAD38
    public static ushort CSharp_AkPlatformInitSettings_uNumRefillsInVoice_get(System.IntPtr jarg1);
    // 0x0600062F  slot 65535  RVA 0x02EAADB8
    public static void CSharp_AkPlatformInitSettings_bRoundFrameSizeToHWSize_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000630  slot 65535  RVA 0x02EAAE48
    public static bool CSharp_AkPlatformInitSettings_bRoundFrameSizeToHWSize_get(System.IntPtr jarg1);
    // 0x06000631  slot 65535  RVA 0x02EAAED0
    public static void CSharp_AkPlatformInitSettings_bVerboseSink_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000632  slot 65535  RVA 0x02EAAF60
    public static bool CSharp_AkPlatformInitSettings_bVerboseSink_get(System.IntPtr jarg1);
    // 0x06000633  slot 65535  RVA 0x02EAAFE8
    public static void CSharp_AkPlatformInitSettings_bEnableLowLatency_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000634  slot 65535  RVA 0x02EAB078
    public static bool CSharp_AkPlatformInitSettings_bEnableLowLatency_get(System.IntPtr jarg1);
    // 0x06000635  slot 65535  RVA 0x02EAB100
    public static void CSharp_delete_AkPlatformInitSettings(System.IntPtr jarg1);
    // 0x06000636  slot 65535  RVA 0x02EAB180
    public static int CSharp_GetFastPathSettings(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000637  slot 65535  RVA 0x02EAB210
    public static void CSharp_delete_AkStreamMgrSettings(System.IntPtr jarg1);
    // 0x06000638  slot 65535  RVA 0x02EAB290
    public static void CSharp_AkDeviceSettings_pIOMemory_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000639  slot 65535  RVA 0x02EAB320
    public static System.IntPtr CSharp_AkDeviceSettings_pIOMemory_get(System.IntPtr jarg1);
    // 0x0600063A  slot 65535  RVA 0x02EAB3A0
    public static void CSharp_AkDeviceSettings_uIOMemorySize_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600063B  slot 65535  RVA 0x02EAB430
    public static uint CSharp_AkDeviceSettings_uIOMemorySize_get(System.IntPtr jarg1);
    // 0x0600063C  slot 65535  RVA 0x02EAB4B0
    public static void CSharp_AkDeviceSettings_uIOMemoryAlignment_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600063D  slot 65535  RVA 0x02EAB540
    public static uint CSharp_AkDeviceSettings_uIOMemoryAlignment_get(System.IntPtr jarg1);
    // 0x0600063E  slot 65535  RVA 0x02EAB5C0
    public static void CSharp_AkDeviceSettings_ePoolAttributes_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600063F  slot 65535  RVA 0x02EAB650
    public static uint CSharp_AkDeviceSettings_ePoolAttributes_get(System.IntPtr jarg1);
    // 0x06000640  slot 65535  RVA 0x02EAB6D0
    public static void CSharp_AkDeviceSettings_uGranularity_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000641  slot 65535  RVA 0x02EAB760
    public static uint CSharp_AkDeviceSettings_uGranularity_get(System.IntPtr jarg1);
    // 0x06000642  slot 65535  RVA 0x02EAB7E0
    public static void CSharp_AkDeviceSettings_uSchedulerTypeFlags_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000643  slot 65535  RVA 0x02EAB870
    public static uint CSharp_AkDeviceSettings_uSchedulerTypeFlags_get(System.IntPtr jarg1);
    // 0x06000644  slot 65535  RVA 0x02EAB8F0
    public static void CSharp_AkDeviceSettings_threadProperties_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000645  slot 65535  RVA 0x02EAB980
    public static System.IntPtr CSharp_AkDeviceSettings_threadProperties_get(System.IntPtr jarg1);
    // 0x06000646  slot 65535  RVA 0x02EABA00
    public static void CSharp_AkDeviceSettings_fTargetAutoStmBufferLength_set(System.IntPtr jarg1, float jarg2);
    // 0x06000647  slot 65535  RVA 0x02EABA90
    public static float CSharp_AkDeviceSettings_fTargetAutoStmBufferLength_get(System.IntPtr jarg1);
    // 0x06000648  slot 65535  RVA 0x02EABB10
    public static void CSharp_AkDeviceSettings_uMaxConcurrentIO_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000649  slot 65535  RVA 0x02EABBA0
    public static uint CSharp_AkDeviceSettings_uMaxConcurrentIO_get(System.IntPtr jarg1);
    // 0x0600064A  slot 65535  RVA 0x02EABC20
    public static void CSharp_AkDeviceSettings_bUseStreamCache_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600064B  slot 65535  RVA 0x02EABCB0
    public static bool CSharp_AkDeviceSettings_bUseStreamCache_get(System.IntPtr jarg1);
    // 0x0600064C  slot 65535  RVA 0x02EABD38
    public static void CSharp_AkDeviceSettings_uMaxCachePinnedBytes_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600064D  slot 65535  RVA 0x02EABDC8
    public static uint CSharp_AkDeviceSettings_uMaxCachePinnedBytes_get(System.IntPtr jarg1);
    // 0x0600064E  slot 65535  RVA 0x02EABE48
    public static void CSharp_delete_AkDeviceSettings(System.IntPtr jarg1);
    // 0x0600064F  slot 65535  RVA 0x02EABEC8
    public static void CSharp_AkThreadProperties_nPriority_set(System.IntPtr jarg1, int jarg2);
    // 0x06000650  slot 65535  RVA 0x02EABF58
    public static int CSharp_AkThreadProperties_nPriority_get(System.IntPtr jarg1);
    // 0x06000651  slot 65535  RVA 0x02EABFD8
    public static void CSharp_AkThreadProperties_uStackSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000652  slot 65535  RVA 0x02EAC068
    public static uint CSharp_AkThreadProperties_uStackSize_get(System.IntPtr jarg1);
    // 0x06000653  slot 65535  RVA 0x02EAC0E8
    public static void CSharp_AkThreadProperties_uSchedPolicy_set(System.IntPtr jarg1, int jarg2);
    // 0x06000654  slot 65535  RVA 0x02EAC178
    public static int CSharp_AkThreadProperties_uSchedPolicy_get(System.IntPtr jarg1);
    // 0x06000655  slot 65535  RVA 0x02EAC1F8
    public static void CSharp_AkThreadProperties_dwAffinityMask_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000656  slot 65535  RVA 0x02EAC288
    public static uint CSharp_AkThreadProperties_dwAffinityMask_get(System.IntPtr jarg1);
    // 0x06000657  slot 65535  RVA 0x02EAC308
    public static System.IntPtr CSharp_new_AkThreadProperties();
    // 0x06000658  slot 65535  RVA 0x02EAC37C
    public static void CSharp_delete_AkThreadProperties(System.IntPtr jarg1);
    // 0x06000659  slot 65535  RVA 0x02EAC3FC
    public static void CSharp_SetErrorLogger__SWIG_0(ErrorLoggerInteropDelegate jarg1);
    // 0x0600065A  slot 65535  RVA 0x02EAC480
    public static void CSharp_SetErrorLogger__SWIG_1();
    // 0x0600065B  slot 65535  RVA 0x02EAC4F0
    public static void CSharp_SetAudioInputCallbacks(AudioSamplesInteropDelegate jarg1, AudioFormatInteropDelegate jarg2);
    // 0x0600065C  slot 65535  RVA 0x02EAC594
    public static void CSharp_delete_AkUnityPlatformSpecificSettings(System.IntPtr jarg1);
    // 0x0600065D  slot 65535  RVA 0x02EAC614
    public static System.IntPtr CSharp_new_AkCommunicationSettings();
    // 0x0600065E  slot 65535  RVA 0x02EAC688
    public static void CSharp_AkCommunicationSettings_uPoolSize_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600065F  slot 65535  RVA 0x02EAC718
    public static uint CSharp_AkCommunicationSettings_uPoolSize_get(System.IntPtr jarg1);
    // 0x06000660  slot 65535  RVA 0x02EAC798
    public static void CSharp_AkCommunicationSettings_uDiscoveryBroadcastPort_set(System.IntPtr jarg1, ushort jarg2);
    // 0x06000661  slot 65535  RVA 0x02EAC828
    public static ushort CSharp_AkCommunicationSettings_uDiscoveryBroadcastPort_get(System.IntPtr jarg1);
    // 0x06000662  slot 65535  RVA 0x02EAC8A8
    public static void CSharp_AkCommunicationSettings_uCommandPort_set(System.IntPtr jarg1, ushort jarg2);
    // 0x06000663  slot 65535  RVA 0x02EAC938
    public static ushort CSharp_AkCommunicationSettings_uCommandPort_get(System.IntPtr jarg1);
    // 0x06000664  slot 65535  RVA 0x02EAC9B8
    public static void CSharp_AkCommunicationSettings_uNotificationPort_set(System.IntPtr jarg1, ushort jarg2);
    // 0x06000665  slot 65535  RVA 0x02EACA48
    public static ushort CSharp_AkCommunicationSettings_uNotificationPort_get(System.IntPtr jarg1);
    // 0x06000666  slot 65535  RVA 0x02EACAC8
    public static void CSharp_AkCommunicationSettings_commSystem_set(System.IntPtr jarg1, int jarg2);
    // 0x06000667  slot 65535  RVA 0x02EACB58
    public static int CSharp_AkCommunicationSettings_commSystem_get(System.IntPtr jarg1);
    // 0x06000668  slot 65535  RVA 0x02EACBD8
    public static void CSharp_AkCommunicationSettings_bInitSystemLib_set(System.IntPtr jarg1, bool jarg2);
    // 0x06000669  slot 65535  RVA 0x02EACC68
    public static bool CSharp_AkCommunicationSettings_bInitSystemLib_get(System.IntPtr jarg1);
    // 0x0600066A  slot 65535  RVA 0x02EACCF0
    public static void CSharp_AkCommunicationSettings_szAppNetworkName_set(System.IntPtr jarg1, string jarg2);
    // 0x0600066B  slot 65535  RVA 0x02EACD94
    public static System.IntPtr CSharp_AkCommunicationSettings_szAppNetworkName_get(System.IntPtr jarg1);
    // 0x0600066C  slot 65535  RVA 0x02EACE14
    public static void CSharp_delete_AkCommunicationSettings(System.IntPtr jarg1);
    // 0x0600066D  slot 65535  RVA 0x02EACE94
    public static System.IntPtr CSharp_new_AkInitializationSettings();
    // 0x0600066E  slot 65535  RVA 0x02EACF08
    public static void CSharp_delete_AkInitializationSettings(System.IntPtr jarg1);
    // 0x0600066F  slot 65535  RVA 0x02EACF88
    public static void CSharp_AkInitializationSettings_streamMgrSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000670  slot 65535  RVA 0x02EAD018
    public static System.IntPtr CSharp_AkInitializationSettings_streamMgrSettings_get(System.IntPtr jarg1);
    // 0x06000671  slot 65535  RVA 0x02EAD098
    public static void CSharp_AkInitializationSettings_deviceSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000672  slot 65535  RVA 0x02EAD128
    public static System.IntPtr CSharp_AkInitializationSettings_deviceSettings_get(System.IntPtr jarg1);
    // 0x06000673  slot 65535  RVA 0x02EAD1A8
    public static void CSharp_AkInitializationSettings_initSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000674  slot 65535  RVA 0x02EAD238
    public static System.IntPtr CSharp_AkInitializationSettings_initSettings_get(System.IntPtr jarg1);
    // 0x06000675  slot 65535  RVA 0x02EAD2B8
    public static void CSharp_AkInitializationSettings_platformSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000676  slot 65535  RVA 0x02EAD348
    public static System.IntPtr CSharp_AkInitializationSettings_platformSettings_get(System.IntPtr jarg1);
    // 0x06000677  slot 65535  RVA 0x02EAD3C8
    public static void CSharp_AkInitializationSettings_musicSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000678  slot 65535  RVA 0x02EAD458
    public static System.IntPtr CSharp_AkInitializationSettings_musicSettings_get(System.IntPtr jarg1);
    // 0x06000679  slot 65535  RVA 0x02EAD4D8
    public static void CSharp_AkInitializationSettings_unityPlatformSpecificSettings_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x0600067A  slot 65535  RVA 0x02EAD568
    public static System.IntPtr CSharp_AkInitializationSettings_unityPlatformSpecificSettings_get(System.IntPtr jarg1);
    // 0x0600067B  slot 65535  RVA 0x02EAD5E8
    public static void CSharp_AkInitializationSettings_useAsyncOpen_set(System.IntPtr jarg1, bool jarg2);
    // 0x0600067C  slot 65535  RVA 0x02EAD678
    public static bool CSharp_AkInitializationSettings_useAsyncOpen_get(System.IntPtr jarg1);
    // 0x0600067D  slot 65535  RVA 0x02EAD700
    public static void CSharp_AkInitializationSettings_uMemAllocationSizeLimit_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600067E  slot 65535  RVA 0x02EAD790
    public static uint CSharp_AkInitializationSettings_uMemAllocationSizeLimit_get(System.IntPtr jarg1);
    // 0x0600067F  slot 65535  RVA 0x02EAD810
    public static void CSharp_AkInitializationSettings_uMemDebugLevel_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000680  slot 65535  RVA 0x02EAD8A0
    public static uint CSharp_AkInitializationSettings_uMemDebugLevel_get(System.IntPtr jarg1);
    // 0x06000681  slot 65535  RVA 0x02EAD920
    public static System.IntPtr CSharp_new_AkExternalSourceInfo__SWIG_0();
    // 0x06000682  slot 65535  RVA 0x02EAD994
    public static void CSharp_delete_AkExternalSourceInfo(System.IntPtr jarg1);
    // 0x06000683  slot 65535  RVA 0x02EADA14
    public static System.IntPtr CSharp_new_AkExternalSourceInfo__SWIG_1(System.IntPtr jarg1, uint jarg2, uint jarg3, uint jarg4);
    // 0x06000684  slot 65535  RVA 0x02EADABC
    public static System.IntPtr CSharp_new_AkExternalSourceInfo__SWIG_2(string jarg1, uint jarg2, uint jarg3);
    // 0x06000685  slot 65535  RVA 0x02EADB6C
    public static System.IntPtr CSharp_new_AkExternalSourceInfo__SWIG_3(uint jarg1, uint jarg2, uint jarg3);
    // 0x06000686  slot 65535  RVA 0x02EADC04
    public static void CSharp_AkExternalSourceInfo_Clear(System.IntPtr jarg1);
    // 0x06000687  slot 65535  RVA 0x02EADC84
    public static void CSharp_AkExternalSourceInfo_Clone(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000688  slot 65535  RVA 0x02EADD14
    public static int CSharp_AkExternalSourceInfo_GetSizeOf();
    // 0x06000689  slot 65535  RVA 0x02EADD88
    public static void CSharp_AkExternalSourceInfo_iExternalSrcCookie_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600068A  slot 65535  RVA 0x02EADE18
    public static uint CSharp_AkExternalSourceInfo_iExternalSrcCookie_get(System.IntPtr jarg1);
    // 0x0600068B  slot 65535  RVA 0x02EADE98
    public static void CSharp_AkExternalSourceInfo_idCodec_set(System.IntPtr jarg1, uint jarg2);
    // 0x0600068C  slot 65535  RVA 0x02EADF28
    public static uint CSharp_AkExternalSourceInfo_idCodec_get(System.IntPtr jarg1);
    // 0x0600068D  slot 65535  RVA 0x02EADFA8
    public static void CSharp_AkExternalSourceInfo_szFile_set(System.IntPtr jarg1, string jarg2);
    // 0x0600068E  slot 65535  RVA 0x02EAE04C
    public static System.IntPtr CSharp_AkExternalSourceInfo_szFile_get(System.IntPtr jarg1);
    // 0x0600068F  slot 65535  RVA 0x02EAE0CC
    public static void CSharp_AkExternalSourceInfo_pInMemory_set(System.IntPtr jarg1, System.IntPtr jarg2);
    // 0x06000690  slot 65535  RVA 0x02EAE15C
    public static System.IntPtr CSharp_AkExternalSourceInfo_pInMemory_get(System.IntPtr jarg1);
    // 0x06000691  slot 65535  RVA 0x02EAE1DC
    public static void CSharp_AkExternalSourceInfo_uiMemorySize_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000692  slot 65535  RVA 0x02EAE26C
    public static uint CSharp_AkExternalSourceInfo_uiMemorySize_get(System.IntPtr jarg1);
    // 0x06000693  slot 65535  RVA 0x02EAE2EC
    public static void CSharp_AkExternalSourceInfo_idFile_set(System.IntPtr jarg1, uint jarg2);
    // 0x06000694  slot 65535  RVA 0x02EAE37C
    public static uint CSharp_AkExternalSourceInfo_idFile_get(System.IntPtr jarg1);
    // 0x06000695  slot 65535  RVA 0x02EAE3FC
    public static int CSharp_Init(System.IntPtr jarg1);
    // 0x06000696  slot 65535  RVA 0x02EAE47C
    public static int CSharp_InitSpatialAudio(System.IntPtr jarg1);
    // 0x06000697  slot 65535  RVA 0x02EAE4FC
    public static int CSharp_InitCommunication(System.IntPtr jarg1);
    // 0x06000698  slot 65535  RVA 0x02EAE57C
    public static void CSharp_Term();
    // 0x06000699  slot 65535  RVA 0x02EAE5EC
    public static int CSharp_RegisterGameObjInternal(ulong jarg1);
    // 0x0600069A  slot 65535  RVA 0x02EAE66C
    public static int CSharp_UnregisterGameObjInternal(ulong jarg1);
    // 0x0600069B  slot 65535  RVA 0x02EAE6EC
    public static int CSharp_RegisterGameObjInternal_WithName(ulong jarg1, string jarg2);
    // 0x0600069C  slot 65535  RVA 0x02EAE798
    public static int CSharp_SetBasePath(string jarg1);
    // 0x0600069D  slot 65535  RVA 0x02EAE830
    public static int CSharp_SetCurrentLanguage(string jarg1);
    // 0x0600069E  slot 65535  RVA 0x02EAE8C8
    public static int CSharp_LoadFilePackage(string jarg1, uint jarg2);
    // 0x0600069F  slot 65535  RVA 0x02EAE970
    public static int CSharp_AddBasePath(string jarg1);
    // 0x060006A0  slot 65535  RVA 0x02EAEA08
    public static int CSharp_SetGameName(string jarg1);
    // 0x060006A1  slot 65535  RVA 0x02EAEAA0
    public static int CSharp_SetDecodedBankPath(string jarg1);
    // 0x060006A2  slot 65535  RVA 0x02EAEB38
    public static int CSharp_LoadAndDecodeBank(string jarg1, bool jarg2, uint jarg3);
    // 0x060006A3  slot 65535  RVA 0x02EAEBE8
    public static int CSharp_LoadAndDecodeBankFromMemory(System.IntPtr jarg1, uint jarg2, bool jarg3, string jarg4, bool jarg5, uint jarg6);
    // 0x060006A4  slot 65535  RVA 0x02EAECC4
    public static uint CSharp_PostEventOnRoom__SWIG_0(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7, uint jarg8);
    // 0x060006A5  slot 65535  RVA 0x02EAEDB4
    public static uint CSharp_PostEventOnRoom__SWIG_1(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7);
    // 0x060006A6  slot 65535  RVA 0x02EAEE94
    public static uint CSharp_PostEventOnRoom__SWIG_2(string jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x060006A7  slot 65535  RVA 0x02EAEF5C
    public static uint CSharp_PostEventOnRoom__SWIG_3(string jarg1, ulong jarg2);
    // 0x060006A8  slot 65535  RVA 0x02EAF004
    public static System.IntPtr CSharp_GetCurrentLanguage();
    // 0x060006A9  slot 65535  RVA 0x02EAF078
    public static int CSharp_UnloadFilePackage(uint jarg1);
    // 0x060006AA  slot 65535  RVA 0x02EAF0F8
    public static int CSharp_UnloadAllFilePackages();
    // 0x060006AB  slot 65535  RVA 0x02EAF16C
    public static int CSharp_SetObjectPosition(ulong jarg1, UnityEngine.Vector3 jarg2, UnityEngine.Vector3 jarg3, UnityEngine.Vector3 jarg4);
    // 0x060006AC  slot 65535  RVA 0x02EAF24C
    public static int CSharp_GetSourceMultiplePlayPositions__SWIG_0(uint jarg1, uint[] jarg2, uint[] jarg3, int[] jarg4, uint jarg5, bool jarg6);
    // 0x060006AD  slot 65535  RVA 0x02EAF45C
    public static int CSharp_GetSourceMultiplePlayPositions__SWIG_1(uint jarg1, uint[] jarg2, uint[] jarg3, int[] jarg4, uint jarg5);
    // 0x060006AE  slot 65535  RVA 0x02EAF648
    public static int CSharp_SetListeners(ulong jarg1, ulong[] jarg2, uint jarg3);
    // 0x060006AF  slot 65535  RVA 0x02EAF6E8
    public static int CSharp_SetDefaultListeners(ulong[] jarg1, uint jarg2);
    // 0x060006B0  slot 65535  RVA 0x02EAF780
    public static int CSharp_AddOutput__SWIG_0(System.IntPtr jarg1, ulong jarg2, ulong[] jarg3, uint jarg4);
    // 0x060006B1  slot 65535  RVA 0x02EAF830
    public static int CSharp_AddOutput__SWIG_1(System.IntPtr jarg1, ulong jarg2, ulong[] jarg3);
    // 0x060006B2  slot 65535  RVA 0x02EAF8CC
    public static int CSharp_AddOutput__SWIG_2(System.IntPtr jarg1, ulong jarg2);
    // 0x060006B3  slot 65535  RVA 0x02EAF95C
    public static int CSharp_AddOutput__SWIG_3(System.IntPtr jarg1);
    // 0x060006B4  slot 65535  RVA 0x02EAF9DC
    public static void CSharp_GetDefaultStreamSettings(System.IntPtr jarg1);
    // 0x060006B5  slot 65535  RVA 0x02EAFA5C
    public static void CSharp_GetDefaultDeviceSettings(System.IntPtr jarg1);
    // 0x060006B6  slot 65535  RVA 0x02EAFADC
    public static void CSharp_GetDefaultMusicSettings(System.IntPtr jarg1);
    // 0x060006B7  slot 65535  RVA 0x02EAFB5C
    public static void CSharp_GetDefaultInitSettings(System.IntPtr jarg1);
    // 0x060006B8  slot 65535  RVA 0x02EAFBDC
    public static void CSharp_GetDefaultPlatformInitSettings(System.IntPtr jarg1);
    // 0x060006B9  slot 65535  RVA 0x02EAFC5C
    public static uint CSharp_GetMajorMinorVersion();
    // 0x060006BA  slot 65535  RVA 0x02EAFCD0
    public static uint CSharp_GetSubminorBuildVersion();
    // 0x060006BB  slot 65535  RVA 0x02EAFD44
    public static void CSharp_StartResourceMonitoring();
    // 0x060006BC  slot 65535  RVA 0x02EAFDB4
    public static void CSharp_StopResourceMonitoring();
    // 0x060006BD  slot 65535  RVA 0x02EAFE24
    public static void CSharp_GetResourceMonitorDataSummary(System.IntPtr jarg1);
    // 0x060006BE  slot 65535  RVA 0x02EAFEA4
    public static void CSharp_StartDeviceCapture(ulong jarg1);
    // 0x060006BF  slot 65535  RVA 0x02EAFF24
    public static void CSharp_StopDeviceCapture(ulong jarg1);
    // 0x060006C0  slot 65535  RVA 0x02EAFFA4
    public static void CSharp_ClearCaptureData();
    // 0x060006C1  slot 65535  RVA 0x02EB0014
    public static uint CSharp_UpdateCaptureSampleCount(ulong jarg1);
    // 0x060006C2  slot 65535  RVA 0x02EB0094
    public static uint CSharp_GetCaptureSamples(ulong jarg1, float[] jarg2, uint jarg3);
    // 0x060006C3  slot 65535  RVA 0x02EB0134
    public static int CSharp_SetRoomPortal(ulong jarg1, ulong jarg2, ulong jarg3, System.IntPtr jarg4, System.IntPtr jarg5, bool jarg6, string jarg7);
    // 0x060006C4  slot 65535  RVA 0x02EB0218
    public static int CSharp_SetRoom(ulong jarg1, System.IntPtr jarg2, ulong jarg3, string jarg4);
    // 0x060006C5  slot 65535  RVA 0x02EB02DC
    public static int CSharp_RegisterSpatialAudioListener(ulong jarg1);
    // 0x060006C6  slot 65535  RVA 0x02EB035C
    public static int CSharp_UnregisterSpatialAudioListener(ulong jarg1);
    // 0x060006C7  slot 65535  RVA 0x02EB03DC
    public static int CSharp_SetGeometry(ulong jarg1, System.IntPtr jarg2, uint jarg3, UnityEngine.Vector3[] jarg4, uint jarg5, System.IntPtr jarg6, uint jarg7, ulong jarg8, bool jarg9, bool jarg10, bool jarg11);
    // 0x060006C8  slot 65535  RVA 0x02EB04E4
    public static uint CSharp_PostEventOnRoom__SWIG_4(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7, uint jarg8);
    // 0x060006C9  slot 65535  RVA 0x02EB05BC
    public static uint CSharp_PostEventOnRoom__SWIG_5(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5, uint jarg6, System.IntPtr jarg7);
    // 0x060006CA  slot 65535  RVA 0x02EB0684
    public static uint CSharp_PostEventOnRoom__SWIG_6(uint jarg1, ulong jarg2, uint jarg3, System.IntPtr jarg4, System.IntPtr jarg5);
    // 0x060006CB  slot 65535  RVA 0x02EB0734
    public static uint CSharp_PostEventOnRoom__SWIG_7(uint jarg1, ulong jarg2);
    // 0x060006CC  slot 65535  RVA 0x02EB07C4
    public static System.IntPtr CSharp_AkPlaylist_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006CD  slot 65535  RVA 0x02EB0844
    public static System.IntPtr CSharp_AkMIDIPost_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006CE  slot 65535  RVA 0x02EB08C4
    public static System.IntPtr CSharp_AkEventCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006CF  slot 65535  RVA 0x02EB0944
    public static System.IntPtr CSharp_AkMIDIEventCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D0  slot 65535  RVA 0x02EB09C4
    public static System.IntPtr CSharp_AkMarkerCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D1  slot 65535  RVA 0x02EB0A44
    public static System.IntPtr CSharp_AkDurationCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D2  slot 65535  RVA 0x02EB0AC4
    public static System.IntPtr CSharp_AkDynamicSequenceItemCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D3  slot 65535  RVA 0x02EB0B44
    public static System.IntPtr CSharp_AkMusicSyncCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D4  slot 65535  RVA 0x02EB0BC4
    public static System.IntPtr CSharp_AkMusicPlaylistCallbackInfo_SWIGUpcast(System.IntPtr jarg1);
    // 0x060006D5  slot 65535  RVA 0x02EB0C44
    public void .ctor();
  }

  // token 0x0200000A
  public class AkThreadProperties
  {
    // 0x04000184
    System.IntPtr swigCPtr;
    // 0x04000185
    bool swigCMemOwn;
    // 0x060006D6  slot 65535  RVA 0x02EB2A30
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060006D7  slot 65535  RVA 0x02EB2A70
    internal static System.IntPtr getCPtr(AkThreadProperties obj);
    // 0x060006D8  slot 5  RVA 0x02EB2ABC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060006D9  slot 1  RVA 0x02EB2B5C
    protected virtual void Finalize();
    // 0x060006DA  slot 4  RVA 0x02EB2AE4
    public virtual sealed void Dispose();
    // 0x060006DB  slot 6  RVA 0x02EB2BD0
    protected virtual void Dispose(bool disposing);
    // 0x060006DC  slot 65535  RVA 0x02EB2D48
    public void set_nPriority(int value);
    // 0x060006DD  slot 65535  RVA 0x02EB2DBC
    public int get_nPriority();
    // 0x060006DE  slot 65535  RVA 0x02EB2E20
    public void set_uStackSize(uint value);
    // 0x060006DF  slot 65535  RVA 0x02EB2E94
    public uint get_uStackSize();
    // 0x060006E0  slot 65535  RVA 0x02EB2EF8
    public void set_uSchedPolicy(int value);
    // 0x060006E1  slot 65535  RVA 0x02EB2F6C
    public int get_uSchedPolicy();
    // 0x060006E2  slot 65535  RVA 0x02EB2FD0
    public void set_dwAffinityMask(uint value);
    // 0x060006E3  slot 65535  RVA 0x02EB3044
    public uint get_dwAffinityMask();
    // 0x060006E4  slot 65535  RVA 0x02EB30A8
    public void .ctor();
    // 0x17000026
    public T nPriority { get; set; }
    // 0x17000027
    public T uStackSize { get; set; }
    // 0x17000028
    public T uSchedPolicy { get; set; }
    // 0x17000029
    public ArrayType dwAffinityMask { get; set; }
  }

  // token 0x0200000B
  public class AkUnityPlatformSpecificSettings
  {
    // 0x04000186
    System.IntPtr swigCPtr;
    // 0x04000187
    bool swigCMemOwn;
    // 0x060006E5  slot 65535  RVA 0x02EB458C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060006E6  slot 65535  RVA 0x02EB45CC
    internal static System.IntPtr getCPtr(AkUnityPlatformSpecificSettings obj);
    // 0x060006E7  slot 5  RVA 0x02EB4618
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060006E8  slot 1  RVA 0x02EB46B8
    protected virtual void Finalize();
    // 0x060006E9  slot 4  RVA 0x02EB4640
    public virtual sealed void Dispose();
    // 0x060006EA  slot 6  RVA 0x02EB472C
    protected virtual void Dispose(bool disposing);
  }

  // token 0x0200000C
  public sealed enum AKRESULT
  {
    // 0x04000188
    int value__;
    // 0x04000189
    AKRESULT AK_NotImplemented;
    // 0x0400018A
    AKRESULT AK_Success;
    // 0x0400018B
    AKRESULT AK_Fail;
    // 0x0400018C
    AKRESULT AK_PartialSuccess;
    // 0x0400018D
    AKRESULT AK_NotCompatible;
    // 0x0400018E
    AKRESULT AK_AlreadyConnected;
    // 0x0400018F
    AKRESULT AK_InvalidFile;
    // 0x04000190
    AKRESULT AK_AudioFileHeaderTooLarge;
    // 0x04000191
    AKRESULT AK_MaxReached;
    // 0x04000192
    AKRESULT AK_InvalidID;
    // 0x04000193
    AKRESULT AK_IDNotFound;
    // 0x04000194
    AKRESULT AK_InvalidInstanceID;
    // 0x04000195
    AKRESULT AK_NoMoreData;
    // 0x04000196
    AKRESULT AK_InvalidStateGroup;
    // 0x04000197
    AKRESULT AK_ChildAlreadyHasAParent;
    // 0x04000198
    AKRESULT AK_InvalidLanguage;
    // 0x04000199
    AKRESULT AK_CannotAddItseflAsAChild;
    // 0x0400019A
    AKRESULT AK_InvalidParameter;
    // 0x0400019B
    AKRESULT AK_ElementAlreadyInList;
    // 0x0400019C
    AKRESULT AK_PathNotFound;
    // 0x0400019D
    AKRESULT AK_PathNoVertices;
    // 0x0400019E
    AKRESULT AK_PathNotRunning;
    // 0x0400019F
    AKRESULT AK_PathNotPaused;
    // 0x040001A0
    AKRESULT AK_PathNodeAlreadyInList;
    // 0x040001A1
    AKRESULT AK_PathNodeNotInList;
    // 0x040001A2
    AKRESULT AK_DataNeeded;
    // 0x040001A3
    AKRESULT AK_NoDataNeeded;
    // 0x040001A4
    AKRESULT AK_DataReady;
    // 0x040001A5
    AKRESULT AK_NoDataReady;
    // 0x040001A6
    AKRESULT AK_InsufficientMemory;
    // 0x040001A7
    AKRESULT AK_Cancelled;
    // 0x040001A8
    AKRESULT AK_UnknownBankID;
    // 0x040001A9
    AKRESULT AK_BankReadError;
    // 0x040001AA
    AKRESULT AK_InvalidSwitchType;
    // 0x040001AB
    AKRESULT AK_FormatNotReady;
    // 0x040001AC
    AKRESULT AK_WrongBankVersion;
    // 0x040001AD
    AKRESULT AK_FileNotFound;
    // 0x040001AE
    AKRESULT AK_DeviceNotReady;
    // 0x040001AF
    AKRESULT AK_BankAlreadyLoaded;
    // 0x040001B0
    AKRESULT AK_RenderedFX;
    // 0x040001B1
    AKRESULT AK_ProcessNeeded;
    // 0x040001B2
    AKRESULT AK_ProcessDone;
    // 0x040001B3
    AKRESULT AK_MemManagerNotInitialized;
    // 0x040001B4
    AKRESULT AK_StreamMgrNotInitialized;
    // 0x040001B5
    AKRESULT AK_SSEInstructionsNotSupported;
    // 0x040001B6
    AKRESULT AK_Busy;
    // 0x040001B7
    AKRESULT AK_UnsupportedChannelConfig;
    // 0x040001B8
    AKRESULT AK_PluginMediaNotAvailable;
    // 0x040001B9
    AKRESULT AK_MustBeVirtualized;
    // 0x040001BA
    AKRESULT AK_CommandTooLarge;
    // 0x040001BB
    AKRESULT AK_RejectedByFilter;
    // 0x040001BC
    AKRESULT AK_InvalidCustomPlatformName;
    // 0x040001BD
    AKRESULT AK_DLLCannotLoad;
    // 0x040001BE
    AKRESULT AK_DLLPathNotFound;
    // 0x040001BF
    AKRESULT AK_NoJavaVM;
    // 0x040001C0
    AKRESULT AK_OpenSLError;
    // 0x040001C1
    AKRESULT AK_PluginNotRegistered;
    // 0x040001C2
    AKRESULT AK_DataAlignmentError;
    // 0x040001C3
    AKRESULT AK_DeviceNotCompatible;
    // 0x040001C4
    AKRESULT AK_DuplicateUniqueID;
    // 0x040001C5
    AKRESULT AK_InitBankNotLoaded;
    // 0x040001C6
    AKRESULT AK_DeviceNotFound;
    // 0x040001C7
    AKRESULT AK_PlayingIDNotFound;
    // 0x040001C8
    AKRESULT AK_InvalidFloatValue;
    // 0x040001C9
    AKRESULT AK_FileFormatMismatch;
    // 0x040001CA
    AKRESULT AK_NoDistinctListener;
    // 0x040001CB
    AKRESULT AK_ACP_Error;
    // 0x040001CC
    AKRESULT AK_ResourceInUse;
  }

  // token 0x0200000D
  public class Ak3DAudioSinkCapabilities
  {
    // 0x040001CD
    System.IntPtr swigCPtr;
    // 0x040001CE
    bool swigCMemOwn;
    // 0x060006EB  slot 65535  RVA 0x01EBC530
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060006EC  slot 65535  RVA 0x01EBC570
    internal static System.IntPtr getCPtr(Ak3DAudioSinkCapabilities obj);
    // 0x060006ED  slot 5  RVA 0x01EBC5BC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060006EE  slot 1  RVA 0x01EBC65C
    protected virtual void Finalize();
    // 0x060006EF  slot 4  RVA 0x01EBC5E4
    public virtual sealed void Dispose();
    // 0x060006F0  slot 6  RVA 0x01EBC6D0
    protected virtual void Dispose(bool disposing);
    // 0x060006F1  slot 65535  RVA 0x01EBC84C
    public void set_channelConfig(AkChannelConfig value);
    // 0x060006F2  slot 65535  RVA 0x01EBC938
    public AkChannelConfig get_channelConfig();
    // 0x060006F3  slot 65535  RVA 0x01EBCA3C
    public void set_uMaxSystemAudioObjects(uint value);
    // 0x060006F4  slot 65535  RVA 0x01EBCAB4
    public uint get_uMaxSystemAudioObjects();
    // 0x060006F5  slot 65535  RVA 0x01EBCB1C
    public void set_uAvailableSystemAudioObjects(uint value);
    // 0x060006F6  slot 65535  RVA 0x01EBCB94
    public uint get_uAvailableSystemAudioObjects();
    // 0x060006F7  slot 65535  RVA 0x01EBCBFC
    public void set_bPassthrough(bool value);
    // 0x060006F8  slot 65535  RVA 0x01EBCC74
    public bool get_bPassthrough();
    // 0x060006F9  slot 65535  RVA 0x01EBCCDC
    public void set_bMultiChannelObjects(bool value);
    // 0x060006FA  slot 65535  RVA 0x01EBCD54
    public bool get_bMultiChannelObjects();
    // 0x060006FB  slot 65535  RVA 0x01EBCDBC
    public void .ctor();
    // 0x1700002A
    public T channelConfig { get; set; }
    // 0x1700002B
    public T uMaxSystemAudioObjects { get; set; }
    // 0x1700002C
    public T uAvailableSystemAudioObjects { get; set; }
    // 0x1700002D
    public ArrayType bPassthrough { get; set; }
    // 0x1700002E
    public ReturnType bMultiChannelObjects { get; set; }
  }

  // token 0x0200000E
  public sealed enum Ak3DPositionType
  {
    // 0x040001CF
    int value__;
    // 0x040001D0
    Ak3DPositionType AK_3DPositionType_Emitter;
    // 0x040001D1
    Ak3DPositionType AK_3DPositionType_EmitterWithAutomation;
    // 0x040001D2
    Ak3DPositionType AK_3DPositionType_ListenerWithAutomation;
  }

  // token 0x0200000F
  public sealed enum Ak3DSpatializationMode
  {
    // 0x040001D3
    int value__;
    // 0x040001D4
    Ak3DSpatializationMode AK_SpatializationMode_None;
    // 0x040001D5
    Ak3DSpatializationMode AK_SpatializationMode_PositionOnly;
    // 0x040001D6
    Ak3DSpatializationMode AK_SpatializationMode_PositionAndOrientation;
  }

  // token 0x02000010
  public class Ak3dData
  {
    // 0x040001D7
    System.IntPtr swigCPtr;
    // 0x040001D8
    bool swigCMemOwn;
    // 0x060006FC  slot 65535  RVA 0x01EBCE3C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060006FD  slot 65535  RVA 0x01EBCE7C
    internal static System.IntPtr getCPtr(Ak3dData obj);
    // 0x060006FE  slot 5  RVA 0x01EBCEC8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060006FF  slot 1  RVA 0x01EBCF68
    protected virtual void Finalize();
    // 0x06000700  slot 4  RVA 0x01EBCEF0
    public virtual sealed void Dispose();
    // 0x06000701  slot 6  RVA 0x01EBCFDC
    protected virtual void Dispose(bool disposing);
    // 0x06000702  slot 65535  RVA 0x01EBD158
    public void .ctor();
    // 0x06000703  slot 65535  RVA 0x01EBD1D8
    public void set_xform(AkTransform value);
    // 0x06000704  slot 65535  RVA 0x01EBD264
    public AkTransform get_xform();
    // 0x06000705  slot 65535  RVA 0x01EBD328
    public void set_spread(float value);
    // 0x06000706  slot 65535  RVA 0x01EBD3A0
    public float get_spread();
    // 0x06000707  slot 65535  RVA 0x01EBD408
    public void set_focus(float value);
    // 0x06000708  slot 65535  RVA 0x01EBD480
    public float get_focus();
    // 0x06000709  slot 65535  RVA 0x01EBD4E8
    public void set_uEmitterChannelMask(uint value);
    // 0x0600070A  slot 65535  RVA 0x01EBD560
    public uint get_uEmitterChannelMask();
    // 0x1700002F
    public T xform { get; set; }
    // 0x17000030
    public T spread { get; set; }
    // 0x17000031
    public TProcessor focus { get; set; }
    // 0x17000032
    public FieldType uEmitterChannelMask { get; set; }
  }

  // token 0x02000011
  public class AkAcousticSurface
  {
    // 0x040001D9
    System.IntPtr swigCPtr;
    // 0x040001DA
    bool swigCMemOwn;
    // 0x0600070B  slot 65535  RVA 0x01EBD5C8
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600070C  slot 65535  RVA 0x01EBD608
    internal static System.IntPtr getCPtr(AkAcousticSurface obj);
    // 0x0600070D  slot 5  RVA 0x01EBD654
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600070E  slot 1  RVA 0x01EBD6F4
    protected virtual void Finalize();
    // 0x0600070F  slot 4  RVA 0x01EBD67C
    public virtual sealed void Dispose();
    // 0x06000710  slot 6  RVA 0x01EBD768
    protected virtual void Dispose(bool disposing);
    // 0x06000711  slot 65535  RVA 0x01EBD8E4
    public void .ctor();
    // 0x06000712  slot 65535  RVA 0x01EBD964
    public void set_textureID(uint value);
    // 0x06000713  slot 65535  RVA 0x01EBD9DC
    public uint get_textureID();
    // 0x06000714  slot 65535  RVA 0x01EBDA44
    public void set_transmissionLoss(float value);
    // 0x06000715  slot 65535  RVA 0x01EBDABC
    public float get_transmissionLoss();
    // 0x06000716  slot 65535  RVA 0x01EBDB24
    public void set_strName(string value);
    // 0x06000717  slot 65535  RVA 0x01EBDB9C
    public string get_strName();
    // 0x06000718  slot 65535  RVA 0x01EBDCA4
    public void Clear();
    // 0x06000719  slot 65535  RVA 0x01EBDD0C
    public void DeleteName();
    // 0x0600071A  slot 65535  RVA 0x01EBDD74
    public static int GetSizeOf();
    // 0x0600071B  slot 65535  RVA 0x01EBDDD0
    public void Clone(AkAcousticSurface other);
    // 0x17000033
    public T textureID { get; set; }
    // 0x17000034
    public T transmissionLoss { get; set; }
    // 0x17000035
    public TProcessor strName { get; set; }
  }

  // token 0x02000012
  public sealed enum AkActionOnEventType
  {
    // 0x040001DB
    int value__;
    // 0x040001DC
    AkActionOnEventType AkActionOnEventType_Stop;
    // 0x040001DD
    AkActionOnEventType AkActionOnEventType_Pause;
    // 0x040001DE
    AkActionOnEventType AkActionOnEventType_Resume;
    // 0x040001DF
    AkActionOnEventType AkActionOnEventType_Break;
    // 0x040001E0
    AkActionOnEventType AkActionOnEventType_ReleaseEnvelope;
  }

  // token 0x02000013
  public sealed enum AkAudioDeviceState
  {
    // 0x040001E1
    int value__;
    // 0x040001E2
    AkAudioDeviceState AkDeviceState_Unknown;
    // 0x040001E3
    AkAudioDeviceState AkDeviceState_Active;
    // 0x040001E4
    AkAudioDeviceState AkDeviceState_Disabled;
    // 0x040001E5
    AkAudioDeviceState AkDeviceState_NotPresent;
    // 0x040001E6
    AkAudioDeviceState AkDeviceState_Unplugged;
    // 0x040001E7
    AkAudioDeviceState AkDeviceState_All;
  }

  // token 0x02000014
  public class AkAudioFormat
  {
    // 0x040001E8
    System.IntPtr swigCPtr;
    // 0x040001E9
    bool swigCMemOwn;
    // 0x0600071C  slot 65535  RVA 0x01EBE344
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600071D  slot 65535  RVA 0x01EBE384
    internal static System.IntPtr getCPtr(AkAudioFormat obj);
    // 0x0600071E  slot 5  RVA 0x01EBE3D0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600071F  slot 1  RVA 0x01EBE470
    protected virtual void Finalize();
    // 0x06000720  slot 4  RVA 0x01EBE3F8
    public virtual sealed void Dispose();
    // 0x06000721  slot 6  RVA 0x01EBE4E4
    protected virtual void Dispose(bool disposing);
    // 0x06000722  slot 65535  RVA 0x01EBE660
    public void set_uSampleRate(uint value);
    // 0x06000723  slot 65535  RVA 0x01EBE6D8
    public uint get_uSampleRate();
    // 0x06000724  slot 65535  RVA 0x01EBE740
    public void set_channelConfig(AkChannelConfig value);
    // 0x06000725  slot 65535  RVA 0x01EBE7E0
    public AkChannelConfig get_channelConfig();
    // 0x06000726  slot 65535  RVA 0x01EBE8A4
    public void set_uBitsPerSample(uint value);
    // 0x06000727  slot 65535  RVA 0x01EBE91C
    public uint get_uBitsPerSample();
    // 0x06000728  slot 65535  RVA 0x01EBE984
    public void set_uBlockAlign(uint value);
    // 0x06000729  slot 65535  RVA 0x01EBE9FC
    public uint get_uBlockAlign();
    // 0x0600072A  slot 65535  RVA 0x01EBEA64
    public void set_uTypeID(uint value);
    // 0x0600072B  slot 65535  RVA 0x01EBEADC
    public uint get_uTypeID();
    // 0x0600072C  slot 65535  RVA 0x01EBEB44
    public void set_uInterleaveID(uint value);
    // 0x0600072D  slot 65535  RVA 0x01EBEBBC
    public uint get_uInterleaveID();
    // 0x0600072E  slot 65535  RVA 0x01EBEC24
    public uint GetNumChannels();
    // 0x0600072F  slot 65535  RVA 0x01EBEC8C
    public uint GetBitsPerSample();
    // 0x06000730  slot 65535  RVA 0x01EBECF4
    public uint GetBlockAlign();
    // 0x06000731  slot 65535  RVA 0x01EBED5C
    public uint GetTypeID();
    // 0x06000732  slot 65535  RVA 0x01EBEDC4
    public uint GetInterleaveID();
    // 0x06000733  slot 65535  RVA 0x01EBEE2C
    public void SetAll(uint in_uSampleRate, AkChannelConfig in_channelConfig, uint in_uBitsPerSample, uint in_uBlockAlign, uint in_uTypeID, uint in_uInterleaveID);
    // 0x06000734  slot 65535  RVA 0x01EBEF04
    public void .ctor();
    // 0x17000036
    public T uSampleRate { get; set; }
    // 0x17000037
    public T channelConfig { get; set; }
    // 0x17000038
    public T uBitsPerSample { get; set; }
    // 0x17000039
    public ArrayType uBlockAlign { get; set; }
    // 0x1700003A
    public ReturnType uTypeID { get; set; }
    // 0x1700003B
    public FieldType uInterleaveID { get; set; }
  }

  // token 0x02000015
  public class AkAudioInterruptionCallbackInfo
  {
    // 0x040001EA
    System.IntPtr swigCPtr;
    // 0x040001EB
    bool swigCMemOwn;
    // 0x06000735  slot 65535  RVA 0x01EBFCA0
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000736  slot 65535  RVA 0x01EBFCE0
    internal static System.IntPtr getCPtr(AkAudioInterruptionCallbackInfo obj);
    // 0x06000737  slot 5  RVA 0x01EBFD2C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000738  slot 1  RVA 0x01EBFDCC
    protected virtual void Finalize();
    // 0x06000739  slot 4  RVA 0x01EBFD54
    public virtual sealed void Dispose();
    // 0x0600073A  slot 6  RVA 0x01EBFE40
    protected virtual void Dispose(bool disposing);
    // 0x0600073B  slot 65535  RVA 0x01EBFFBC
    public bool get_bEnterInterruption();
    // 0x0600073C  slot 65535  RVA 0x01EC0024
    public void .ctor();
    // 0x1700003C
    public T bEnterInterruption { get; set; }
  }

  // token 0x02000016
  public sealed enum AkAudioObjectDestination
  {
    // 0x040001EC
    int value__;
    // 0x040001ED
    AkAudioObjectDestination eDefault;
    // 0x040001EE
    AkAudioObjectDestination eMainMix;
    // 0x040001EF
    AkAudioObjectDestination ePassthrough;
    // 0x040001F0
    AkAudioObjectDestination eSystemAudioObject;
  }

  // token 0x02000017
  public class AkAudioSettings
  {
    // 0x040001F1
    System.IntPtr swigCPtr;
    // 0x040001F2
    bool swigCMemOwn;
    // 0x0600073D  slot 65535  RVA 0x01EC00A4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600073E  slot 65535  RVA 0x01EC00E4
    internal static System.IntPtr getCPtr(AkAudioSettings obj);
    // 0x0600073F  slot 5  RVA 0x01EC0130
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000740  slot 1  RVA 0x01EC01D0
    protected virtual void Finalize();
    // 0x06000741  slot 4  RVA 0x01EC0158
    public virtual sealed void Dispose();
    // 0x06000742  slot 6  RVA 0x01EC0244
    protected virtual void Dispose(bool disposing);
    // 0x06000743  slot 65535  RVA 0x01EC03C0
    public void set_uNumSamplesPerFrame(uint value);
    // 0x06000744  slot 65535  RVA 0x01EC0438
    public uint get_uNumSamplesPerFrame();
    // 0x06000745  slot 65535  RVA 0x01EC04A0
    public void set_uNumSamplesPerSecond(uint value);
    // 0x06000746  slot 65535  RVA 0x01EC0518
    public uint get_uNumSamplesPerSecond();
    // 0x06000747  slot 65535  RVA 0x01EC0580
    public void .ctor();
    // 0x1700003D
    public T uNumSamplesPerFrame { get; set; }
    // 0x1700003E
    public T uNumSamplesPerSecond { get; set; }
  }

  // token 0x02000018
  public class AkAudioSourceChangeCallbackInfo
  {
    // 0x040001F3
    System.IntPtr swigCPtr;
    // 0x040001F4
    bool swigCMemOwn;
    // 0x06000748  slot 65535  RVA 0x01EC0600
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000749  slot 65535  RVA 0x01EC0640
    internal static System.IntPtr getCPtr(AkAudioSourceChangeCallbackInfo obj);
    // 0x0600074A  slot 5  RVA 0x01EC068C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600074B  slot 1  RVA 0x01EC072C
    protected virtual void Finalize();
    // 0x0600074C  slot 4  RVA 0x01EC06B4
    public virtual sealed void Dispose();
    // 0x0600074D  slot 6  RVA 0x01EC07A0
    protected virtual void Dispose(bool disposing);
    // 0x0600074E  slot 65535  RVA 0x01EC091C
    public bool get_bOtherAudioPlaying();
    // 0x0600074F  slot 65535  RVA 0x01EC0984
    public void .ctor();
    // 0x1700003F
    public T bOtherAudioPlaying { get; set; }
  }

  // token 0x02000019
  public class AkAuxSendValue
  {
    // 0x040001F5
    System.IntPtr swigCPtr;
    // 0x040001F6
    bool swigCMemOwn;
    // 0x06000750  slot 65535  RVA 0x01EC0BE4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000751  slot 65535  RVA 0x01EC13E4
    internal static System.IntPtr getCPtr(AkAuxSendValue obj);
    // 0x06000752  slot 5  RVA 0x01EC1430
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000753  slot 1  RVA 0x01EC14D0
    protected virtual void Finalize();
    // 0x06000754  slot 4  RVA 0x01EC1458
    public virtual sealed void Dispose();
    // 0x06000755  slot 6  RVA 0x01EC1544
    protected virtual void Dispose(bool disposing);
    // 0x06000756  slot 65535  RVA 0x01EC16C0
    public void set_listenerID(ulong value);
    // 0x06000757  slot 65535  RVA 0x01EC1738
    public ulong get_listenerID();
    // 0x06000758  slot 65535  RVA 0x01EC17A0
    public void set_auxBusID(uint value);
    // 0x06000759  slot 65535  RVA 0x01EC1818
    public uint get_auxBusID();
    // 0x0600075A  slot 65535  RVA 0x01EC1880
    public void set_fControlValue(float value);
    // 0x0600075B  slot 65535  RVA 0x01EC18F8
    public float get_fControlValue();
    // 0x0600075C  slot 65535  RVA 0x01EC1960
    public void Set(ulong listener, uint id, float value);
    // 0x0600075D  slot 65535  RVA 0x01EC19F0
    public bool IsSame(ulong listener, uint id);
    // 0x0600075E  slot 65535  RVA 0x01EC1A70
    public void Set(UnityEngine.GameObject listener, uint id, float value);
    // 0x0600075F  slot 65535  RVA 0x01EC1B80
    public bool IsSame(UnityEngine.GameObject listener, uint id);
    // 0x06000760  slot 65535  RVA 0x01EC1C10
    public static int GetSizeOf();
    // 0x17000040
    public T listenerID { get; set; }
    // 0x17000041
    public T auxBusID { get; set; }
    // 0x17000042
    public T fControlValue { get; set; }
  }

  // token 0x0200001A
  public class AkBankCallbackInfo
  {
    // 0x040001F7
    System.IntPtr swigCPtr;
    // 0x040001F8
    bool swigCMemOwn;
    // 0x06000761  slot 65535  RVA 0x01EC1C6C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000762  slot 65535  RVA 0x01EC1CAC
    internal static System.IntPtr getCPtr(AkBankCallbackInfo obj);
    // 0x06000763  slot 5  RVA 0x01EC1CF8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000764  slot 1  RVA 0x01EC1D98
    protected virtual void Finalize();
    // 0x06000765  slot 4  RVA 0x01EC1D20
    public virtual sealed void Dispose();
    // 0x06000766  slot 6  RVA 0x01EC1E0C
    protected virtual void Dispose(bool disposing);
    // 0x06000767  slot 65535  RVA 0x01EC1F88
    public uint get_bankID();
    // 0x06000768  slot 65535  RVA 0x01EC1FF0
    public System.IntPtr get_inMemoryBankPtr();
    // 0x06000769  slot 65535  RVA 0x01EC2058
    public AKRESULT get_loadResult();
    // 0x0600076A  slot 65535  RVA 0x01EC20C0
    public void .ctor();
    // 0x17000043
    public T bankID { get; set; }
    // 0x17000044
    public T inMemoryBankPtr { get; set; }
    // 0x17000045
    public T loadResult { get; set; }
  }

  // token 0x0200001B
  public sealed enum AkBankContent
  {
    // 0x040001F9
    int value__;
    // 0x040001FA
    AkBankContent AkBankContent_StructureOnly;
    // 0x040001FB
    AkBankContent AkBankContent_All;
  }

  // token 0x0200001C
  public class AkBehavioralPositioningData
  {
    // 0x040001FC
    System.IntPtr swigCPtr;
    // 0x040001FD
    bool swigCMemOwn;
    // 0x0600076B  slot 65535  RVA 0x01EC5610
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600076C  slot 65535  RVA 0x01EC5650
    internal static System.IntPtr getCPtr(AkBehavioralPositioningData obj);
    // 0x0600076D  slot 5  RVA 0x01EC569C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600076E  slot 1  RVA 0x01EC573C
    protected virtual void Finalize();
    // 0x0600076F  slot 4  RVA 0x01EC56C4
    public virtual sealed void Dispose();
    // 0x06000770  slot 6  RVA 0x01EC57B0
    protected virtual void Dispose(bool disposing);
    // 0x06000771  slot 65535  RVA 0x01EC592C
    public void .ctor();
    // 0x06000772  slot 65535  RVA 0x01EC59AC
    public void set_center(float value);
    // 0x06000773  slot 65535  RVA 0x01EC5A24
    public float get_center();
    // 0x06000774  slot 65535  RVA 0x01EC5A8C
    public void set_panLR(float value);
    // 0x06000775  slot 65535  RVA 0x01EC5B04
    public float get_panLR();
    // 0x06000776  slot 65535  RVA 0x01EC5B6C
    public void set_panBF(float value);
    // 0x06000777  slot 65535  RVA 0x01EC5BE4
    public float get_panBF();
    // 0x06000778  slot 65535  RVA 0x01EC5C4C
    public void set_panDU(float value);
    // 0x06000779  slot 65535  RVA 0x01EC5CC4
    public float get_panDU();
    // 0x0600077A  slot 65535  RVA 0x01EC5D2C
    public void set_panSpatMix(float value);
    // 0x0600077B  slot 65535  RVA 0x01EC5DA4
    public float get_panSpatMix();
    // 0x0600077C  slot 65535  RVA 0x01EC5E0C
    public void set_spatMode(Ak3DSpatializationMode value);
    // 0x0600077D  slot 65535  RVA 0x01EC5E84
    public Ak3DSpatializationMode get_spatMode();
    // 0x0600077E  slot 65535  RVA 0x01EC5EEC
    public void set_panType(AkSpeakerPanningType value);
    // 0x0600077F  slot 65535  RVA 0x01EC5F64
    public AkSpeakerPanningType get_panType();
    // 0x06000780  slot 65535  RVA 0x01EC5FCC
    public void set_enableHeightSpread(bool value);
    // 0x06000781  slot 65535  RVA 0x01EC6044
    public bool get_enableHeightSpread();
    // 0x17000046
    public T center { get; set; }
    // 0x17000047
    public T panLR { get; set; }
    // 0x17000048
    public TProcessor panBF { get; set; }
    // 0x17000049
    public FieldType panDU { get; set; }
    // 0x1700004A
    public ReturnType panSpatMix { get; set; }
    // 0x1700004B
    public FieldType spatMode { get; set; }
    // 0x1700004C
    public FieldType panType { get; set; }
    // 0x1700004D
    public ReturnType enableHeightSpread { get; set; }
  }

  // token 0x0200001D
  public sealed enum AkBusHierarchyFlags
  {
    // 0x040001FE
    int value__;
    // 0x040001FF
    AkBusHierarchyFlags AkBusHierarchy_Primary;
    // 0x04000200
    AkBusHierarchyFlags AkBusHierarchy_Secondary;
    // 0x04000201
    AkBusHierarchyFlags AkBusHierarchy_IsMaster;
  }

  // token 0x0200001E
  public class AkCallbackInfo
  {
    // 0x04000202
    System.IntPtr swigCPtr;
    // 0x04000203
    bool swigCMemOwn;
    // 0x06000782  slot 65535  RVA 0x01EC60AC
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000783  slot 65535  RVA 0x01EC60EC
    internal static System.IntPtr getCPtr(AkCallbackInfo obj);
    // 0x06000784  slot 5  RVA 0x01EC6138
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000785  slot 1  RVA 0x01EC61D8
    protected virtual void Finalize();
    // 0x06000786  slot 4  RVA 0x01EC6160
    public virtual sealed void Dispose();
    // 0x06000787  slot 6  RVA 0x01EC624C
    protected virtual void Dispose(bool disposing);
    // 0x06000788  slot 65535  RVA 0x01EC63C8
    public System.IntPtr get_pCookie();
    // 0x06000789  slot 65535  RVA 0x01EC6430
    public ulong get_gameObjID();
    // 0x0600078A  slot 65535  RVA 0x01EC6498
    public void .ctor();
    // 0x1700004E
    public T pCookie { get; set; }
    // 0x1700004F
    public T gameObjID { get; set; }
  }

  // token 0x0200001F
  public class AkCallbackSerializer
  {
    // 0x04000204
    System.IntPtr swigCPtr;
    // 0x04000205
    bool swigCMemOwn;
    // 0x0600078B  slot 65535  RVA 0x01EC8838
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600078C  slot 65535  RVA 0x01EC8878
    internal static System.IntPtr getCPtr(AkCallbackSerializer obj);
    // 0x0600078D  slot 5  RVA 0x01EC88C4
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600078E  slot 1  RVA 0x01EC8964
    protected virtual void Finalize();
    // 0x0600078F  slot 4  RVA 0x01EC88EC
    public virtual sealed void Dispose();
    // 0x06000790  slot 6  RVA 0x01EC89D8
    protected virtual void Dispose(bool disposing);
    // 0x06000791  slot 65535  RVA 0x01EC6F54
    public static AKRESULT Init();
    // 0x06000792  slot 65535  RVA 0x01EC6FB4
    public static void Term();
    // 0x06000793  slot 65535  RVA 0x01EC7DEC
    public static System.IntPtr Lock();
    // 0x06000794  slot 65535  RVA 0x01EC808C
    public static void Unlock();
    // 0x06000795  slot 65535  RVA 0x01EC7090
    public static void SetLocalOutput(uint in_uErrorLevel);
    // 0x06000796  slot 65535  RVA 0x01EC8B54
    public static AKRESULT AudioSourceChangeCallbackFunc(bool in_bOtherAudioPlaying, object in_pCookie);
    // 0x06000797  slot 65535  RVA 0x01EC8BF4
    public void .ctor();
  }

  // token 0x02000020
  public sealed enum AkCallbackType
  {
    // 0x04000206
    int value__;
    // 0x04000207
    AkCallbackType AK_EndOfEvent;
    // 0x04000208
    AkCallbackType AK_EndOfDynamicSequenceItem;
    // 0x04000209
    AkCallbackType AK_Marker;
    // 0x0400020A
    AkCallbackType AK_Duration;
    // 0x0400020B
    AkCallbackType AK_SpeakerVolumeMatrix;
    // 0x0400020C
    AkCallbackType AK_Starvation;
    // 0x0400020D
    AkCallbackType AK_MusicPlaylistSelect;
    // 0x0400020E
    AkCallbackType AK_MusicPlayStarted;
    // 0x0400020F
    AkCallbackType AK_MusicSyncBeat;
    // 0x04000210
    AkCallbackType AK_MusicSyncBar;
    // 0x04000211
    AkCallbackType AK_MusicSyncEntry;
    // 0x04000212
    AkCallbackType AK_MusicSyncExit;
    // 0x04000213
    AkCallbackType AK_MusicSyncGrid;
    // 0x04000214
    AkCallbackType AK_MusicSyncUserCue;
    // 0x04000215
    AkCallbackType AK_MusicSyncPoint;
    // 0x04000216
    AkCallbackType AK_MusicSyncAll;
    // 0x04000217
    AkCallbackType AK_MIDIEvent;
    // 0x04000218
    AkCallbackType AK_CallbackBits;
    // 0x04000219
    AkCallbackType AK_EnableGetSourcePlayPosition;
    // 0x0400021A
    AkCallbackType AK_EnableGetMusicPlayPosition;
    // 0x0400021B
    AkCallbackType AK_EnableGetSourceStreamBuffering;
    // 0x0400021C
    AkCallbackType AK_Monitoring;
    // 0x0400021D
    AkCallbackType AK_Bank;
    // 0x0400021E
    AkCallbackType AK_AudioInterruption;
    // 0x0400021F
    AkCallbackType AK_AudioSourceChange;
  }

  // token 0x02000021
  public class AkChannelConfig
  {
    // 0x04000220
    System.IntPtr swigCPtr;
    // 0x04000221
    bool swigCMemOwn;
    // 0x06000798  slot 65535  RVA 0x01EBC9FC
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000799  slot 65535  RVA 0x01EBC8EC
    internal static System.IntPtr getCPtr(AkChannelConfig obj);
    // 0x0600079A  slot 5  RVA 0x01EC8C74
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600079B  slot 1  RVA 0x01EC8D14
    protected virtual void Finalize();
    // 0x0600079C  slot 4  RVA 0x01EC8C9C
    public virtual sealed void Dispose();
    // 0x0600079D  slot 6  RVA 0x01EC8D88
    protected virtual void Dispose(bool disposing);
    // 0x0600079E  slot 65535  RVA 0x01EC8F04
    public void set_uNumChannels(uint value);
    // 0x0600079F  slot 65535  RVA 0x01EC8F7C
    public uint get_uNumChannels();
    // 0x060007A0  slot 65535  RVA 0x01EC8FE4
    public void set_eConfigType(uint value);
    // 0x060007A1  slot 65535  RVA 0x01EC905C
    public uint get_eConfigType();
    // 0x060007A2  slot 65535  RVA 0x01EC90C4
    public void set_uChannelMask(uint value);
    // 0x060007A3  slot 65535  RVA 0x01EC913C
    public uint get_uChannelMask();
    // 0x060007A4  slot 65535  RVA 0x01EC91A4
    public static AkChannelConfig Standard(uint in_uChannelMask);
    // 0x060007A5  slot 65535  RVA 0x01EC924C
    public static AkChannelConfig Anonymous(uint in_uNumChannels);
    // 0x060007A6  slot 65535  RVA 0x01EC92F4
    public static AkChannelConfig Ambisonic(uint in_uNumChannels);
    // 0x060007A7  slot 65535  RVA 0x01EC939C
    public static AkChannelConfig Object();
    // 0x060007A8  slot 65535  RVA 0x01EC943C
    public void .ctor();
    // 0x060007A9  slot 65535  RVA 0x01EC94BC
    public void .ctor(uint in_uNumChannels, uint in_uChannelMask);
    // 0x060007AA  slot 65535  RVA 0x01EC9554
    public void Clear();
    // 0x060007AB  slot 65535  RVA 0x01EC95BC
    public void SetStandard(uint in_uChannelMask);
    // 0x060007AC  slot 65535  RVA 0x01EC9634
    public void SetStandardOrAnonymous(uint in_uNumChannels, uint in_uChannelMask);
    // 0x060007AD  slot 65535  RVA 0x01EC96B4
    public void SetAnonymous(uint in_uNumChannels);
    // 0x060007AE  slot 65535  RVA 0x01EC972C
    public void SetAmbisonic(uint in_uNumChannels);
    // 0x060007AF  slot 65535  RVA 0x01EC97A4
    public void SetObject();
    // 0x060007B0  slot 65535  RVA 0x01EC980C
    public void SetSameAsMainMix();
    // 0x060007B1  slot 65535  RVA 0x01EC9874
    public void SetSameAsPassthrough();
    // 0x060007B2  slot 65535  RVA 0x01EC98DC
    public bool IsValid();
    // 0x060007B3  slot 65535  RVA 0x01EC9944
    public uint Serialize();
    // 0x060007B4  slot 65535  RVA 0x01EC99AC
    public void Deserialize(uint in_uChannelConfig);
    // 0x060007B5  slot 65535  RVA 0x01EC9A24
    public AkChannelConfig RemoveLFE();
    // 0x060007B6  slot 65535  RVA 0x01EC9AD0
    public AkChannelConfig RemoveCenter();
    // 0x17000050
    public T uNumChannels { get; set; }
    // 0x17000051
    public T eConfigType { get; set; }
    // 0x17000052
    public T uChannelMask { get; set; }
  }

  // token 0x02000022
  public sealed enum AkChannelConfigType
  {
    // 0x04000222
    int value__;
    // 0x04000223
    AkChannelConfigType AK_ChannelConfigType_Anonymous;
    // 0x04000224
    AkChannelConfigType AK_ChannelConfigType_Standard;
    // 0x04000225
    AkChannelConfigType AK_ChannelConfigType_Ambisonic;
    // 0x04000226
    AkChannelConfigType AK_ChannelConfigType_Objects;
    // 0x04000227
    AkChannelConfigType AK_ChannelConfigType_UseDeviceMain;
    // 0x04000228
    AkChannelConfigType AK_ChannelConfigType_UseDevicePassthrough;
  }

  // token 0x02000023
  public class AkChannelEmitter
  {
    // 0x04000229
    System.IntPtr swigCPtr;
    // 0x0400022A
    bool swigCMemOwn;
    // 0x060007B7  slot 65535  RVA 0x01EC9B7C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060007B8  slot 65535  RVA 0x01EC9BBC
    internal static System.IntPtr getCPtr(AkChannelEmitter obj);
    // 0x060007B9  slot 5  RVA 0x01EC9C08
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060007BA  slot 1  RVA 0x01EC9CA8
    protected virtual void Finalize();
    // 0x060007BB  slot 4  RVA 0x01EC9C30
    public virtual sealed void Dispose();
    // 0x060007BC  slot 6  RVA 0x01EC9D1C
    protected virtual void Dispose(bool disposing);
    // 0x060007BD  slot 65535  RVA 0x01EC9E98
    public void set_position(AkTransform value);
    // 0x060007BE  slot 65535  RVA 0x01EC9F24
    public AkTransform get_position();
    // 0x060007BF  slot 65535  RVA 0x01EC9FE8
    public void set_uInputChannels(uint value);
    // 0x060007C0  slot 65535  RVA 0x01ECA060
    public uint get_uInputChannels();
    // 0x17000053
    public T position { get; set; }
    // 0x17000054
    public T uInputChannels { get; set; }
  }

  // token 0x02000024
  public sealed enum AkChannelOrdering
  {
    // 0x0400022B
    int value__;
    // 0x0400022C
    AkChannelOrdering ChannelOrdering_Standard;
    // 0x0400022D
    AkChannelOrdering ChannelOrdering_RunTime;
  }

  // token 0x02000025
  public sealed enum AkConnectionType
  {
    // 0x0400022E
    int value__;
    // 0x0400022F
    AkConnectionType ConnectionType_Direct;
    // 0x04000230
    AkConnectionType ConnectionType_GameDefSend;
    // 0x04000231
    AkConnectionType ConnectionType_UserDefSend;
    // 0x04000232
    AkConnectionType ConnectionType_ReflectionsSend;
  }

  // token 0x02000026
  public sealed enum AkCurveInterpolation
  {
    // 0x04000233
    int value__;
    // 0x04000234
    AkCurveInterpolation AkCurveInterpolation_Log3;
    // 0x04000235
    AkCurveInterpolation AkCurveInterpolation_Sine;
    // 0x04000236
    AkCurveInterpolation AkCurveInterpolation_Log1;
    // 0x04000237
    AkCurveInterpolation AkCurveInterpolation_InvSCurve;
    // 0x04000238
    AkCurveInterpolation AkCurveInterpolation_Linear;
    // 0x04000239
    AkCurveInterpolation AkCurveInterpolation_SCurve;
    // 0x0400023A
    AkCurveInterpolation AkCurveInterpolation_Exp1;
    // 0x0400023B
    AkCurveInterpolation AkCurveInterpolation_SineRecip;
    // 0x0400023C
    AkCurveInterpolation AkCurveInterpolation_Exp3;
    // 0x0400023D
    AkCurveInterpolation AkCurveInterpolation_LastFadeCurve;
    // 0x0400023E
    AkCurveInterpolation AkCurveInterpolation_Constant;
  }

  // token 0x02000027
  public class AkDeviceDescription
  {
    // 0x0400023F
    System.IntPtr swigCPtr;
    // 0x04000240
    bool swigCMemOwn;
    // 0x060007C1  slot 65535  RVA 0x01ECCC34
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060007C2  slot 65535  RVA 0x01ECCC74
    internal static System.IntPtr getCPtr(AkDeviceDescription obj);
    // 0x060007C3  slot 5  RVA 0x01ECCCC0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060007C4  slot 1  RVA 0x01ECCD60
    protected virtual void Finalize();
    // 0x060007C5  slot 4  RVA 0x01ECCCE8
    public virtual sealed void Dispose();
    // 0x060007C6  slot 6  RVA 0x01ECCDD4
    protected virtual void Dispose(bool disposing);
    // 0x060007C7  slot 65535  RVA 0x01ECCF50
    public void set_idDevice(uint value);
    // 0x060007C8  slot 65535  RVA 0x01ECCFC8
    public uint get_idDevice();
    // 0x060007C9  slot 65535  RVA 0x01ECD030
    public void set_deviceName(string value);
    // 0x060007CA  slot 65535  RVA 0x01ECD0A8
    public string get_deviceName();
    // 0x060007CB  slot 65535  RVA 0x01ECD1AC
    public void set_deviceStateMask(AkAudioDeviceState value);
    // 0x060007CC  slot 65535  RVA 0x01ECD224
    public AkAudioDeviceState get_deviceStateMask();
    // 0x060007CD  slot 65535  RVA 0x01ECD28C
    public void set_isDefaultDevice(bool value);
    // 0x060007CE  slot 65535  RVA 0x01ECD304
    public bool get_isDefaultDevice();
    // 0x060007CF  slot 65535  RVA 0x01ECD36C
    public void Clear();
    // 0x060007D0  slot 65535  RVA 0x01ECD3D4
    public static int GetSizeOf();
    // 0x060007D1  slot 65535  RVA 0x01ECD430
    public void Clone(AkDeviceDescription other);
    // 0x060007D2  slot 65535  RVA 0x01ECD4D0
    public void .ctor();
    // 0x17000055
    public T idDevice { get; set; }
    // 0x17000056
    public T deviceName { get; set; }
    // 0x17000057
    public T deviceStateMask { get; set; }
    // 0x17000058
    public ArrayType isDefaultDevice { get; set; }
  }

  // token 0x02000028
  public class AkDeviceSettings
  {
    // 0x04000241
    System.IntPtr swigCPtr;
    // 0x04000242
    bool swigCMemOwn;
    // 0x060007D3  slot 65535  RVA 0x01ECD76C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060007D4  slot 65535  RVA 0x01ECD7AC
    internal static System.IntPtr getCPtr(AkDeviceSettings obj);
    // 0x060007D5  slot 5  RVA 0x01ECD7F8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060007D6  slot 1  RVA 0x01ECD898
    protected virtual void Finalize();
    // 0x060007D7  slot 4  RVA 0x01ECD820
    public virtual sealed void Dispose();
    // 0x060007D8  slot 6  RVA 0x01ECD90C
    protected virtual void Dispose(bool disposing);
    // 0x060007D9  slot 65535  RVA 0x01ECDA88
    public void set_pIOMemory(System.IntPtr value);
    // 0x060007DA  slot 65535  RVA 0x01ECDB00
    public System.IntPtr get_pIOMemory();
    // 0x060007DB  slot 65535  RVA 0x01ECA6C0
    public void set_uIOMemorySize(uint value);
    // 0x060007DC  slot 65535  RVA 0x01ECDB68
    public uint get_uIOMemorySize();
    // 0x060007DD  slot 65535  RVA 0x01ECDBD0
    public void set_uIOMemoryAlignment(uint value);
    // 0x060007DE  slot 65535  RVA 0x01ECDC48
    public uint get_uIOMemoryAlignment();
    // 0x060007DF  slot 65535  RVA 0x01ECDCB0
    public void set_ePoolAttributes(uint value);
    // 0x060007E0  slot 65535  RVA 0x01ECDD28
    public uint get_ePoolAttributes();
    // 0x060007E1  slot 65535  RVA 0x01ECDD90
    public void set_uGranularity(uint value);
    // 0x060007E2  slot 65535  RVA 0x01ECDE08
    public uint get_uGranularity();
    // 0x060007E3  slot 65535  RVA 0x01ECDE70
    public void set_uSchedulerTypeFlags(uint value);
    // 0x060007E4  slot 65535  RVA 0x01ECDEE8
    public uint get_uSchedulerTypeFlags();
    // 0x060007E5  slot 65535  RVA 0x01ECDF50
    public void set_threadProperties(AkThreadProperties value);
    // 0x060007E6  slot 65535  RVA 0x01ECDFDC
    public AkThreadProperties get_threadProperties();
    // 0x060007E7  slot 65535  RVA 0x01ECA738
    public void set_fTargetAutoStmBufferLength(float value);
    // 0x060007E8  slot 65535  RVA 0x01ECE0A0
    public float get_fTargetAutoStmBufferLength();
    // 0x060007E9  slot 65535  RVA 0x01ECE108
    public void set_uMaxConcurrentIO(uint value);
    // 0x060007EA  slot 65535  RVA 0x01ECE180
    public uint get_uMaxConcurrentIO();
    // 0x060007EB  slot 65535  RVA 0x01ECA7B0
    public void set_bUseStreamCache(bool value);
    // 0x060007EC  slot 65535  RVA 0x01ECE1E8
    public bool get_bUseStreamCache();
    // 0x060007ED  slot 65535  RVA 0x01ECA828
    public void set_uMaxCachePinnedBytes(uint value);
    // 0x060007EE  slot 65535  RVA 0x01ECE250
    public uint get_uMaxCachePinnedBytes();
    // 0x17000059
    public T pIOMemory { get; set; }
    // 0x1700005A
    public T uIOMemorySize { get; set; }
    // 0x1700005B
    public T uIOMemoryAlignment { get; set; }
    // 0x1700005C
    public ArrayType ePoolAttributes { get; set; }
    // 0x1700005D
    public ReturnType uGranularity { get; set; }
    // 0x1700005E
    public FieldType uSchedulerTypeFlags { get; set; }
    // 0x1700005F
    public FieldType threadProperties { get; set; }
    // 0x17000060
    public ReturnType fTargetAutoStmBufferLength { get; set; }
    // 0x17000061
    public ReturnType uMaxConcurrentIO { get; set; }
    // 0x17000062
    public ReturnType bUseStreamCache { get; set; }
    // 0x17000063
    public T uMaxCachePinnedBytes { get; set; }
  }

  // token 0x02000029
  public class AkDiffractionPathInfo
  {
    // 0x04000243
    System.IntPtr swigCPtr;
    // 0x04000244
    bool swigCMemOwn;
    // 0x04000245
    uint kMaxNodes;
    // 0x060007EF  slot 65535  RVA 0x01ECE2B8
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060007F0  slot 65535  RVA 0x01ECE2F8
    internal static System.IntPtr getCPtr(AkDiffractionPathInfo obj);
    // 0x060007F1  slot 5  RVA 0x01ECE344
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060007F2  slot 1  RVA 0x01ECE3E4
    protected virtual void Finalize();
    // 0x060007F3  slot 4  RVA 0x01ECE36C
    public virtual sealed void Dispose();
    // 0x060007F4  slot 6  RVA 0x01ECE458
    protected virtual void Dispose(bool disposing);
    // 0x060007F5  slot 65535  RVA 0x01ECE5D4
    public void set_emitterPos(UnityEngine.Vector3 value);
    // 0x060007F6  slot 65535  RVA 0x01ECE664
    public UnityEngine.Vector3 get_emitterPos();
    // 0x060007F7  slot 65535  RVA 0x01ECE6CC
    public void set_virtualPos(AkTransform value);
    // 0x060007F8  slot 65535  RVA 0x01ECE758
    public AkTransform get_virtualPos();
    // 0x060007F9  slot 65535  RVA 0x01ECE81C
    public void set_nodeCount(uint value);
    // 0x060007FA  slot 65535  RVA 0x01ECE894
    public uint get_nodeCount();
    // 0x060007FB  slot 65535  RVA 0x01ECE8FC
    public void set_diffraction(float value);
    // 0x060007FC  slot 65535  RVA 0x01ECE974
    public float get_diffraction();
    // 0x060007FD  slot 65535  RVA 0x01ECE9DC
    public void set_transmissionLoss(float value);
    // 0x060007FE  slot 65535  RVA 0x01ECEA54
    public float get_transmissionLoss();
    // 0x060007FF  slot 65535  RVA 0x01ECEABC
    public void set_totLength(float value);
    // 0x06000800  slot 65535  RVA 0x01ECEB34
    public float get_totLength();
    // 0x06000801  slot 65535  RVA 0x01ECEB9C
    public void set_obstructionValue(float value);
    // 0x06000802  slot 65535  RVA 0x01ECEC14
    public float get_obstructionValue();
    // 0x06000803  slot 65535  RVA 0x01ECEC7C
    public static int GetSizeOf();
    // 0x06000804  slot 65535  RVA 0x01ECECD8
    public UnityEngine.Vector3 GetNodes(uint idx);
    // 0x06000805  slot 65535  RVA 0x01ECED50
    public float GetAngles(uint idx);
    // 0x06000806  slot 65535  RVA 0x01ECEDC8
    public ulong GetPortals(uint idx);
    // 0x06000807  slot 65535  RVA 0x01ECEE40
    public ulong GetRooms(uint idx);
    // 0x06000808  slot 65535  RVA 0x01ECEEB8
    public void Clone(AkDiffractionPathInfo other);
    // 0x06000809  slot 65535  RVA 0x01ECEF58
    public void .ctor();
    // 0x17000064
    public T emitterPos { get; set; }
    // 0x17000065
    public T virtualPos { get; set; }
    // 0x17000066
    public T nodeCount { get; set; }
    // 0x17000067
    public ArrayType diffraction { get; set; }
    // 0x17000068
    public ReturnType transmissionLoss { get; set; }
    // 0x17000069
    public FieldType totLength { get; set; }
    // 0x1700006A
    public FieldType obstructionValue { get; set; }
  }

  // token 0x0200002A
  public class AkDurationCallbackInfo : AkEventCallbackInfo
  {
    // 0x04000246
    System.IntPtr swigCPtr;
    // 0x0600080A  slot 65535  RVA 0x01EC8648
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600080B  slot 65535  RVA 0x01ECF190
    internal static System.IntPtr getCPtr(AkDurationCallbackInfo obj);
    // 0x0600080C  slot 5  RVA 0x01ECF1DC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600080D  slot 6  RVA 0x01ECF2E8
    protected virtual void Dispose(bool disposing);
    // 0x0600080E  slot 65535  RVA 0x01ECF604
    public float get_fDuration();
    // 0x0600080F  slot 65535  RVA 0x01ECF66C
    public float get_fEstimatedDuration();
    // 0x06000810  slot 65535  RVA 0x01ECF6D4
    public uint get_audioNodeID();
    // 0x06000811  slot 65535  RVA 0x01ECF73C
    public uint get_mediaID();
    // 0x06000812  slot 65535  RVA 0x01ECF7A4
    public bool get_bStreaming();
    // 0x06000813  slot 65535  RVA 0x01ECF80C
    public void .ctor();
    // 0x1700006B
    public T fDuration { get; set; }
    // 0x1700006C
    public T fEstimatedDuration { get; set; }
    // 0x1700006D
    public T audioNodeID { get; set; }
    // 0x1700006E
    public T mediaID { get; set; }
    // 0x1700006F
    public T bStreaming { get; set; }
  }

  // token 0x0200002B
  public class AkDynamicSequenceItemCallbackInfo : AkCallbackInfo
  {
    // 0x04000247
    System.IntPtr swigCPtr;
    // 0x06000814  slot 65535  RVA 0x01EC8498
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000815  slot 65535  RVA 0x01ECF87C
    internal static System.IntPtr getCPtr(AkDynamicSequenceItemCallbackInfo obj);
    // 0x06000816  slot 5  RVA 0x01ECF8C8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000817  slot 6  RVA 0x01ECF950
    protected virtual void Dispose(bool disposing);
    // 0x06000818  slot 65535  RVA 0x01ECFADC
    public uint get_playingID();
    // 0x06000819  slot 65535  RVA 0x01ECFB44
    public uint get_audioNodeID();
    // 0x0600081A  slot 65535  RVA 0x01ECFBAC
    public System.IntPtr get_pCustomInfo();
    // 0x0600081B  slot 65535  RVA 0x01ECFC14
    public void .ctor();
    // 0x17000070
    public T playingID { get; set; }
    // 0x17000071
    public T audioNodeID { get; set; }
    // 0x17000072
    public T pCustomInfo { get; set; }
  }

  // token 0x0200002C
  public sealed enum AkDynamicSequenceType
  {
    // 0x04000248
    int value__;
    // 0x04000249
    AkDynamicSequenceType DynamicSequenceType_SampleAccurate;
    // 0x0400024A
    AkDynamicSequenceType DynamicSequenceType_NormalTransition;
  }

  // token 0x0200002D
  public class AkEventCallbackInfo : AkCallbackInfo
  {
    // 0x0400024B
    System.IntPtr swigCPtr;
    // 0x0600081C  slot 65535  RVA 0x01EC8400
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600081D  slot 65535  RVA 0x01ECFCB0
    internal static System.IntPtr getCPtr(AkEventCallbackInfo obj);
    // 0x0600081E  slot 5  RVA 0x01ECF260
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600081F  slot 6  RVA 0x01ECF478
    protected virtual void Dispose(bool disposing);
    // 0x06000820  slot 65535  RVA 0x01EBFA98
    public uint get_playingID();
    // 0x06000821  slot 65535  RVA 0x01ECFCFC
    public uint get_eventID();
    // 0x06000822  slot 65535  RVA 0x01ECFD64
    public void .ctor();
    // 0x17000073
    public T playingID { get; set; }
    // 0x17000074
    public T eventID { get; set; }
  }

  // token 0x0200002E
  public class AkExtent
  {
    // 0x0400024C
    System.IntPtr swigCPtr;
    // 0x0400024D
    bool swigCMemOwn;
    // 0x06000823  slot 65535  RVA 0x01ECFDD4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000824  slot 65535  RVA 0x01ECFE14
    internal static System.IntPtr getCPtr(AkExtent obj);
    // 0x06000825  slot 5  RVA 0x01ECFE60
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000826  slot 1  RVA 0x01ECFF00
    protected virtual void Finalize();
    // 0x06000827  slot 4  RVA 0x01ECFE88
    public virtual sealed void Dispose();
    // 0x06000828  slot 6  RVA 0x01ECFF74
    protected virtual void Dispose(bool disposing);
    // 0x06000829  slot 65535  RVA 0x01ED00F0
    public void .ctor();
    // 0x0600082A  slot 65535  RVA 0x01ED0170
    public void .ctor(float in_halfWidth, float in_halfHeight, float in_halfDepth);
    // 0x0600082B  slot 65535  RVA 0x01ED0218
    public void set_halfWidth(float value);
    // 0x0600082C  slot 65535  RVA 0x01ED0290
    public float get_halfWidth();
    // 0x0600082D  slot 65535  RVA 0x01ED02F8
    public void set_halfHeight(float value);
    // 0x0600082E  slot 65535  RVA 0x01ED0370
    public float get_halfHeight();
    // 0x0600082F  slot 65535  RVA 0x01ED03D8
    public void set_halfDepth(float value);
    // 0x06000830  slot 65535  RVA 0x01ED0450
    public float get_halfDepth();
    // 0x17000075
    public T halfWidth { get; set; }
    // 0x17000076
    public T halfHeight { get; set; }
    // 0x17000077
    public ArrayType halfDepth { get; set; }
  }

  // token 0x0200002F
  public class AkExternalSourceInfo
  {
    // 0x0400024E
    System.IntPtr swigCPtr;
    // 0x0400024F
    bool swigCMemOwn;
    // 0x06000831  slot 65535  RVA 0x01ED04B8
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000832  slot 65535  RVA 0x01ED04F8
    internal static System.IntPtr getCPtr(AkExternalSourceInfo obj);
    // 0x06000833  slot 5  RVA 0x01ED0544
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000834  slot 1  RVA 0x01ED05E4
    protected virtual void Finalize();
    // 0x06000835  slot 4  RVA 0x01ED056C
    public virtual sealed void Dispose();
    // 0x06000836  slot 6  RVA 0x01ED0658
    protected virtual void Dispose(bool disposing);
    // 0x06000837  slot 65535  RVA 0x01ED07D4
    public void .ctor();
    // 0x06000838  slot 65535  RVA 0x01ED0854
    public void .ctor(System.IntPtr in_pInMemory, uint in_uiMemorySize, uint in_iExternalSrcCookie, uint in_idCodec);
    // 0x06000839  slot 65535  RVA 0x01ED0904
    public void .ctor(string in_pszFileName, uint in_iExternalSrcCookie, uint in_idCodec);
    // 0x0600083A  slot 65535  RVA 0x01ED09AC
    public void .ctor(uint in_idFile, uint in_iExternalSrcCookie, uint in_idCodec);
    // 0x0600083B  slot 65535  RVA 0x01ED0A54
    public void Clear();
    // 0x0600083C  slot 65535  RVA 0x01ED0ABC
    public void Clone(AkExternalSourceInfo other);
    // 0x0600083D  slot 65535  RVA 0x01ED0B5C
    public static int GetSizeOf();
    // 0x0600083E  slot 65535  RVA 0x01ED0BB8
    public void set_iExternalSrcCookie(uint value);
    // 0x0600083F  slot 65535  RVA 0x01ED0C30
    public uint get_iExternalSrcCookie();
    // 0x06000840  slot 65535  RVA 0x01ED0C98
    public void set_idCodec(uint value);
    // 0x06000841  slot 65535  RVA 0x01ED0D10
    public uint get_idCodec();
    // 0x06000842  slot 65535  RVA 0x01ED0D78
    public void set_szFile(string value);
    // 0x06000843  slot 65535  RVA 0x01ED0DF0
    public string get_szFile();
    // 0x06000844  slot 65535  RVA 0x01ED0E94
    public void set_pInMemory(System.IntPtr value);
    // 0x06000845  slot 65535  RVA 0x01ED0F0C
    public System.IntPtr get_pInMemory();
    // 0x06000846  slot 65535  RVA 0x01ED0F74
    public void set_uiMemorySize(uint value);
    // 0x06000847  slot 65535  RVA 0x01ED0FEC
    public uint get_uiMemorySize();
    // 0x06000848  slot 65535  RVA 0x01ED1054
    public void set_idFile(uint value);
    // 0x06000849  slot 65535  RVA 0x01ED10CC
    public uint get_idFile();
    // 0x17000078
    public FieldType iExternalSrcCookie { get; set; }
    // 0x17000079
    public ReturnType idCodec { get; set; }
    // 0x1700007A
    public FieldType szFile { get; set; }
    // 0x1700007B
    public FieldType pInMemory { get; set; }
    // 0x1700007C
    public ReturnType uiMemorySize { get; set; }
    // 0x1700007D
    public ReturnType idFile { get; set; }
  }

  // token 0x02000030
  public sealed enum AkFloorPlane
  {
    // 0x04000250
    int value__;
    // 0x04000251
    AkFloorPlane AkFloorPlane_XZ;
    // 0x04000252
    AkFloorPlane AkFloorPlane_XY;
    // 0x04000253
    AkFloorPlane AkFloorPlane_YZ;
    // 0x04000254
    AkFloorPlane AkFloorPlane_Default;
  }

  // token 0x02000031
  public sealed enum AkGlobalCallbackLocation
  {
    // 0x04000255
    int value__;
    // 0x04000256
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Register;
    // 0x04000257
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Begin;
    // 0x04000258
    AkGlobalCallbackLocation AkGlobalCallbackLocation_PreProcessMessageQueueForRender;
    // 0x04000259
    AkGlobalCallbackLocation AkGlobalCallbackLocation_PostMessagesProcessed;
    // 0x0400025A
    AkGlobalCallbackLocation AkGlobalCallbackLocation_BeginRender;
    // 0x0400025B
    AkGlobalCallbackLocation AkGlobalCallbackLocation_EndRender;
    // 0x0400025C
    AkGlobalCallbackLocation AkGlobalCallbackLocation_End;
    // 0x0400025D
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Term;
    // 0x0400025E
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Monitor;
    // 0x0400025F
    AkGlobalCallbackLocation AkGlobalCallbackLocation_MonitorRecap;
    // 0x04000260
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Init;
    // 0x04000261
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Suspend;
    // 0x04000262
    AkGlobalCallbackLocation AkGlobalCallbackLocation_WakeupFromSuspend;
    // 0x04000263
    AkGlobalCallbackLocation AkGlobalCallbackLocation_Num;
  }

  // token 0x02000032
  public sealed enum AkGroupType
  {
    // 0x04000264
    int value__;
    // 0x04000265
    AkGroupType AkGroupType_Switch;
    // 0x04000266
    AkGroupType AkGroupType_State;
  }

  // token 0x02000033
  public class AkImageSourceParams
  {
    // 0x04000267
    System.IntPtr swigCPtr;
    // 0x04000268
    bool swigCMemOwn;
    // 0x0600084A  slot 65535  RVA 0x01ED13B8
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600084B  slot 65535  RVA 0x01ED13F8
    internal static System.IntPtr getCPtr(AkImageSourceParams obj);
    // 0x0600084C  slot 5  RVA 0x01ED1444
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600084D  slot 1  RVA 0x01ED14E4
    protected virtual void Finalize();
    // 0x0600084E  slot 4  RVA 0x01ED146C
    public virtual sealed void Dispose();
    // 0x0600084F  slot 6  RVA 0x01ED1558
    protected virtual void Dispose(bool disposing);
    // 0x06000850  slot 65535  RVA 0x01ED16D4
    public void .ctor();
    // 0x06000851  slot 65535  RVA 0x01ED1754
    public void .ctor(UnityEngine.Vector3 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel);
    // 0x06000852  slot 65535  RVA 0x01ED1814
    public void set_sourcePosition(UnityEngine.Vector3 value);
    // 0x06000853  slot 65535  RVA 0x01ED18A4
    public UnityEngine.Vector3 get_sourcePosition();
    // 0x06000854  slot 65535  RVA 0x01ED190C
    public void set_fDistanceScalingFactor(float value);
    // 0x06000855  slot 65535  RVA 0x01ED1984
    public float get_fDistanceScalingFactor();
    // 0x06000856  slot 65535  RVA 0x01ED19EC
    public void set_fLevel(float value);
    // 0x06000857  slot 65535  RVA 0x01ED1A64
    public float get_fLevel();
    // 0x06000858  slot 65535  RVA 0x01ED1ACC
    public void set_fDiffraction(float value);
    // 0x06000859  slot 65535  RVA 0x01ED1B44
    public float get_fDiffraction();
    // 0x0600085A  slot 65535  RVA 0x01ED1BAC
    public void set_uDiffractionEmitterSide(byte value);
    // 0x0600085B  slot 65535  RVA 0x01ED1C24
    public byte get_uDiffractionEmitterSide();
    // 0x0600085C  slot 65535  RVA 0x01ED1C8C
    public void set_uDiffractionListenerSide(byte value);
    // 0x0600085D  slot 65535  RVA 0x01ED1D04
    public byte get_uDiffractionListenerSide();
    // 0x1700007E
    public T sourcePosition { get; set; }
    // 0x1700007F
    public T fDistanceScalingFactor { get; set; }
    // 0x17000080
    public ArrayType fLevel { get; set; }
    // 0x17000081
    public ReturnType fDiffraction { get; set; }
    // 0x17000082
    public FieldType uDiffractionEmitterSide { get; set; }
    // 0x17000083
    public FieldType uDiffractionListenerSide { get; set; }
  }

  // token 0x02000034
  public class AkImageSourceSettings
  {
    // 0x04000269
    System.IntPtr swigCPtr;
    // 0x0400026A
    bool swigCMemOwn;
    // 0x0600085E  slot 65535  RVA 0x01ED1D6C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600085F  slot 65535  RVA 0x01ED1DAC
    internal static System.IntPtr getCPtr(AkImageSourceSettings obj);
    // 0x06000860  slot 5  RVA 0x01ED1DF8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000861  slot 1  RVA 0x01ED1E98
    protected virtual void Finalize();
    // 0x06000862  slot 4  RVA 0x01ED1E20
    public virtual sealed void Dispose();
    // 0x06000863  slot 6  RVA 0x01ED1F0C
    protected virtual void Dispose(bool disposing);
    // 0x06000864  slot 65535  RVA 0x01ED2088
    public void .ctor();
    // 0x06000865  slot 65535  RVA 0x01ED2108
    public void .ctor(UnityEngine.Vector3 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel);
    // 0x06000866  slot 65535  RVA 0x01ED21C8
    public void SetOneTexture(uint in_texture);
    // 0x06000867  slot 65535  RVA 0x01ED2240
    public void SetName(string in_pName);
    // 0x06000868  slot 65535  RVA 0x01ED22B8
    public void set_params_(AkImageSourceParams value);
    // 0x06000869  slot 65535  RVA 0x01ED2358
    public AkImageSourceParams get_params_();
    // 0x17000084
    public T params_ { get; set; }
  }

  // token 0x02000035
  public class AkInitSettings
  {
    // 0x0400026B
    System.IntPtr swigCPtr;
    // 0x0400026C
    bool swigCMemOwn;
    // 0x0600086A  slot 65535  RVA 0x01ED241C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600086B  slot 65535  RVA 0x01ED245C
    internal static System.IntPtr getCPtr(AkInitSettings obj);
    // 0x0600086C  slot 5  RVA 0x01ED24A8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600086D  slot 1  RVA 0x01ED2548
    protected virtual void Finalize();
    // 0x0600086E  slot 4  RVA 0x01ED24D0
    public virtual sealed void Dispose();
    // 0x0600086F  slot 6  RVA 0x01ED25BC
    protected virtual void Dispose(bool disposing);
    // 0x06000870  slot 65535  RVA 0x01ECBF54
    public void set_uMaxNumPaths(uint value);
    // 0x06000871  slot 65535  RVA 0x01ED2738
    public uint get_uMaxNumPaths();
    // 0x06000872  slot 65535  RVA 0x01ECBFCC
    public void set_uCommandQueueSize(uint value);
    // 0x06000873  slot 65535  RVA 0x01ED27A0
    public uint get_uCommandQueueSize();
    // 0x06000874  slot 65535  RVA 0x01ECA90C
    public void set_bEnableGameSyncPreparation(bool value);
    // 0x06000875  slot 65535  RVA 0x01ED2808
    public bool get_bEnableGameSyncPreparation();
    // 0x06000876  slot 65535  RVA 0x01ECA984
    public void set_uContinuousPlaybackLookAhead(uint value);
    // 0x06000877  slot 65535  RVA 0x01ED2870
    public uint get_uContinuousPlaybackLookAhead();
    // 0x06000878  slot 65535  RVA 0x01ECC044
    public void set_uNumSamplesPerFrame(uint value);
    // 0x06000879  slot 65535  RVA 0x01ED28D8
    public uint get_uNumSamplesPerFrame();
    // 0x0600087A  slot 65535  RVA 0x01ECA9FC
    public void set_uMonitorQueuePoolSize(uint value);
    // 0x0600087B  slot 65535  RVA 0x01ED2940
    public uint get_uMonitorQueuePoolSize();
    // 0x0600087C  slot 65535  RVA 0x01ED29A8
    public void set_settingsMainOutput(AkOutputSettings value);
    // 0x0600087D  slot 65535  RVA 0x01ECC0BC
    public AkOutputSettings get_settingsMainOutput();
    // 0x0600087E  slot 65535  RVA 0x01ECAA74
    public void set_uMaxHardwareTimeoutMs(uint value);
    // 0x0600087F  slot 65535  RVA 0x01ED2AD4
    public uint get_uMaxHardwareTimeoutMs();
    // 0x06000880  slot 65535  RVA 0x01ED2B3C
    public void set_bUseSoundBankMgrThread(bool value);
    // 0x06000881  slot 65535  RVA 0x01ED2BB4
    public bool get_bUseSoundBankMgrThread();
    // 0x06000882  slot 65535  RVA 0x01ED2C1C
    public void set_bUseLEngineThread(bool value);
    // 0x06000883  slot 65535  RVA 0x01ED2C94
    public bool get_bUseLEngineThread();
    // 0x06000884  slot 65535  RVA 0x01ECC180
    public void set_szPluginDLLPath(string value);
    // 0x06000885  slot 65535  RVA 0x01ECC1F8
    public string get_szPluginDLLPath();
    // 0x06000886  slot 65535  RVA 0x01ED2CFC
    public void set_eFloorPlane(AkFloorPlane value);
    // 0x06000887  slot 65535  RVA 0x01ED2D74
    public AkFloorPlane get_eFloorPlane();
    // 0x06000888  slot 65535  RVA 0x01ED2DDC
    public void set_fGameUnitsToMeters(float value);
    // 0x06000889  slot 65535  RVA 0x01ED2E54
    public float get_fGameUnitsToMeters();
    // 0x0600088A  slot 65535  RVA 0x01ED2EBC
    public void set_uBankReadBufferSize(uint value);
    // 0x0600088B  slot 65535  RVA 0x01ED2F34
    public uint get_uBankReadBufferSize();
    // 0x0600088C  slot 65535  RVA 0x01ECAB64
    public void set_fDebugOutOfRangeLimit(float value);
    // 0x0600088D  slot 65535  RVA 0x01ED2F9C
    public float get_fDebugOutOfRangeLimit();
    // 0x0600088E  slot 65535  RVA 0x01ECAAEC
    public void set_bDebugOutOfRangeCheckEnabled(bool value);
    // 0x0600088F  slot 65535  RVA 0x01ED3004
    public bool get_bDebugOutOfRangeCheckEnabled();
    // 0x17000085
    public T uMaxNumPaths { get; set; }
    // 0x17000086
    public T uCommandQueueSize { get; set; }
    // 0x17000087
    public T bEnableGameSyncPreparation { get; set; }
    // 0x17000088
    public ArrayType uContinuousPlaybackLookAhead { get; set; }
    // 0x17000089
    public ReturnType uNumSamplesPerFrame { get; set; }
    // 0x1700008A
    public FieldType uMonitorQueuePoolSize { get; set; }
    // 0x1700008B
    public FieldType settingsMainOutput { get; set; }
    // 0x1700008C
    public ReturnType uMaxHardwareTimeoutMs { get; set; }
    // 0x1700008D
    public ReturnType bUseSoundBankMgrThread { get; set; }
    // 0x1700008E
    public ReturnType bUseLEngineThread { get; set; }
    // 0x1700008F
    public T szPluginDLLPath { get; set; }
    // 0x17000090
    public FieldType eFloorPlane { get; set; }
    // 0x17000091
    public FieldType fGameUnitsToMeters { get; set; }
    // 0x17000092
    public U uBankReadBufferSize { get; set; }
    // 0x17000093
    public T fDebugOutOfRangeLimit { get; set; }
    // 0x17000094
    public T bDebugOutOfRangeCheckEnabled { get; set; }
  }

  // token 0x02000036
  public class AkInitializationSettings
  {
    // 0x0400026D
    System.IntPtr swigCPtr;
    // 0x0400026E
    bool swigCMemOwn;
    // 0x06000890  slot 65535  RVA 0x01ED306C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000891  slot 65535  RVA 0x01ED30AC
    internal static System.IntPtr getCPtr(AkInitializationSettings obj);
    // 0x06000892  slot 5  RVA 0x01ED30F8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000893  slot 1  RVA 0x01ED3198
    protected virtual void Finalize();
    // 0x06000894  slot 4  RVA 0x01ED3120
    public virtual sealed void Dispose();
    // 0x06000895  slot 6  RVA 0x01ED320C
    protected virtual void Dispose(bool disposing);
    // 0x06000896  slot 65535  RVA 0x01EC532C
    public void .ctor();
    // 0x06000897  slot 65535  RVA 0x01ED3388
    public void set_streamMgrSettings(AkStreamMgrSettings value);
    // 0x06000898  slot 65535  RVA 0x01ECB638
    public AkStreamMgrSettings get_streamMgrSettings();
    // 0x06000899  slot 65535  RVA 0x01ED3414
    public void set_deviceSettings(AkDeviceSettings value);
    // 0x0600089A  slot 65535  RVA 0x01ECB574
    public AkDeviceSettings get_deviceSettings();
    // 0x0600089B  slot 65535  RVA 0x01ED34B4
    public void set_initSettings(AkInitSettings value);
    // 0x0600089C  slot 65535  RVA 0x01ECB700
    public AkInitSettings get_initSettings();
    // 0x0600089D  slot 65535  RVA 0x01ED3554
    public void set_platformSettings(AkPlatformInitSettings value);
    // 0x0600089E  slot 65535  RVA 0x01ECB7C4
    public AkPlatformInitSettings get_platformSettings();
    // 0x0600089F  slot 65535  RVA 0x01ED3680
    public void set_musicSettings(AkMusicSettings value);
    // 0x060008A0  slot 65535  RVA 0x01ECB888
    public AkMusicSettings get_musicSettings();
    // 0x060008A1  slot 65535  RVA 0x01ED37AC
    public void set_unityPlatformSpecificSettings(AkUnityPlatformSpecificSettings value);
    // 0x060008A2  slot 65535  RVA 0x01ECB968
    public AkUnityPlatformSpecificSettings get_unityPlatformSpecificSettings();
    // 0x060008A3  slot 65535  RVA 0x01ECBA2C
    public void set_useAsyncOpen(bool value);
    // 0x060008A4  slot 65535  RVA 0x01ED3838
    public bool get_useAsyncOpen();
    // 0x060008A5  slot 65535  RVA 0x01ECBAA4
    public void set_uMemAllocationSizeLimit(uint value);
    // 0x060008A6  slot 65535  RVA 0x01ED38A0
    public uint get_uMemAllocationSizeLimit();
    // 0x060008A7  slot 65535  RVA 0x01ECBB1C
    public void set_uMemDebugLevel(uint value);
    // 0x060008A8  slot 65535  RVA 0x01ED3908
    public uint get_uMemDebugLevel();
    // 0x17000095
    public T streamMgrSettings { get; set; }
    // 0x17000096
    public T deviceSettings { get; set; }
    // 0x17000097
    public TProcessor initSettings { get; set; }
    // 0x17000098
    public FieldType platformSettings { get; set; }
    // 0x17000099
    public ReturnType musicSettings { get; set; }
    // 0x1700009A
    public FieldType unityPlatformSpecificSettings { get; set; }
    // 0x1700009B
    public FieldType useAsyncOpen { get; set; }
    // 0x1700009C
    public ReturnType uMemAllocationSizeLimit { get; set; }
    // 0x1700009D
    public ReturnType uMemDebugLevel { get; set; }
  }

  // token 0x02000037
  public class AkIterator
  {
    // 0x0400026F
    System.IntPtr swigCPtr;
    // 0x04000270
    bool swigCMemOwn;
    // 0x060008A9  slot 65535  RVA 0x01ED3970
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060008AA  slot 65535  RVA 0x01ED39B0
    internal static System.IntPtr getCPtr(AkIterator obj);
    // 0x060008AB  slot 5  RVA 0x01ED39FC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060008AC  slot 1  RVA 0x01ED3A9C
    protected virtual void Finalize();
    // 0x060008AD  slot 4  RVA 0x01ED3A24
    public virtual sealed void Dispose();
    // 0x060008AE  slot 6  RVA 0x01ED3B10
    protected virtual void Dispose(bool disposing);
    // 0x060008AF  slot 65535  RVA 0x01ED3C8C
    public void set_pItem(AkPlaylistItem value);
    // 0x060008B0  slot 65535  RVA 0x01ED3D78
    public AkPlaylistItem get_pItem();
    // 0x060008B1  slot 65535  RVA 0x01ED3E7C
    public AkIterator NextIter();
    // 0x060008B2  slot 65535  RVA 0x01ED3F24
    public AkIterator PrevIter();
    // 0x060008B3  slot 65535  RVA 0x01ED3FCC
    public AkPlaylistItem GetItem();
    // 0x060008B4  slot 65535  RVA 0x01ED4074
    public bool IsEqualTo(AkIterator in_rOp);
    // 0x060008B5  slot 65535  RVA 0x01ED4114
    public bool IsDifferentFrom(AkIterator in_rOp);
    // 0x060008B6  slot 65535  RVA 0x01ED41B4
    public void .ctor();
    // 0x1700009E
    public T pItem { get; set; }
  }

  // token 0x02000038
  public sealed enum AkMIDICcTypes
  {
    // 0x04000271
    int value__;
    // 0x04000272
    AkMIDICcTypes BANK_SELECT_COARSE;
    // 0x04000273
    AkMIDICcTypes MOD_WHEEL_COARSE;
    // 0x04000274
    AkMIDICcTypes BREATH_CTRL_COARSE;
    // 0x04000275
    AkMIDICcTypes CTRL_3_COARSE;
    // 0x04000276
    AkMIDICcTypes FOOT_PEDAL_COARSE;
    // 0x04000277
    AkMIDICcTypes PORTAMENTO_COARSE;
    // 0x04000278
    AkMIDICcTypes DATA_ENTRY_COARSE;
    // 0x04000279
    AkMIDICcTypes VOLUME_COARSE;
    // 0x0400027A
    AkMIDICcTypes BALANCE_COARSE;
    // 0x0400027B
    AkMIDICcTypes CTRL_9_COARSE;
    // 0x0400027C
    AkMIDICcTypes PAN_POSITION_COARSE;
    // 0x0400027D
    AkMIDICcTypes EXPRESSION_COARSE;
    // 0x0400027E
    AkMIDICcTypes EFFECT_CTRL_1_COARSE;
    // 0x0400027F
    AkMIDICcTypes EFFECT_CTRL_2_COARSE;
    // 0x04000280
    AkMIDICcTypes CTRL_14_COARSE;
    // 0x04000281
    AkMIDICcTypes CTRL_15_COARSE;
    // 0x04000282
    AkMIDICcTypes GEN_SLIDER_1;
    // 0x04000283
    AkMIDICcTypes GEN_SLIDER_2;
    // 0x04000284
    AkMIDICcTypes GEN_SLIDER_3;
    // 0x04000285
    AkMIDICcTypes GEN_SLIDER_4;
    // 0x04000286
    AkMIDICcTypes CTRL_20_COARSE;
    // 0x04000287
    AkMIDICcTypes CTRL_21_COARSE;
    // 0x04000288
    AkMIDICcTypes CTRL_22_COARSE;
    // 0x04000289
    AkMIDICcTypes CTRL_23_COARSE;
    // 0x0400028A
    AkMIDICcTypes CTRL_24_COARSE;
    // 0x0400028B
    AkMIDICcTypes CTRL_25_COARSE;
    // 0x0400028C
    AkMIDICcTypes CTRL_26_COARSE;
    // 0x0400028D
    AkMIDICcTypes CTRL_27_COARSE;
    // 0x0400028E
    AkMIDICcTypes CTRL_28_COARSE;
    // 0x0400028F
    AkMIDICcTypes CTRL_29_COARSE;
    // 0x04000290
    AkMIDICcTypes CTRL_30_COARSE;
    // 0x04000291
    AkMIDICcTypes CTRL_31_COARSE;
    // 0x04000292
    AkMIDICcTypes BANK_SELECT_FINE;
    // 0x04000293
    AkMIDICcTypes MOD_WHEEL_FINE;
    // 0x04000294
    AkMIDICcTypes BREATH_CTRL_FINE;
    // 0x04000295
    AkMIDICcTypes CTRL_3_FINE;
    // 0x04000296
    AkMIDICcTypes FOOT_PEDAL_FINE;
    // 0x04000297
    AkMIDICcTypes PORTAMENTO_FINE;
    // 0x04000298
    AkMIDICcTypes DATA_ENTRY_FINE;
    // 0x04000299
    AkMIDICcTypes VOLUME_FINE;
    // 0x0400029A
    AkMIDICcTypes BALANCE_FINE;
    // 0x0400029B
    AkMIDICcTypes CTRL_9_FINE;
    // 0x0400029C
    AkMIDICcTypes PAN_POSITION_FINE;
    // 0x0400029D
    AkMIDICcTypes EXPRESSION_FINE;
    // 0x0400029E
    AkMIDICcTypes EFFECT_CTRL_1_FINE;
    // 0x0400029F
    AkMIDICcTypes EFFECT_CTRL_2_FINE;
    // 0x040002A0
    AkMIDICcTypes CTRL_14_FINE;
    // 0x040002A1
    AkMIDICcTypes CTRL_15_FINE;
    // 0x040002A2
    AkMIDICcTypes CTRL_20_FINE;
    // 0x040002A3
    AkMIDICcTypes CTRL_21_FINE;
    // 0x040002A4
    AkMIDICcTypes CTRL_22_FINE;
    // 0x040002A5
    AkMIDICcTypes CTRL_23_FINE;
    // 0x040002A6
    AkMIDICcTypes CTRL_24_FINE;
    // 0x040002A7
    AkMIDICcTypes CTRL_25_FINE;
    // 0x040002A8
    AkMIDICcTypes CTRL_26_FINE;
    // 0x040002A9
    AkMIDICcTypes CTRL_27_FINE;
    // 0x040002AA
    AkMIDICcTypes CTRL_28_FINE;
    // 0x040002AB
    AkMIDICcTypes CTRL_29_FINE;
    // 0x040002AC
    AkMIDICcTypes CTRL_30_FINE;
    // 0x040002AD
    AkMIDICcTypes CTRL_31_FINE;
    // 0x040002AE
    AkMIDICcTypes HOLD_PEDAL;
    // 0x040002AF
    AkMIDICcTypes PORTAMENTO_ON_OFF;
    // 0x040002B0
    AkMIDICcTypes SUSTENUTO_PEDAL;
    // 0x040002B1
    AkMIDICcTypes SOFT_PEDAL;
    // 0x040002B2
    AkMIDICcTypes LEGATO_PEDAL;
    // 0x040002B3
    AkMIDICcTypes HOLD_PEDAL_2;
    // 0x040002B4
    AkMIDICcTypes SOUND_VARIATION;
    // 0x040002B5
    AkMIDICcTypes SOUND_TIMBRE;
    // 0x040002B6
    AkMIDICcTypes SOUND_RELEASE_TIME;
    // 0x040002B7
    AkMIDICcTypes SOUND_ATTACK_TIME;
    // 0x040002B8
    AkMIDICcTypes SOUND_BRIGHTNESS;
    // 0x040002B9
    AkMIDICcTypes SOUND_CTRL_6;
    // 0x040002BA
    AkMIDICcTypes SOUND_CTRL_7;
    // 0x040002BB
    AkMIDICcTypes SOUND_CTRL_8;
    // 0x040002BC
    AkMIDICcTypes SOUND_CTRL_9;
    // 0x040002BD
    AkMIDICcTypes SOUND_CTRL_10;
    // 0x040002BE
    AkMIDICcTypes GENERAL_BUTTON_1;
    // 0x040002BF
    AkMIDICcTypes GENERAL_BUTTON_2;
    // 0x040002C0
    AkMIDICcTypes GENERAL_BUTTON_3;
    // 0x040002C1
    AkMIDICcTypes GENERAL_BUTTON_4;
    // 0x040002C2
    AkMIDICcTypes REVERB_LEVEL;
    // 0x040002C3
    AkMIDICcTypes TREMOLO_LEVEL;
    // 0x040002C4
    AkMIDICcTypes CHORUS_LEVEL;
    // 0x040002C5
    AkMIDICcTypes CELESTE_LEVEL;
    // 0x040002C6
    AkMIDICcTypes PHASER_LEVEL;
    // 0x040002C7
    AkMIDICcTypes DATA_BUTTON_P1;
    // 0x040002C8
    AkMIDICcTypes DATA_BUTTON_M1;
    // 0x040002C9
    AkMIDICcTypes NON_REGISTER_COARSE;
    // 0x040002CA
    AkMIDICcTypes NON_REGISTER_FINE;
    // 0x040002CB
    AkMIDICcTypes ALL_SOUND_OFF;
    // 0x040002CC
    AkMIDICcTypes ALL_CONTROLLERS_OFF;
    // 0x040002CD
    AkMIDICcTypes LOCAL_KEYBOARD;
    // 0x040002CE
    AkMIDICcTypes ALL_NOTES_OFF;
    // 0x040002CF
    AkMIDICcTypes OMNI_MODE_OFF;
    // 0x040002D0
    AkMIDICcTypes OMNI_MODE_ON;
    // 0x040002D1
    AkMIDICcTypes OMNI_MONOPHONIC_ON;
    // 0x040002D2
    AkMIDICcTypes OMNI_POLYPHONIC_ON;
  }

  // token 0x0200003A
  public class tGen
  {
    // 0x040002D5
    System.IntPtr swigCPtr;
    // 0x040002D6
    bool swigCMemOwn;
    // 0x060008EA  slot 65535  RVA 0x02EBB580
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060008EB  slot 65535  RVA 0x02EBB5C0
    internal static System.IntPtr getCPtr(tGen obj);
    // 0x060008EC  slot 5  RVA 0x02EBB60C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060008ED  slot 1  RVA 0x02EBB6AC
    protected virtual void Finalize();
    // 0x060008EE  slot 4  RVA 0x02EBB634
    public virtual sealed void Dispose();
    // 0x060008EF  slot 6  RVA 0x02EBB720
    protected virtual void Dispose(bool disposing);
    // 0x060008F0  slot 65535  RVA 0x02EBB898
    public void set_byParam1(byte value);
    // 0x060008F1  slot 65535  RVA 0x02EBB90C
    public byte get_byParam1();
    // 0x060008F2  slot 65535  RVA 0x02EBB970
    public void set_byParam2(byte value);
    // 0x060008F3  slot 65535  RVA 0x02EBB9E4
    public byte get_byParam2();
    // 0x060008F4  slot 65535  RVA 0x02EBBA48
    public void .ctor();
    // 0x170000B5
    public T byParam1 { get; set; }
    // 0x170000B6
    public T byParam2 { get; set; }
  }

  // token 0x0200003B
  public class tNoteOnOff
  {
    // 0x040002D7
    System.IntPtr swigCPtr;
    // 0x040002D8
    bool swigCMemOwn;
    // 0x060008F5  slot 65535  RVA 0x02EBC008
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060008F6  slot 65535  RVA 0x02EBC048
    internal static System.IntPtr getCPtr(tNoteOnOff obj);
    // 0x060008F7  slot 5  RVA 0x02EBC094
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060008F8  slot 1  RVA 0x02EBC134
    protected virtual void Finalize();
    // 0x060008F9  slot 4  RVA 0x02EBC0BC
    public virtual sealed void Dispose();
    // 0x060008FA  slot 6  RVA 0x02EBC1A8
    protected virtual void Dispose(bool disposing);
    // 0x060008FB  slot 65535  RVA 0x02EBC320
    public void set_byNote(byte value);
    // 0x060008FC  slot 65535  RVA 0x02EBC394
    public byte get_byNote();
    // 0x060008FD  slot 65535  RVA 0x02EBC3F8
    public void set_byVelocity(byte value);
    // 0x060008FE  slot 65535  RVA 0x02EBC46C
    public byte get_byVelocity();
    // 0x060008FF  slot 65535  RVA 0x02EBC4D0
    public void .ctor();
    // 0x170000B7
    public T byNote { get; set; }
    // 0x170000B8
    public T byVelocity { get; set; }
  }

  // token 0x0200003C
  public class tCc
  {
    // 0x040002D9
    System.IntPtr swigCPtr;
    // 0x040002DA
    bool swigCMemOwn;
    // 0x06000900  slot 65535  RVA 0x02EBABD0
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000901  slot 65535  RVA 0x02EBAC10
    internal static System.IntPtr getCPtr(tCc obj);
    // 0x06000902  slot 5  RVA 0x02EBAC5C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000903  slot 1  RVA 0x02EBACFC
    protected virtual void Finalize();
    // 0x06000904  slot 4  RVA 0x02EBAC84
    public virtual sealed void Dispose();
    // 0x06000905  slot 6  RVA 0x02EBAD70
    protected virtual void Dispose(bool disposing);
    // 0x06000906  slot 65535  RVA 0x02EBAEE8
    public void set_byCc(byte value);
    // 0x06000907  slot 65535  RVA 0x02EBAF5C
    public byte get_byCc();
    // 0x06000908  slot 65535  RVA 0x02EBAFC0
    public void set_byValue(byte value);
    // 0x06000909  slot 65535  RVA 0x02EBB034
    public byte get_byValue();
    // 0x0600090A  slot 65535  RVA 0x02EBB098
    public void .ctor();
    // 0x170000B9
    public T byCc { get; set; }
    // 0x170000BA
    public T byValue { get; set; }
  }

  // token 0x0200003D
  public class tPitchBend
  {
    // 0x040002DB
    System.IntPtr swigCPtr;
    // 0x040002DC
    bool swigCMemOwn;
    // 0x0600090B  slot 65535  RVA 0x02EBC54C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600090C  slot 65535  RVA 0x02EBC58C
    internal static System.IntPtr getCPtr(tPitchBend obj);
    // 0x0600090D  slot 5  RVA 0x02EBC5D8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600090E  slot 1  RVA 0x02EBC678
    protected virtual void Finalize();
    // 0x0600090F  slot 4  RVA 0x02EBC600
    public virtual sealed void Dispose();
    // 0x06000910  slot 6  RVA 0x02EBC6EC
    protected virtual void Dispose(bool disposing);
    // 0x06000911  slot 65535  RVA 0x02EBC864
    public void set_byValueLsb(byte value);
    // 0x06000912  slot 65535  RVA 0x02EBC8D8
    public byte get_byValueLsb();
    // 0x06000913  slot 65535  RVA 0x02EBC93C
    public void set_byValueMsb(byte value);
    // 0x06000914  slot 65535  RVA 0x02EBC9B0
    public byte get_byValueMsb();
    // 0x06000915  slot 65535  RVA 0x02EBCA14
    public void .ctor();
    // 0x170000BB
    public T byValueLsb { get; set; }
    // 0x170000BC
    public T byValueMsb { get; set; }
  }

  // token 0x0200003E
  public class tNoteAftertouch
  {
    // 0x040002DD
    System.IntPtr swigCPtr;
    // 0x040002DE
    bool swigCMemOwn;
    // 0x06000916  slot 65535  RVA 0x02EBBAC4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000917  slot 65535  RVA 0x02EBBB04
    internal static System.IntPtr getCPtr(tNoteAftertouch obj);
    // 0x06000918  slot 5  RVA 0x02EBBB50
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000919  slot 1  RVA 0x02EBBBF0
    protected virtual void Finalize();
    // 0x0600091A  slot 4  RVA 0x02EBBB78
    public virtual sealed void Dispose();
    // 0x0600091B  slot 6  RVA 0x02EBBC64
    protected virtual void Dispose(bool disposing);
    // 0x0600091C  slot 65535  RVA 0x02EBBDDC
    public void set_byNote(byte value);
    // 0x0600091D  slot 65535  RVA 0x02EBBE50
    public byte get_byNote();
    // 0x0600091E  slot 65535  RVA 0x02EBBEB4
    public void set_byValue(byte value);
    // 0x0600091F  slot 65535  RVA 0x02EBBF28
    public byte get_byValue();
    // 0x06000920  slot 65535  RVA 0x02EBBF8C
    public void .ctor();
    // 0x170000BD
    public T byNote { get; set; }
    // 0x170000BE
    public T byValue { get; set; }
  }

  // token 0x0200003F
  public class tChanAftertouch
  {
    // 0x040002DF
    System.IntPtr swigCPtr;
    // 0x040002E0
    bool swigCMemOwn;
    // 0x06000921  slot 65535  RVA 0x02EBB114
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000922  slot 65535  RVA 0x02EBB154
    internal static System.IntPtr getCPtr(tChanAftertouch obj);
    // 0x06000923  slot 5  RVA 0x02EBB1A0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000924  slot 1  RVA 0x02EBB240
    protected virtual void Finalize();
    // 0x06000925  slot 4  RVA 0x02EBB1C8
    public virtual sealed void Dispose();
    // 0x06000926  slot 6  RVA 0x02EBB2B4
    protected virtual void Dispose(bool disposing);
    // 0x06000927  slot 65535  RVA 0x02EBB42C
    public void set_byValue(byte value);
    // 0x06000928  slot 65535  RVA 0x02EBB4A0
    public byte get_byValue();
    // 0x06000929  slot 65535  RVA 0x02EBB504
    public void .ctor();
    // 0x170000BF
    public T byValue { get; set; }
  }

  // token 0x02000040
  public class tProgramChange
  {
    // 0x040002E1
    System.IntPtr swigCPtr;
    // 0x040002E2
    bool swigCMemOwn;
    // 0x0600092A  slot 65535  RVA 0x02EBCA90
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600092B  slot 65535  RVA 0x02EBCAD0
    internal static System.IntPtr getCPtr(tProgramChange obj);
    // 0x0600092C  slot 5  RVA 0x02EBCB1C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600092D  slot 1  RVA 0x02EBCBBC
    protected virtual void Finalize();
    // 0x0600092E  slot 4  RVA 0x02EBCB44
    public virtual sealed void Dispose();
    // 0x0600092F  slot 6  RVA 0x02EBCC30
    protected virtual void Dispose(bool disposing);
    // 0x06000930  slot 65535  RVA 0x02EBCDA8
    public void set_byProgramNum(byte value);
    // 0x06000931  slot 65535  RVA 0x02EBCE1C
    public byte get_byProgramNum();
    // 0x06000932  slot 65535  RVA 0x02EBCE80
    public void .ctor();
    // 0x170000C0
    public T byProgramNum { get; set; }
  }

  // token 0x02000041
  public class tWwiseCmd
  {
    // 0x040002E3
    System.IntPtr swigCPtr;
    // 0x040002E4
    bool swigCMemOwn;
    // 0x06000933  slot 65535  RVA 0x02EBCEFC
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000934  slot 65535  RVA 0x02EBCF3C
    internal static System.IntPtr getCPtr(tWwiseCmd obj);
    // 0x06000935  slot 5  RVA 0x02EBCF88
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000936  slot 1  RVA 0x02EBD028
    protected virtual void Finalize();
    // 0x06000937  slot 4  RVA 0x02EBCFB0
    public virtual sealed void Dispose();
    // 0x06000938  slot 6  RVA 0x02EBD09C
    protected virtual void Dispose(bool disposing);
    // 0x06000939  slot 65535  RVA 0x02EBD214
    public void set_uCmd(ushort value);
    // 0x0600093A  slot 65535  RVA 0x02EBD288
    public ushort get_uCmd();
    // 0x0600093B  slot 65535  RVA 0x02EBD2EC
    public void set_uArg(uint value);
    // 0x0600093C  slot 65535  RVA 0x02EBD360
    public uint get_uArg();
    // 0x0600093D  slot 65535  RVA 0x02EBD3C4
    public void .ctor();
    // 0x170000C1
    public T uCmd { get; set; }
    // 0x170000C2
    public T uArg { get; set; }
  }

  // token 0x02000039
  public class AkMIDIEvent
  {
    // 0x040002D3
    System.IntPtr swigCPtr;
    // 0x040002D4
    bool swigCMemOwn;
    // 0x060008B7  slot 65535  RVA 0x01ED4974
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060008B8  slot 65535  RVA 0x01ED49B4
    internal static System.IntPtr getCPtr(AkMIDIEvent obj);
    // 0x060008B9  slot 5  RVA 0x01ED4A00
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060008BA  slot 1  RVA 0x01ED4AA0
    protected virtual void Finalize();
    // 0x060008BB  slot 4  RVA 0x01ED4A28
    public virtual sealed void Dispose();
    // 0x060008BC  slot 6  RVA 0x01ED4B14
    protected virtual void Dispose(bool disposing);
    // 0x060008BD  slot 65535  RVA 0x01ED4C90
    public void set_byChan(byte value);
    // 0x060008BE  slot 65535  RVA 0x01ED4D08
    public byte get_byChan();
    // 0x060008BF  slot 65535  RVA 0x01ED4D70
    public void set_Gen(tGen value);
    // 0x060008C0  slot 65535  RVA 0x01ED4DFC
    public tGen get_Gen();
    // 0x060008C1  slot 65535  RVA 0x01ED4EC0
    public void set_Cc(tCc value);
    // 0x060008C2  slot 65535  RVA 0x01ED4F4C
    public tCc get_Cc();
    // 0x060008C3  slot 65535  RVA 0x01ED5010
    public void set_NoteOnOff(tNoteOnOff value);
    // 0x060008C4  slot 65535  RVA 0x01ED509C
    public tNoteOnOff get_NoteOnOff();
    // 0x060008C5  slot 65535  RVA 0x01ED5160
    public void set_PitchBend(tPitchBend value);
    // 0x060008C6  slot 65535  RVA 0x01ED51EC
    public tPitchBend get_PitchBend();
    // 0x060008C7  slot 65535  RVA 0x01ED52B0
    public void set_NoteAftertouch(tNoteAftertouch value);
    // 0x060008C8  slot 65535  RVA 0x01ED533C
    public tNoteAftertouch get_NoteAftertouch();
    // 0x060008C9  slot 65535  RVA 0x01ED5400
    public void set_ChanAftertouch(tChanAftertouch value);
    // 0x060008CA  slot 65535  RVA 0x01ED548C
    public tChanAftertouch get_ChanAftertouch();
    // 0x060008CB  slot 65535  RVA 0x01ED5550
    public void set_ProgramChange(tProgramChange value);
    // 0x060008CC  slot 65535  RVA 0x01ED55DC
    public tProgramChange get_ProgramChange();
    // 0x060008CD  slot 65535  RVA 0x01ED56A0
    public void set_WwiseCmd(tWwiseCmd value);
    // 0x060008CE  slot 65535  RVA 0x01ED572C
    public tWwiseCmd get_WwiseCmd();
    // 0x060008CF  slot 65535  RVA 0x01ED57F0
    public void set_byType(AkMIDIEventTypes value);
    // 0x060008D0  slot 65535  RVA 0x01ED5868
    public AkMIDIEventTypes get_byType();
    // 0x060008D1  slot 65535  RVA 0x01ED58D0
    public void set_byOnOffNote(byte value);
    // 0x060008D2  slot 65535  RVA 0x01ED5948
    public byte get_byOnOffNote();
    // 0x060008D3  slot 65535  RVA 0x01ED59B0
    public void set_byVelocity(byte value);
    // 0x060008D4  slot 65535  RVA 0x01ED5A28
    public byte get_byVelocity();
    // 0x060008D5  slot 65535  RVA 0x01ED5A90
    public void set_byCc(AkMIDICcTypes value);
    // 0x060008D6  slot 65535  RVA 0x01ED5B08
    public AkMIDICcTypes get_byCc();
    // 0x060008D7  slot 65535  RVA 0x01ED5B70
    public void set_byCcValue(byte value);
    // 0x060008D8  slot 65535  RVA 0x01ED5BE8
    public byte get_byCcValue();
    // 0x060008D9  slot 65535  RVA 0x01ED5C50
    public void set_byValueLsb(byte value);
    // 0x060008DA  slot 65535  RVA 0x01ED5CC8
    public byte get_byValueLsb();
    // 0x060008DB  slot 65535  RVA 0x01ED5D30
    public void set_byValueMsb(byte value);
    // 0x060008DC  slot 65535  RVA 0x01ED5DA8
    public byte get_byValueMsb();
    // 0x060008DD  slot 65535  RVA 0x01ED5E10
    public void set_byAftertouchNote(byte value);
    // 0x060008DE  slot 65535  RVA 0x01ED5E88
    public byte get_byAftertouchNote();
    // 0x060008DF  slot 65535  RVA 0x01ED5EF0
    public void set_byNoteAftertouchValue(byte value);
    // 0x060008E0  slot 65535  RVA 0x01ED5F68
    public byte get_byNoteAftertouchValue();
    // 0x060008E1  slot 65535  RVA 0x01ED5FD0
    public void set_byChanAftertouchValue(byte value);
    // 0x060008E2  slot 65535  RVA 0x01ED6048
    public byte get_byChanAftertouchValue();
    // 0x060008E3  slot 65535  RVA 0x01ED60B0
    public void set_byProgramNum(byte value);
    // 0x060008E4  slot 65535  RVA 0x01ED6128
    public byte get_byProgramNum();
    // 0x060008E5  slot 65535  RVA 0x01ED6190
    public void set_uCmd(ushort value);
    // 0x060008E6  slot 65535  RVA 0x01ED6208
    public ushort get_uCmd();
    // 0x060008E7  slot 65535  RVA 0x01ED6270
    public void set_uArg(uint value);
    // 0x060008E8  slot 65535  RVA 0x01ED62E8
    public uint get_uArg();
    // 0x060008E9  slot 65535  RVA 0x01ED6350
    public void .ctor();
    // 0x1700009F
    public T byChan { get; set; }
    // 0x170000A0
    public T Gen { get; set; }
    // 0x170000A1
    public T Cc { get; set; }
    // 0x170000A2
    public ArrayType NoteOnOff { get; set; }
    // 0x170000A3
    public ReturnType PitchBend { get; set; }
    // 0x170000A4
    public FieldType NoteAftertouch { get; set; }
    // 0x170000A5
    public FieldType ChanAftertouch { get; set; }
    // 0x170000A6
    public ReturnType ProgramChange { get; set; }
    // 0x170000A7
    public ReturnType WwiseCmd { get; set; }
    // 0x170000A8
    public ReturnType byType { get; set; }
    // 0x170000A9
    public T byOnOffNote { get; set; }
    // 0x170000AA
    public FieldType byVelocity { get; set; }
    // 0x170000AB
    public FieldType byCc { get; set; }
    // 0x170000AC
    public U byCcValue { get; set; }
    // 0x170000AD
    public T byValueLsb { get; set; }
    // 0x170000AE
    public T byValueMsb { get; set; }
    // 0x170000AF
    public T byAftertouchNote { get; set; }
    // 0x170000B0
    public T byNoteAftertouchValue { get; set; }
    // 0x170000B1
    public T byChanAftertouchValue { get; set; }
    // 0x170000B2
    public T byProgramNum { get; set; }
    // 0x170000B3
    public T uCmd { get; set; }
    // 0x170000B4
    public T uArg { get; set; }
  }

  // token 0x02000042
  public class AkMIDIEventCallbackInfo : AkEventCallbackInfo
  {
    // 0x040002E5
    System.IntPtr swigCPtr;
    // 0x0600093E  slot 65535  RVA 0x01EC8530
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600093F  slot 65535  RVA 0x01ED63D0
    internal static System.IntPtr getCPtr(AkMIDIEventCallbackInfo obj);
    // 0x06000940  slot 5  RVA 0x01ED641C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000941  slot 6  RVA 0x01ED64A0
    protected virtual void Dispose(bool disposing);
    // 0x06000942  slot 65535  RVA 0x01ED6630
    public byte get_byChan();
    // 0x06000943  slot 65535  RVA 0x01ED6698
    public byte get_byParam1();
    // 0x06000944  slot 65535  RVA 0x01ED6700
    public byte get_byParam2();
    // 0x06000945  slot 65535  RVA 0x01ED6768
    public AkMIDIEventTypes get_byType();
    // 0x06000946  slot 65535  RVA 0x01ED67D0
    public byte get_byOnOffNote();
    // 0x06000947  slot 65535  RVA 0x01ED6838
    public byte get_byVelocity();
    // 0x06000948  slot 65535  RVA 0x01ED68A0
    public AkMIDICcTypes get_byCc();
    // 0x06000949  slot 65535  RVA 0x01ED6908
    public byte get_byCcValue();
    // 0x0600094A  slot 65535  RVA 0x01ED6970
    public byte get_byValueLsb();
    // 0x0600094B  slot 65535  RVA 0x01ED69D8
    public byte get_byValueMsb();
    // 0x0600094C  slot 65535  RVA 0x01ED6A40
    public byte get_byAftertouchNote();
    // 0x0600094D  slot 65535  RVA 0x01ED6AA8
    public byte get_byNoteAftertouchValue();
    // 0x0600094E  slot 65535  RVA 0x01ED6B10
    public byte get_byChanAftertouchValue();
    // 0x0600094F  slot 65535  RVA 0x01ED6B78
    public byte get_byProgramNum();
    // 0x06000950  slot 65535  RVA 0x01ED6BE0
    public void .ctor();
    // 0x170000C3
    public T byChan { get; set; }
    // 0x170000C4
    public T byParam1 { get; set; }
    // 0x170000C5
    public T byParam2 { get; set; }
    // 0x170000C6
    public T byType { get; set; }
    // 0x170000C7
    public T byOnOffNote { get; set; }
    // 0x170000C8
    public T byVelocity { get; set; }
    // 0x170000C9
    public T byCc { get; set; }
    // 0x170000CA
    public T byCcValue { get; set; }
    // 0x170000CB
    public TProcessor byValueLsb { get; set; }
    // 0x170000CC
    public ArrayType byValueMsb { get; set; }
    // 0x170000CD
    public FieldType byAftertouchNote { get; set; }
    // 0x170000CE
    public ReturnType byNoteAftertouchValue { get; set; }
    // 0x170000CF
    public ReturnType byChanAftertouchValue { get; set; }
    // 0x170000D0
    public FieldType byProgramNum { get; set; }
  }

  // token 0x02000043
  public sealed enum AkMIDIEventTypes
  {
    // 0x040002E6
    int value__;
    // 0x040002E7
    AkMIDIEventTypes NOTE_OFF;
    // 0x040002E8
    AkMIDIEventTypes NOTE_ON;
    // 0x040002E9
    AkMIDIEventTypes NOTE_AFTERTOUCH;
    // 0x040002EA
    AkMIDIEventTypes CONTROLLER;
    // 0x040002EB
    AkMIDIEventTypes PROGRAM_CHANGE;
    // 0x040002EC
    AkMIDIEventTypes CHANNEL_AFTERTOUCH;
    // 0x040002ED
    AkMIDIEventTypes PITCH_BEND;
    // 0x040002EE
    AkMIDIEventTypes SYSEX;
    // 0x040002EF
    AkMIDIEventTypes ESCAPE;
    // 0x040002F0
    AkMIDIEventTypes META;
  }

  // token 0x02000044
  public class AkMIDIPost : AkMIDIEvent
  {
    // 0x040002F1
    System.IntPtr swigCPtr;
    // 0x06000951  slot 65535  RVA 0x01ED6C50
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000952  slot 65535  RVA 0x01ED6CE8
    internal static System.IntPtr getCPtr(AkMIDIPost obj);
    // 0x06000953  slot 5  RVA 0x01ED6D34
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000954  slot 6  RVA 0x01ED6DBC
    protected virtual void Dispose(bool disposing);
    // 0x06000955  slot 65535  RVA 0x01ED6F48
    public void set_uOffset(ulong value);
    // 0x06000956  slot 65535  RVA 0x01ED6FC0
    public ulong get_uOffset();
    // 0x06000957  slot 65535  RVA 0x01ED7028
    public uint PostOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_uNumPosts);
    // 0x06000958  slot 65535  RVA 0x01ED70FC
    public uint PostOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets);
    // 0x06000959  slot 65535  RVA 0x01ED71D8
    public uint PostOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600095A  slot 65535  RVA 0x01ED7344
    public uint PostOnEvent(uint in_eventID, ulong in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_playingID);
    // 0x0600095B  slot 65535  RVA 0x01ED74C0
    public uint PostOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uNumPosts);
    // 0x0600095C  slot 65535  RVA 0x01ED75A4
    public uint PostOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets);
    // 0x0600095D  slot 65535  RVA 0x01ED7690
    public uint PostOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie);
    // 0x0600095E  slot 65535  RVA 0x01ED77AC
    public uint PostOnEvent(uint in_eventID, UnityEngine.GameObject in_gameObjectID, uint in_uNumPosts, bool in_bAbsoluteOffsets, uint in_uFlags, EventCallback in_pfnCallback, object in_pCookie, uint in_playingID);
    // 0x0600095F  slot 65535  RVA 0x01ED78E4
    public void Clone(AkMIDIPost other);
    // 0x06000960  slot 65535  RVA 0x01ED7984
    public static int GetSizeOf();
    // 0x06000961  slot 65535  RVA 0x01ED79E0
    public void .ctor();
    // 0x170000D1
    public T uOffset { get; set; }
  }

  // token 0x02000045
  public class AkMarkerCallbackInfo : AkEventCallbackInfo
  {
    // 0x040002F2
    System.IntPtr swigCPtr;
    // 0x06000962  slot 65535  RVA 0x01EC85BC
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000963  slot 65535  RVA 0x01ED8030
    internal static System.IntPtr getCPtr(AkMarkerCallbackInfo obj);
    // 0x06000964  slot 5  RVA 0x01ED807C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000965  slot 6  RVA 0x01ED8100
    protected virtual void Dispose(bool disposing);
    // 0x06000966  slot 65535  RVA 0x01ED8290
    public uint get_uIdentifier();
    // 0x06000967  slot 65535  RVA 0x01ED82F8
    public uint get_uPosition();
    // 0x06000968  slot 65535  RVA 0x01ED8360
    public string get_strLabel();
    // 0x06000969  slot 65535  RVA 0x01ED8404
    public void .ctor();
    // 0x170000D2
    public T uIdentifier { get; set; }
    // 0x170000D3
    public T uPosition { get; set; }
    // 0x170000D4
    public T strLabel { get; set; }
  }

  // token 0x02000046
  public sealed enum AkMeteringFlags
  {
    // 0x040002F3
    int value__;
    // 0x040002F4
    AkMeteringFlags AK_NoMetering;
    // 0x040002F5
    AkMeteringFlags AK_EnableBusMeter_Peak;
    // 0x040002F6
    AkMeteringFlags AK_EnableBusMeter_TruePeak;
    // 0x040002F7
    AkMeteringFlags AK_EnableBusMeter_RMS;
    // 0x040002F8
    AkMeteringFlags AK_EnableBusMeter_KPower;
    // 0x040002F9
    AkMeteringFlags AK_EnableBusMeter_3DMeter;
  }

  // token 0x02000047
  public sealed enum AkMonitorErrorCode
  {
    // 0x040002FA
    int value__;
    // 0x040002FB
    AkMonitorErrorCode ErrorCode_NoError;
    // 0x040002FC
    AkMonitorErrorCode ErrorCode_FileNotFound;
    // 0x040002FD
    AkMonitorErrorCode ErrorCode_CannotOpenFile;
    // 0x040002FE
    AkMonitorErrorCode ErrorCode_CannotStartStreamNoMemory;
    // 0x040002FF
    AkMonitorErrorCode ErrorCode_IODevice;
    // 0x04000300
    AkMonitorErrorCode ErrorCode_IncompatibleIOSettings;
    // 0x04000301
    AkMonitorErrorCode ErrorCode_PluginUnsupportedChannelConfiguration;
    // 0x04000302
    AkMonitorErrorCode ErrorCode_PluginMediaUnavailable;
    // 0x04000303
    AkMonitorErrorCode ErrorCode_PluginInitialisationFailed;
    // 0x04000304
    AkMonitorErrorCode ErrorCode_PluginProcessingFailed;
    // 0x04000305
    AkMonitorErrorCode ErrorCode_PluginExecutionInvalid;
    // 0x04000306
    AkMonitorErrorCode ErrorCode_PluginAllocationFailed;
    // 0x04000307
    AkMonitorErrorCode ErrorCode_VorbisSeekTableRecommended;
    // 0x04000308
    AkMonitorErrorCode ErrorCode_VorbisDecodeError;
    // 0x04000309
    AkMonitorErrorCode ErrorCode_AACDecodeError;
    // 0x0400030A
    AkMonitorErrorCode ErrorCode_xWMACreateDecoderFailed;
    // 0x0400030B
    AkMonitorErrorCode ErrorCode_ATRAC9DecodeFailed;
    // 0x0400030C
    AkMonitorErrorCode ErrorCode_ATRAC9LoopSectionTooSmall;
    // 0x0400030D
    AkMonitorErrorCode ErrorCode_InvalidAudioFileHeader;
    // 0x0400030E
    AkMonitorErrorCode ErrorCode_AudioFileHeaderTooLarge;
    // 0x0400030F
    AkMonitorErrorCode ErrorCode_FileTooSmall;
    // 0x04000310
    AkMonitorErrorCode ErrorCode_TransitionNotAccurateChannel;
    // 0x04000311
    AkMonitorErrorCode ErrorCode_TransitionNotAccuratePluginMismatch;
    // 0x04000312
    AkMonitorErrorCode ErrorCode_TransitionNotAccurateRejectedByPlugin;
    // 0x04000313
    AkMonitorErrorCode ErrorCode_TransitionNotAccurateStarvation;
    // 0x04000314
    AkMonitorErrorCode ErrorCode_TransitionNotAccurateCodecError;
    // 0x04000315
    AkMonitorErrorCode ErrorCode_NothingToPlay;
    // 0x04000316
    AkMonitorErrorCode ErrorCode_PlayFailed;
    // 0x04000317
    AkMonitorErrorCode ErrorCode_StingerCouldNotBeScheduled;
    // 0x04000318
    AkMonitorErrorCode ErrorCode_TooLongSegmentLookAhead;
    // 0x04000319
    AkMonitorErrorCode ErrorCode_CannotScheduleMusicSwitch;
    // 0x0400031A
    AkMonitorErrorCode ErrorCode_TooManySimultaneousMusicSegments;
    // 0x0400031B
    AkMonitorErrorCode ErrorCode_PlaylistStoppedForEditing;
    // 0x0400031C
    AkMonitorErrorCode ErrorCode_MusicClipsRescheduledAfterTrackEdit;
    // 0x0400031D
    AkMonitorErrorCode ErrorCode_CannotPlaySource_Create;
    // 0x0400031E
    AkMonitorErrorCode ErrorCode_CannotPlaySource_VirtualOff;
    // 0x0400031F
    AkMonitorErrorCode ErrorCode_CannotPlaySource_TimeSkip;
    // 0x04000320
    AkMonitorErrorCode ErrorCode_CannotPlaySource_InconsistentState;
    // 0x04000321
    AkMonitorErrorCode ErrorCode_MediaNotLoaded;
    // 0x04000322
    AkMonitorErrorCode ErrorCode_VoiceStarving;
    // 0x04000323
    AkMonitorErrorCode ErrorCode_StreamingSourceStarving;
    // 0x04000324
    AkMonitorErrorCode ErrorCode_XMADecoderSourceStarving;
    // 0x04000325
    AkMonitorErrorCode ErrorCode_XMADecodingError;
    // 0x04000326
    AkMonitorErrorCode ErrorCode_InvalidXMAData;
    // 0x04000327
    AkMonitorErrorCode ErrorCode_PluginNotRegistered;
    // 0x04000328
    AkMonitorErrorCode ErrorCode_CodecNotRegistered;
    // 0x04000329
    AkMonitorErrorCode ErrorCode_PluginVersionMismatch;
    // 0x0400032A
    AkMonitorErrorCode ErrorCode_EventIDNotFound;
    // 0x0400032B
    AkMonitorErrorCode ErrorCode_InvalidGroupID;
    // 0x0400032C
    AkMonitorErrorCode ErrorCode_SelectedChildNotAvailable;
    // 0x0400032D
    AkMonitorErrorCode ErrorCode_SelectedNodeNotAvailable;
    // 0x0400032E
    AkMonitorErrorCode ErrorCode_SelectedMediaNotAvailable;
    // 0x0400032F
    AkMonitorErrorCode ErrorCode_NoValidSwitch;
    // 0x04000330
    AkMonitorErrorCode ErrorCode_SelectedNodeNotAvailablePlay;
    // 0x04000331
    AkMonitorErrorCode ErrorCode_FeedbackVoiceStarving;
    // 0x04000332
    AkMonitorErrorCode ErrorCode_BankLoadFailed;
    // 0x04000333
    AkMonitorErrorCode ErrorCode_BankUnloadFailed;
    // 0x04000334
    AkMonitorErrorCode ErrorCode_ErrorWhileLoadingBank;
    // 0x04000335
    AkMonitorErrorCode ErrorCode_InsufficientSpaceToLoadBank;
    // 0x04000336
    AkMonitorErrorCode ErrorCode_LowerEngineCommandListFull;
    // 0x04000337
    AkMonitorErrorCode ErrorCode_SeekNoMarker;
    // 0x04000338
    AkMonitorErrorCode ErrorCode_CannotSeekContinuous;
    // 0x04000339
    AkMonitorErrorCode ErrorCode_SeekAfterEof;
    // 0x0400033A
    AkMonitorErrorCode ErrorCode_UnknownGameObject;
    // 0x0400033B
    AkMonitorErrorCode ErrorCode_UnknownEmitter;
    // 0x0400033C
    AkMonitorErrorCode ErrorCode_UnknownListener;
    // 0x0400033D
    AkMonitorErrorCode ErrorCode_GameObjectIsNotListener;
    // 0x0400033E
    AkMonitorErrorCode ErrorCode_GameObjectIsNotEmitter;
    // 0x0400033F
    AkMonitorErrorCode ErrorCode_UnknownGameObjectEvent;
    // 0x04000340
    AkMonitorErrorCode ErrorCode_GameObjectIsNotEmitterEvent;
    // 0x04000341
    AkMonitorErrorCode ErrorCode_ExternalSourceNotResolved;
    // 0x04000342
    AkMonitorErrorCode ErrorCode_FileFormatMismatch;
    // 0x04000343
    AkMonitorErrorCode ErrorCode_CommandQueueFull;
    // 0x04000344
    AkMonitorErrorCode ErrorCode_CommandTooLarge;
    // 0x04000345
    AkMonitorErrorCode ErrorCode_XMACreateDecoderLimitReached;
    // 0x04000346
    AkMonitorErrorCode ErrorCode_XMAStreamBufferTooSmall;
    // 0x04000347
    AkMonitorErrorCode ErrorCode_ModulatorScopeError_Inst;
    // 0x04000348
    AkMonitorErrorCode ErrorCode_ModulatorScopeError_Obj;
    // 0x04000349
    AkMonitorErrorCode ErrorCode_SeekAfterEndOfPlaylist;
    // 0x0400034A
    AkMonitorErrorCode ErrorCode_OpusRequireSeekTable;
    // 0x0400034B
    AkMonitorErrorCode ErrorCode_OpusDecodeError;
    // 0x0400034C
    AkMonitorErrorCode ErrorCode_OpusCreateDecoderFailed;
    // 0x0400034D
    AkMonitorErrorCode ErrorCode_SourcePluginNotFound;
    // 0x0400034E
    AkMonitorErrorCode ErrorCode_VirtualVoiceLimit;
    // 0x0400034F
    AkMonitorErrorCode ErrorCode_AudioDeviceShareSetNotFound;
    // 0x04000350
    AkMonitorErrorCode ErrorCode_NotEnoughMemoryToStart;
    // 0x04000351
    AkMonitorErrorCode ErrorCode_UnkownOpusError;
    // 0x04000352
    AkMonitorErrorCode ErrorCode_AudioDeviceInitFailure;
    // 0x04000353
    AkMonitorErrorCode ErrorCode_AudioDeviceRemoveFailure;
    // 0x04000354
    AkMonitorErrorCode ErrorCode_AudioDeviceNotFound;
    // 0x04000355
    AkMonitorErrorCode ErrorCode_AudioDeviceNotValid;
    // 0x04000356
    AkMonitorErrorCode ErrorCode_SpatialAudio_ListenerAutomationNotSupported;
    // 0x04000357
    AkMonitorErrorCode ErrorCode_MediaDuplicationLength;
    // 0x04000358
    AkMonitorErrorCode ErrorCode_HwVoicesSystemInitFailed;
    // 0x04000359
    AkMonitorErrorCode ErrorCode_HwVoicesDecodeBatchFailed;
    // 0x0400035A
    AkMonitorErrorCode ErrorCode_HwVoiceLimitReached;
    // 0x0400035B
    AkMonitorErrorCode ErrorCode_HwVoiceInitFailed;
    // 0x0400035C
    AkMonitorErrorCode ErrorCode_OpusHWCommandFailed;
    // 0x0400035D
    AkMonitorErrorCode ErrorCode_AddOutputListenerIdWithZeroListeners;
    // 0x0400035E
    AkMonitorErrorCode ErrorCode_3DObjectLimitExceeded;
    // 0x0400035F
    AkMonitorErrorCode ErrorCode_OpusHWDecodeUnavailable;
    // 0x04000360
    AkMonitorErrorCode ErrorCode_OpusHWFatalError;
    // 0x04000361
    AkMonitorErrorCode ErrorCode_OpusHWTimeout;
    // 0x04000362
    AkMonitorErrorCode ErrorCode_SystemAudioObjectsUnavailable;
    // 0x04000363
    AkMonitorErrorCode ErrorCode_AddOutputNoDistinctListener;
    // 0x04000364
    AkMonitorErrorCode ErrorCode_PluginCannotRunOnObjectConfig;
    // 0x04000365
    AkMonitorErrorCode ErrorCode_SpatialAudio_ReflectionBusError;
    // 0x04000366
    AkMonitorErrorCode ErrorCode_VorbisHWDecodeUnavailable;
    // 0x04000367
    AkMonitorErrorCode Num_ErrorCodes;
  }

  // token 0x02000048
  public sealed enum AkMonitorErrorLevel
  {
    // 0x04000368
    int value__;
    // 0x04000369
    AkMonitorErrorLevel ErrorLevel_Message;
    // 0x0400036A
    AkMonitorErrorLevel ErrorLevel_Error;
    // 0x0400036B
    AkMonitorErrorLevel ErrorLevel_All;
  }

  // token 0x02000049
  public class AkMonitoringCallbackInfo
  {
    // 0x0400036C
    System.IntPtr swigCPtr;
    // 0x0400036D
    bool swigCMemOwn;
    // 0x0600096A  slot 65535  RVA 0x01EC87F8
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x0600096B  slot 65535  RVA 0x01ED8474
    internal static System.IntPtr getCPtr(AkMonitoringCallbackInfo obj);
    // 0x0600096C  slot 5  RVA 0x01ED84C0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600096D  slot 1  RVA 0x01ED8560
    protected virtual void Finalize();
    // 0x0600096E  slot 4  RVA 0x01ED84E8
    public virtual sealed void Dispose();
    // 0x0600096F  slot 6  RVA 0x01ED85D4
    protected virtual void Dispose(bool disposing);
    // 0x06000970  slot 65535  RVA 0x01EC7E48
    public AkMonitorErrorCode get_errorCode();
    // 0x06000971  slot 65535  RVA 0x01EC7EB0
    public AkMonitorErrorLevel get_errorLevel();
    // 0x06000972  slot 65535  RVA 0x01EC7F18
    public uint get_playingID();
    // 0x06000973  slot 65535  RVA 0x01EC7F80
    public ulong get_gameObjID();
    // 0x06000974  slot 65535  RVA 0x01EC7FE8
    public string get_message();
    // 0x06000975  slot 65535  RVA 0x01ED8750
    public void .ctor();
    // 0x170000D5
    public T errorCode { get; set; }
    // 0x170000D6
    public T errorLevel { get; set; }
    // 0x170000D7
    public T playingID { get; set; }
    // 0x170000D8
    public T gameObjID { get; set; }
    // 0x170000D9
    public T message { get; set; }
  }

  // token 0x0200004A
  public sealed enum AkMultiPositionType
  {
    // 0x0400036E
    int value__;
    // 0x0400036F
    AkMultiPositionType MultiPositionType_SingleSource;
    // 0x04000370
    AkMultiPositionType MultiPositionType_MultiSources;
    // 0x04000371
    AkMultiPositionType MultiPositionType_MultiDirections;
  }

  // token 0x0200004B
  public class AkMusicPlaylistCallbackInfo : AkEventCallbackInfo
  {
    // 0x04000372
    System.IntPtr swigCPtr;
    // 0x06000976  slot 65535  RVA 0x01EC876C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000977  slot 65535  RVA 0x01ED87D0
    internal static System.IntPtr getCPtr(AkMusicPlaylistCallbackInfo obj);
    // 0x06000978  slot 5  RVA 0x01ED881C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000979  slot 6  RVA 0x01ED88A0
    protected virtual void Dispose(bool disposing);
    // 0x0600097A  slot 65535  RVA 0x01ED8A30
    public uint get_playlistID();
    // 0x0600097B  slot 65535  RVA 0x01ED8A98
    public uint get_uNumPlaylistItems();
    // 0x0600097C  slot 65535  RVA 0x01ED8B00
    public uint get_uPlaylistSelection();
    // 0x0600097D  slot 65535  RVA 0x01ED8B68
    public uint get_uPlaylistItemDone();
    // 0x0600097E  slot 65535  RVA 0x01ED8BD0
    public void .ctor();
    // 0x170000DA
    public T playlistID { get; set; }
    // 0x170000DB
    public T uNumPlaylistItems { get; set; }
    // 0x170000DC
    public T uPlaylistSelection { get; set; }
    // 0x170000DD
    public T uPlaylistItemDone { get; set; }
  }

  // token 0x0200004C
  public class AkMusicSettings
  {
    // 0x04000373
    System.IntPtr swigCPtr;
    // 0x04000374
    bool swigCMemOwn;
    // 0x0600097F  slot 65535  RVA 0x01ED376C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000980  slot 65535  RVA 0x01ED3720
    internal static System.IntPtr getCPtr(AkMusicSettings obj);
    // 0x06000981  slot 5  RVA 0x01ED8C40
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000982  slot 1  RVA 0x01ED8CE0
    protected virtual void Finalize();
    // 0x06000983  slot 4  RVA 0x01ED8C68
    public virtual sealed void Dispose();
    // 0x06000984  slot 6  RVA 0x01ED8D54
    protected virtual void Dispose(bool disposing);
    // 0x06000985  slot 65535  RVA 0x01ECC29C
    public void set_fStreamingLookAheadRatio(float value);
    // 0x06000986  slot 65535  RVA 0x01ED8ED0
    public float get_fStreamingLookAheadRatio();
    // 0x170000DE
    public T fStreamingLookAheadRatio { get; set; }
  }

  // token 0x0200004D
  public class AkMusicSyncCallbackInfo : AkCallbackInfo
  {
    // 0x04000375
    System.IntPtr swigCPtr;
    // 0x06000987  slot 65535  RVA 0x01EC86D4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000988  slot 65535  RVA 0x01ED8F38
    internal static System.IntPtr getCPtr(AkMusicSyncCallbackInfo obj);
    // 0x06000989  slot 5  RVA 0x01ED8F84
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600098A  slot 6  RVA 0x01ED900C
    protected virtual void Dispose(bool disposing);
    // 0x0600098B  slot 65535  RVA 0x01ED9198
    public uint get_playingID();
    // 0x0600098C  slot 65535  RVA 0x01ED9200
    public int get_segmentInfo_iCurrentPosition();
    // 0x0600098D  slot 65535  RVA 0x01ED9268
    public int get_segmentInfo_iPreEntryDuration();
    // 0x0600098E  slot 65535  RVA 0x01ED92D0
    public int get_segmentInfo_iActiveDuration();
    // 0x0600098F  slot 65535  RVA 0x01ED9338
    public int get_segmentInfo_iPostExitDuration();
    // 0x06000990  slot 65535  RVA 0x01ED93A0
    public int get_segmentInfo_iRemainingLookAheadTime();
    // 0x06000991  slot 65535  RVA 0x01ED9408
    public float get_segmentInfo_fBeatDuration();
    // 0x06000992  slot 65535  RVA 0x01ED9470
    public float get_segmentInfo_fBarDuration();
    // 0x06000993  slot 65535  RVA 0x01ED94D8
    public float get_segmentInfo_fGridDuration();
    // 0x06000994  slot 65535  RVA 0x01ED9540
    public float get_segmentInfo_fGridOffset();
    // 0x06000995  slot 65535  RVA 0x01ED95A8
    public AkCallbackType get_musicSyncType();
    // 0x06000996  slot 65535  RVA 0x01ED9610
    public string get_userCueName();
    // 0x06000997  slot 65535  RVA 0x01ED96B4
    public void .ctor();
    // 0x170000DF
    public T playingID { get; set; }
    // 0x170000E0
    public T segmentInfo_iCurrentPosition { get; set; }
    // 0x170000E1
    public T segmentInfo_iPreEntryDuration { get; set; }
    // 0x170000E2
    public T segmentInfo_iActiveDuration { get; set; }
    // 0x170000E3
    public T segmentInfo_iPostExitDuration { get; set; }
    // 0x170000E4
    public T segmentInfo_iRemainingLookAheadTime { get; set; }
    // 0x170000E5
    public T segmentInfo_fBeatDuration { get; set; }
    // 0x170000E6
    public T segmentInfo_fBarDuration { get; set; }
    // 0x170000E7
    public TProcessor segmentInfo_fGridDuration { get; set; }
    // 0x170000E8
    public ArrayType segmentInfo_fGridOffset { get; set; }
    // 0x170000E9
    public FieldType musicSyncType { get; set; }
    // 0x170000EA
    public ReturnType userCueName { get; set; }
  }

  // token 0x0200004E
  public class AkObjectInfo
  {
    // 0x04000376
    System.IntPtr swigCPtr;
    // 0x04000377
    bool swigCMemOwn;
    // 0x06000998  slot 65535  RVA 0x01ED9724
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000999  slot 65535  RVA 0x01ED9764
    internal static System.IntPtr getCPtr(AkObjectInfo obj);
    // 0x0600099A  slot 5  RVA 0x01ED97B0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x0600099B  slot 1  RVA 0x01ED9850
    protected virtual void Finalize();
    // 0x0600099C  slot 4  RVA 0x01ED97D8
    public virtual sealed void Dispose();
    // 0x0600099D  slot 6  RVA 0x01ED98C4
    protected virtual void Dispose(bool disposing);
    // 0x0600099E  slot 65535  RVA 0x01ED9A40
    public void set_objID(uint value);
    // 0x0600099F  slot 65535  RVA 0x01ED9AB8
    public uint get_objID();
    // 0x060009A0  slot 65535  RVA 0x01ED9B20
    public void set_parentID(uint value);
    // 0x060009A1  slot 65535  RVA 0x01ED9B98
    public uint get_parentID();
    // 0x060009A2  slot 65535  RVA 0x01ED9C00
    public void set_iDepth(int value);
    // 0x060009A3  slot 65535  RVA 0x01ED9C78
    public int get_iDepth();
    // 0x060009A4  slot 65535  RVA 0x01ED9CE0
    public void Clear();
    // 0x060009A5  slot 65535  RVA 0x01ED9D48
    public static int GetSizeOf();
    // 0x060009A6  slot 65535  RVA 0x01ED9DA4
    public void Clone(AkObjectInfo other);
    // 0x060009A7  slot 65535  RVA 0x01ED9E44
    public void .ctor();
    // 0x170000EB
    public T objID { get; set; }
    // 0x170000EC
    public T parentID { get; set; }
    // 0x170000ED
    public T iDepth { get; set; }
  }

  // token 0x0200004F
  public class AkObstructionOcclusionValues
  {
    // 0x04000378
    System.IntPtr swigCPtr;
    // 0x04000379
    bool swigCMemOwn;
    // 0x060009A8  slot 65535  RVA 0x01EDA0E0
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060009A9  slot 65535  RVA 0x01EDA120
    internal static System.IntPtr getCPtr(AkObstructionOcclusionValues obj);
    // 0x060009AA  slot 5  RVA 0x01EDA16C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060009AB  slot 1  RVA 0x01EDA20C
    protected virtual void Finalize();
    // 0x060009AC  slot 4  RVA 0x01EDA194
    public virtual sealed void Dispose();
    // 0x060009AD  slot 6  RVA 0x01EDA280
    protected virtual void Dispose(bool disposing);
    // 0x060009AE  slot 65535  RVA 0x01EDA3FC
    public void set_occlusion(float value);
    // 0x060009AF  slot 65535  RVA 0x01EDA474
    public float get_occlusion();
    // 0x060009B0  slot 65535  RVA 0x01EDA4DC
    public void set_obstruction(float value);
    // 0x060009B1  slot 65535  RVA 0x01EDA554
    public float get_obstruction();
    // 0x060009B2  slot 65535  RVA 0x01EDA5BC
    public void Clear();
    // 0x060009B3  slot 65535  RVA 0x01EDA624
    public static int GetSizeOf();
    // 0x060009B4  slot 65535  RVA 0x01EDA680
    public void Clone(AkObstructionOcclusionValues other);
    // 0x060009B5  slot 65535  RVA 0x01EDA720
    public void .ctor();
    // 0x170000EE
    public T occlusion { get; set; }
    // 0x170000EF
    public T obstruction { get; set; }
  }

  // token 0x02000050
  public class AkOutputSettings
  {
    // 0x0400037A
    System.IntPtr swigCPtr;
    // 0x0400037B
    bool swigCMemOwn;
    // 0x060009B6  slot 65535  RVA 0x01ED2A94
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060009B7  slot 65535  RVA 0x01ED2A48
    internal static System.IntPtr getCPtr(AkOutputSettings obj);
    // 0x060009B8  slot 5  RVA 0x01EDA9BC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060009B9  slot 1  RVA 0x01EDAA5C
    protected virtual void Finalize();
    // 0x060009BA  slot 4  RVA 0x01EDA9E4
    public virtual sealed void Dispose();
    // 0x060009BB  slot 6  RVA 0x01EDAAD0
    protected virtual void Dispose(bool disposing);
    // 0x060009BC  slot 65535  RVA 0x01EDAC4C
    public void .ctor();
    // 0x060009BD  slot 65535  RVA 0x01EDACCC
    public void .ctor(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig, AkPanningRule in_ePanning);
    // 0x060009BE  slot 65535  RVA 0x01EDADA4
    public void .ctor(string in_szDeviceShareSet, uint in_idDevice, AkChannelConfig in_channelConfig);
    // 0x060009BF  slot 65535  RVA 0x01EDAE74
    public void .ctor(string in_szDeviceShareSet, uint in_idDevice);
    // 0x060009C0  slot 65535  RVA 0x01EDAF0C
    public void .ctor(string in_szDeviceShareSet);
    // 0x060009C1  slot 65535  RVA 0x01ECB1B8
    public void set_audioDeviceShareset(uint value);
    // 0x060009C2  slot 65535  RVA 0x01EDAF9C
    public uint get_audioDeviceShareset();
    // 0x060009C3  slot 65535  RVA 0x01ECB230
    public void set_idDevice(uint value);
    // 0x060009C4  slot 65535  RVA 0x01EDB004
    public uint get_idDevice();
    // 0x060009C5  slot 65535  RVA 0x01ECB2A8
    public void set_ePanningRule(AkPanningRule value);
    // 0x060009C6  slot 65535  RVA 0x01EDB06C
    public AkPanningRule get_ePanningRule();
    // 0x060009C7  slot 65535  RVA 0x01EDB0D4
    public void set_channelConfig(AkChannelConfig value);
    // 0x060009C8  slot 65535  RVA 0x01ECB320
    public AkChannelConfig get_channelConfig();
    // 0x170000F0
    public TProcessor audioDeviceShareset { get; set; }
    // 0x170000F1
    public FieldType idDevice { get; set; }
    // 0x170000F2
    public ReturnType ePanningRule { get; set; }
    // 0x170000F3
    public FieldType channelConfig { get; set; }
  }

  // token 0x02000051
  public sealed enum AkPanningRule
  {
    // 0x0400037C
    int value__;
    // 0x0400037D
    AkPanningRule AkPanningRule_Speakers;
    // 0x0400037E
    AkPanningRule AkPanningRule_Headphones;
  }

  // token 0x02000052
  public class AkPlaylist : AkPlaylistArray
  {
    // 0x0400037F
    System.IntPtr swigCPtr;
    // 0x060009C9  slot 65535  RVA 0x01EDBCB4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060009CA  slot 65535  RVA 0x01EDBD8C
    internal static System.IntPtr getCPtr(AkPlaylist obj);
    // 0x060009CB  slot 5  RVA 0x01EDBDD8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060009CC  slot 6  RVA 0x01EDBE88
    protected virtual void Dispose(bool disposing);
    // 0x060009CD  slot 65535  RVA 0x01EDC190
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, System.IntPtr in_pCustomInfo, uint in_cExternals, AkExternalSourceInfoArray in_pExternalSources);
    // 0x060009CE  slot 65535  RVA 0x01EDC250
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, System.IntPtr in_pCustomInfo, uint in_cExternals);
    // 0x060009CF  slot 65535  RVA 0x01EDC2E8
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay, System.IntPtr in_pCustomInfo);
    // 0x060009D0  slot 65535  RVA 0x01EDC378
    public AKRESULT Enqueue(uint in_audioNodeID, int in_msDelay);
    // 0x060009D1  slot 65535  RVA 0x01EDC3F8
    public AKRESULT Enqueue(uint in_audioNodeID);
    // 0x060009D2  slot 65535  RVA 0x01EDC470
    public void .ctor();
  }

  // token 0x02000053
  public class AkPlaylistArray
  {
    // 0x04000380
    System.IntPtr swigCPtr;
    // 0x04000381
    bool swigCMemOwn;
    // 0x060009D3  slot 65535  RVA 0x01EDBD4C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060009D4  slot 65535  RVA 0x01EDC4E0
    internal static System.IntPtr getCPtr(AkPlaylistArray obj);
    // 0x060009D5  slot 5  RVA 0x01EDBE60
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060009D6  slot 1  RVA 0x01EDC5A4
    protected virtual void Finalize();
    // 0x060009D7  slot 4  RVA 0x01EDC52C
    public virtual sealed void Dispose();
    // 0x060009D8  slot 6  RVA 0x01EDC014
    protected virtual void Dispose(bool disposing);
    // 0x060009D9  slot 65535  RVA 0x01EDC618
    public void .ctor();
    // 0x060009DA  slot 65535  RVA 0x01EDC698
    public AkIterator Begin();
    // 0x060009DB  slot 65535  RVA 0x01EDC744
    public AkIterator End();
    // 0x060009DC  slot 65535  RVA 0x01EDC7F0
    public AkIterator FindEx(AkPlaylistItem in_Item);
    // 0x060009DD  slot 65535  RVA 0x01EDC8D4
    public AkIterator Erase(AkIterator in_rIter);
    // 0x060009DE  slot 65535  RVA 0x01EDC9B8
    public void Erase(uint in_uIndex);
    // 0x060009DF  slot 65535  RVA 0x01EDCA30
    public AkIterator EraseSwap(AkIterator in_rIter);
    // 0x060009E0  slot 65535  RVA 0x01EDCB14
    public void EraseSwap(uint in_uIndex);
    // 0x060009E1  slot 65535  RVA 0x01EDCB8C
    public bool IsGrowingAllowed();
    // 0x060009E2  slot 65535  RVA 0x01EDCBF4
    public AKRESULT Reserve(uint in_ulReserve);
    // 0x060009E3  slot 65535  RVA 0x01EDCC6C
    public uint Reserved();
    // 0x060009E4  slot 65535  RVA 0x01EDCCD4
    public void Term();
    // 0x060009E5  slot 65535  RVA 0x01EDCD3C
    public uint Length();
    // 0x060009E6  slot 65535  RVA 0x01EDCDA4
    public AkPlaylistItem Data();
    // 0x060009E7  slot 65535  RVA 0x01EDCE68
    public bool IsEmpty();
    // 0x060009E8  slot 65535  RVA 0x01EDCED0
    public AkPlaylistItem Exists(AkPlaylistItem in_Item);
    // 0x060009E9  slot 65535  RVA 0x01EDCFCC
    public AkPlaylistItem AddLast();
    // 0x060009EA  slot 65535  RVA 0x01EDD090
    public AkPlaylistItem AddLast(AkPlaylistItem in_rItem);
    // 0x060009EB  slot 65535  RVA 0x01EDD18C
    public AkPlaylistItem Last();
    // 0x060009EC  slot 65535  RVA 0x01EDD234
    public void RemoveLast();
    // 0x060009ED  slot 65535  RVA 0x01EDD29C
    public AKRESULT Remove(AkPlaylistItem in_rItem);
    // 0x060009EE  slot 65535  RVA 0x01EDD33C
    public AKRESULT RemoveSwap(AkPlaylistItem in_rItem);
    // 0x060009EF  slot 65535  RVA 0x01EDD3DC
    public void RemoveAll();
    // 0x060009F0  slot 65535  RVA 0x01EDD444
    public AkPlaylistItem ItemAtIndex(uint uiIndex);
    // 0x060009F1  slot 65535  RVA 0x01EDD4FC
    public AkPlaylistItem Insert(uint in_uIndex);
    // 0x060009F2  slot 65535  RVA 0x01EDD5D0
    public bool GrowArray();
    // 0x060009F3  slot 65535  RVA 0x01EDD638
    public bool GrowArray(uint in_uGrowBy);
    // 0x060009F4  slot 65535  RVA 0x01EDD6B0
    public bool Resize(uint in_uiSize);
    // 0x060009F5  slot 65535  RVA 0x01EDD728
    public void Transfer(AkPlaylistArray in_rSource);
    // 0x060009F6  slot 65535  RVA 0x01EDD7C8
    public AKRESULT Copy(AkPlaylistArray in_rSource);
  }

  // token 0x02000054
  public class AkPlaylistItem
  {
    // 0x04000382
    System.IntPtr swigCPtr;
    // 0x04000383
    bool swigCMemOwn;
    // 0x060009F7  slot 65535  RVA 0x01ED3E3C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x060009F8  slot 65535  RVA 0x01ED3D2C
    internal static System.IntPtr getCPtr(AkPlaylistItem obj);
    // 0x060009F9  slot 5  RVA 0x01EDD868
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x060009FA  slot 1  RVA 0x01EDD908
    protected virtual void Finalize();
    // 0x060009FB  slot 4  RVA 0x01EDD890
    public virtual sealed void Dispose();
    // 0x060009FC  slot 6  RVA 0x01EDD97C
    protected virtual void Dispose(bool disposing);
    // 0x060009FD  slot 65535  RVA 0x01EDDAF8
    public void .ctor();
    // 0x060009FE  slot 65535  RVA 0x01EDDB78
    public void .ctor(AkPlaylistItem in_rCopy);
    // 0x060009FF  slot 65535  RVA 0x01EDDC30
    public AkPlaylistItem Assign(AkPlaylistItem in_rCopy);
    // 0x06000A00  slot 65535  RVA 0x01EDDD10
    public bool IsEqualTo(AkPlaylistItem in_rCopy);
    // 0x06000A01  slot 65535  RVA 0x01EDDDB0
    public AKRESULT SetExternalSources(uint in_nExternalSrc, AkExternalSourceInfoArray in_pExternalSrc);
    // 0x06000A02  slot 65535  RVA 0x01EDDE48
    public void set_audioNodeID(uint value);
    // 0x06000A03  slot 65535  RVA 0x01EDDEC0
    public uint get_audioNodeID();
    // 0x06000A04  slot 65535  RVA 0x01EDDF28
    public void set_msDelay(int value);
    // 0x06000A05  slot 65535  RVA 0x01EDDFA0
    public int get_msDelay();
    // 0x06000A06  slot 65535  RVA 0x01EDE008
    public void set_pCustomInfo(System.IntPtr value);
    // 0x06000A07  slot 65535  RVA 0x01EDE080
    public System.IntPtr get_pCustomInfo();
    // 0x170000F4
    public TProcessor audioNodeID { get; set; }
    // 0x170000F5
    public FieldType msDelay { get; set; }
    // 0x170000F6
    public ReturnType pCustomInfo { get; set; }
  }

  // token 0x02000055
  public sealed enum AkPluginType
  {
    // 0x04000384
    int value__;
    // 0x04000385
    AkPluginType AkPluginTypeNone;
    // 0x04000386
    AkPluginType AkPluginTypeCodec;
    // 0x04000387
    AkPluginType AkPluginTypeSource;
    // 0x04000388
    AkPluginType AkPluginTypeEffect;
    // 0x04000389
    AkPluginType AkPluginTypeMixer;
    // 0x0400038A
    AkPluginType AkPluginTypeSink;
    // 0x0400038B
    AkPluginType AkPluginTypeGlobalExtension;
    // 0x0400038C
    AkPluginType AkPluginTypeMetadata;
    // 0x0400038D
    AkPluginType AkPluginTypeMask;
  }

  // token 0x02000056
  public class AkPositioningData
  {
    // 0x0400038E
    System.IntPtr swigCPtr;
    // 0x0400038F
    bool swigCMemOwn;
    // 0x06000A08  slot 65535  RVA 0x01EDE660
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A09  slot 65535  RVA 0x01EDE6A0
    internal static System.IntPtr getCPtr(AkPositioningData obj);
    // 0x06000A0A  slot 5  RVA 0x01EDE6EC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A0B  slot 1  RVA 0x01EDE78C
    protected virtual void Finalize();
    // 0x06000A0C  slot 4  RVA 0x01EDE714
    public virtual sealed void Dispose();
    // 0x06000A0D  slot 6  RVA 0x01EDE800
    protected virtual void Dispose(bool disposing);
    // 0x06000A0E  slot 65535  RVA 0x01EDE97C
    public void set_threeD(Ak3dData value);
    // 0x06000A0F  slot 65535  RVA 0x01EDEA1C
    public Ak3dData get_threeD();
    // 0x06000A10  slot 65535  RVA 0x01EDEAE0
    public void set_behavioral(AkBehavioralPositioningData value);
    // 0x06000A11  slot 65535  RVA 0x01EDEB80
    public AkBehavioralPositioningData get_behavioral();
    // 0x06000A12  slot 65535  RVA 0x01EDEC44
    public void .ctor();
    // 0x170000F7
    public T threeD { get; set; }
    // 0x170000F8
    public T behavioral { get; set; }
  }

  // token 0x02000057
  public class AkPositioningInfo
  {
    // 0x04000390
    System.IntPtr swigCPtr;
    // 0x04000391
    bool swigCMemOwn;
    // 0x06000A13  slot 65535  RVA 0x01EDECC4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A14  slot 65535  RVA 0x01EDED04
    internal static System.IntPtr getCPtr(AkPositioningInfo obj);
    // 0x06000A15  slot 5  RVA 0x01EDED50
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A16  slot 1  RVA 0x01EDEDF0
    protected virtual void Finalize();
    // 0x06000A17  slot 4  RVA 0x01EDED78
    public virtual sealed void Dispose();
    // 0x06000A18  slot 6  RVA 0x01EDEE64
    protected virtual void Dispose(bool disposing);
    // 0x06000A19  slot 65535  RVA 0x01EDEFE0
    public void set_fCenterPct(float value);
    // 0x06000A1A  slot 65535  RVA 0x01EDF058
    public float get_fCenterPct();
    // 0x06000A1B  slot 65535  RVA 0x01EDF0C0
    public void set_pannerType(AkSpeakerPanningType value);
    // 0x06000A1C  slot 65535  RVA 0x01EDF138
    public AkSpeakerPanningType get_pannerType();
    // 0x06000A1D  slot 65535  RVA 0x01EDF1A0
    public void set_e3dPositioningType(Ak3DPositionType value);
    // 0x06000A1E  slot 65535  RVA 0x01EDF218
    public Ak3DPositionType get_e3dPositioningType();
    // 0x06000A1F  slot 65535  RVA 0x01EDF280
    public void set_bHoldEmitterPosAndOrient(bool value);
    // 0x06000A20  slot 65535  RVA 0x01EDF2F8
    public bool get_bHoldEmitterPosAndOrient();
    // 0x06000A21  slot 65535  RVA 0x01EDF360
    public void set_e3DSpatializationMode(Ak3DSpatializationMode value);
    // 0x06000A22  slot 65535  RVA 0x01EDF3D8
    public Ak3DSpatializationMode get_e3DSpatializationMode();
    // 0x06000A23  slot 65535  RVA 0x01EDF440
    public void set_bEnableAttenuation(bool value);
    // 0x06000A24  slot 65535  RVA 0x01EDF4B8
    public bool get_bEnableAttenuation();
    // 0x06000A25  slot 65535  RVA 0x01EDF520
    public void set_bUseConeAttenuation(bool value);
    // 0x06000A26  slot 65535  RVA 0x01EDF598
    public bool get_bUseConeAttenuation();
    // 0x06000A27  slot 65535  RVA 0x01EDF600
    public void set_fInnerAngle(float value);
    // 0x06000A28  slot 65535  RVA 0x01EDF678
    public float get_fInnerAngle();
    // 0x06000A29  slot 65535  RVA 0x01EDF6E0
    public void set_fOuterAngle(float value);
    // 0x06000A2A  slot 65535  RVA 0x01EDF758
    public float get_fOuterAngle();
    // 0x06000A2B  slot 65535  RVA 0x01EDF7C0
    public void set_fConeMaxAttenuation(float value);
    // 0x06000A2C  slot 65535  RVA 0x01EDF838
    public float get_fConeMaxAttenuation();
    // 0x06000A2D  slot 65535  RVA 0x01EDF8A0
    public void set_LPFCone(float value);
    // 0x06000A2E  slot 65535  RVA 0x01EDF918
    public float get_LPFCone();
    // 0x06000A2F  slot 65535  RVA 0x01EDF980
    public void set_HPFCone(float value);
    // 0x06000A30  slot 65535  RVA 0x01EDF9F8
    public float get_HPFCone();
    // 0x06000A31  slot 65535  RVA 0x01EDFA60
    public void set_fMaxDistance(float value);
    // 0x06000A32  slot 65535  RVA 0x01EDFAD8
    public float get_fMaxDistance();
    // 0x06000A33  slot 65535  RVA 0x01EDFB40
    public void set_fVolDryAtMaxDist(float value);
    // 0x06000A34  slot 65535  RVA 0x01EDFBB8
    public float get_fVolDryAtMaxDist();
    // 0x06000A35  slot 65535  RVA 0x01EDFC20
    public void set_fVolAuxGameDefAtMaxDist(float value);
    // 0x06000A36  slot 65535  RVA 0x01EDFC98
    public float get_fVolAuxGameDefAtMaxDist();
    // 0x06000A37  slot 65535  RVA 0x01EDFD00
    public void set_fVolAuxUserDefAtMaxDist(float value);
    // 0x06000A38  slot 65535  RVA 0x01EDFD78
    public float get_fVolAuxUserDefAtMaxDist();
    // 0x06000A39  slot 65535  RVA 0x01EDFDE0
    public void set_LPFValueAtMaxDist(float value);
    // 0x06000A3A  slot 65535  RVA 0x01EDFE58
    public float get_LPFValueAtMaxDist();
    // 0x06000A3B  slot 65535  RVA 0x01EDFEC0
    public void set_HPFValueAtMaxDist(float value);
    // 0x06000A3C  slot 65535  RVA 0x01EDFF38
    public float get_HPFValueAtMaxDist();
    // 0x06000A3D  slot 65535  RVA 0x01EDFFA0
    public void .ctor();
    // 0x170000F9
    public T fCenterPct { get; set; }
    // 0x170000FA
    public T pannerType { get; set; }
    // 0x170000FB
    public T e3dPositioningType { get; set; }
    // 0x170000FC
    public ArrayType bHoldEmitterPosAndOrient { get; set; }
    // 0x170000FD
    public ReturnType e3DSpatializationMode { get; set; }
    // 0x170000FE
    public FieldType bEnableAttenuation { get; set; }
    // 0x170000FF
    public FieldType bUseConeAttenuation { get; set; }
    // 0x17000100
    public ReturnType fInnerAngle { get; set; }
    // 0x17000101
    public ReturnType fOuterAngle { get; set; }
    // 0x17000102
    public ReturnType fConeMaxAttenuation { get; set; }
    // 0x17000103
    public T LPFCone { get; set; }
    // 0x17000104
    public FieldType HPFCone { get; set; }
    // 0x17000105
    public FieldType fMaxDistance { get; set; }
    // 0x17000106
    public U fVolDryAtMaxDist { get; set; }
    // 0x17000107
    public T fVolAuxGameDefAtMaxDist { get; set; }
    // 0x17000108
    public T fVolAuxUserDefAtMaxDist { get; set; }
    // 0x17000109
    public T LPFValueAtMaxDist { get; set; }
    // 0x1700010A
    public T HPFValueAtMaxDist { get; set; }
  }

  // token 0x02000058
  public sealed enum AkPreparationType
  {
    // 0x04000392
    int value__;
    // 0x04000393
    AkPreparationType Preparation_Load;
    // 0x04000394
    AkPreparationType Preparation_Unload;
    // 0x04000395
    AkPreparationType Preparation_LoadAndDecode;
  }

  // token 0x02000059
  public sealed enum AkQueryRTPCValue
  {
    // 0x04000396
    int value__;
    // 0x04000397
    AkQueryRTPCValue RTPCValue_Default;
    // 0x04000398
    AkQueryRTPCValue RTPCValue_Global;
    // 0x04000399
    AkQueryRTPCValue RTPCValue_GameObject;
    // 0x0400039A
    AkQueryRTPCValue RTPCValue_PlayingID;
    // 0x0400039B
    AkQueryRTPCValue RTPCValue_Unavailable;
  }

  // token 0x0200005A
  public class AkRamp
  {
    // 0x0400039C
    System.IntPtr swigCPtr;
    // 0x0400039D
    bool swigCMemOwn;
    // 0x06000A3E  slot 65535  RVA 0x01EE0020
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A3F  slot 65535  RVA 0x01EE0060
    internal static System.IntPtr getCPtr(AkRamp obj);
    // 0x06000A40  slot 5  RVA 0x01EE00AC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A41  slot 1  RVA 0x01EE014C
    protected virtual void Finalize();
    // 0x06000A42  slot 4  RVA 0x01EE00D4
    public virtual sealed void Dispose();
    // 0x06000A43  slot 6  RVA 0x01EE01C0
    protected virtual void Dispose(bool disposing);
    // 0x06000A44  slot 65535  RVA 0x01EE033C
    public void .ctor();
    // 0x06000A45  slot 65535  RVA 0x01EE03BC
    public void .ctor(float in_fPrev, float in_fNext);
    // 0x06000A46  slot 65535  RVA 0x01EE0454
    public void set_fPrev(float value);
    // 0x06000A47  slot 65535  RVA 0x01EE04CC
    public float get_fPrev();
    // 0x06000A48  slot 65535  RVA 0x01EE0534
    public void set_fNext(float value);
    // 0x06000A49  slot 65535  RVA 0x01EE05AC
    public float get_fNext();
    // 0x1700010B
    public T fPrev { get; set; }
    // 0x1700010C
    public T fNext { get; set; }
  }

  // token 0x0200005B
  public class AkReflectionPathInfo
  {
    // 0x0400039E
    System.IntPtr swigCPtr;
    // 0x0400039F
    bool swigCMemOwn;
    // 0x06000A4A  slot 65535  RVA 0x01EE0614
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A4B  slot 65535  RVA 0x01EE0654
    internal static System.IntPtr getCPtr(AkReflectionPathInfo obj);
    // 0x06000A4C  slot 5  RVA 0x01EE06A0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A4D  slot 1  RVA 0x01EE0740
    protected virtual void Finalize();
    // 0x06000A4E  slot 4  RVA 0x01EE06C8
    public virtual sealed void Dispose();
    // 0x06000A4F  slot 6  RVA 0x01EE07B4
    protected virtual void Dispose(bool disposing);
    // 0x06000A50  slot 65535  RVA 0x01EE0930
    public void set_imageSource(UnityEngine.Vector3 value);
    // 0x06000A51  slot 65535  RVA 0x01EE09C0
    public UnityEngine.Vector3 get_imageSource();
    // 0x06000A52  slot 65535  RVA 0x01EE0A28
    public void set_numPathPoints(uint value);
    // 0x06000A53  slot 65535  RVA 0x01EE0AA0
    public uint get_numPathPoints();
    // 0x06000A54  slot 65535  RVA 0x01EE0B08
    public void set_numReflections(uint value);
    // 0x06000A55  slot 65535  RVA 0x01EE0B80
    public uint get_numReflections();
    // 0x06000A56  slot 65535  RVA 0x01EE0BE8
    public void set_level(float value);
    // 0x06000A57  slot 65535  RVA 0x01EE0C60
    public float get_level();
    // 0x06000A58  slot 65535  RVA 0x01EE0CC8
    public void set_isOccluded(bool value);
    // 0x06000A59  slot 65535  RVA 0x01EE0D40
    public bool get_isOccluded();
    // 0x06000A5A  slot 65535  RVA 0x01EE0DA8
    public static int GetSizeOf();
    // 0x06000A5B  slot 65535  RVA 0x01EE0E04
    public UnityEngine.Vector3 GetPathPoint(uint idx);
    // 0x06000A5C  slot 65535  RVA 0x01EE0E7C
    public AkAcousticSurface GetAcousticSurface(uint idx);
    // 0x06000A5D  slot 65535  RVA 0x01EE0F34
    public float GetDiffraction(uint idx);
    // 0x06000A5E  slot 65535  RVA 0x01EE0FAC
    public void Clone(AkReflectionPathInfo other);
    // 0x06000A5F  slot 65535  RVA 0x01EE104C
    public void .ctor();
    // 0x1700010D
    public T imageSource { get; set; }
    // 0x1700010E
    public T numPathPoints { get; set; }
    // 0x1700010F
    public T numReflections { get; set; }
    // 0x17000110
    public ArrayType level { get; set; }
    // 0x17000111
    public ReturnType isOccluded { get; set; }
  }

  // token 0x0200005C
  public class AkResourceMonitorDataSummary
  {
    // 0x040003A0
    System.IntPtr swigCPtr;
    // 0x040003A1
    bool swigCMemOwn;
    // 0x06000A60  slot 65535  RVA 0x01EE1284
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A61  slot 65535  RVA 0x01EE12C4
    internal static System.IntPtr getCPtr(AkResourceMonitorDataSummary obj);
    // 0x06000A62  slot 5  RVA 0x01EE1310
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A63  slot 1  RVA 0x01EE13B0
    protected virtual void Finalize();
    // 0x06000A64  slot 4  RVA 0x01EE1338
    public virtual sealed void Dispose();
    // 0x06000A65  slot 6  RVA 0x01EE1424
    protected virtual void Dispose(bool disposing);
    // 0x06000A66  slot 65535  RVA 0x01EE15A0
    public void set_totalCPU(float value);
    // 0x06000A67  slot 65535  RVA 0x01EE1618
    public float get_totalCPU();
    // 0x06000A68  slot 65535  RVA 0x01EE1680
    public void set_pluginCPU(float value);
    // 0x06000A69  slot 65535  RVA 0x01EE16F8
    public float get_pluginCPU();
    // 0x06000A6A  slot 65535  RVA 0x01EE1760
    public void set_physicalVoices(uint value);
    // 0x06000A6B  slot 65535  RVA 0x01EE17D8
    public uint get_physicalVoices();
    // 0x06000A6C  slot 65535  RVA 0x01EE1840
    public void set_virtualVoices(uint value);
    // 0x06000A6D  slot 65535  RVA 0x01EE18B8
    public uint get_virtualVoices();
    // 0x06000A6E  slot 65535  RVA 0x01EE1920
    public void set_totalVoices(uint value);
    // 0x06000A6F  slot 65535  RVA 0x01EE1998
    public uint get_totalVoices();
    // 0x06000A70  slot 65535  RVA 0x01EE1A00
    public void set_nbActiveEvents(uint value);
    // 0x06000A71  slot 65535  RVA 0x01EE1A78
    public uint get_nbActiveEvents();
    // 0x06000A72  slot 65535  RVA 0x01EE1AE0
    public void .ctor();
    // 0x17000112
    public T totalCPU { get; set; }
    // 0x17000113
    public T pluginCPU { get; set; }
    // 0x17000114
    public T physicalVoices { get; set; }
    // 0x17000115
    public ArrayType virtualVoices { get; set; }
    // 0x17000116
    public ReturnType totalVoices { get; set; }
    // 0x17000117
    public FieldType nbActiveEvents { get; set; }
  }

  // token 0x0200005D
  public class AkRoomParams
  {
    // 0x040003A2
    System.IntPtr swigCPtr;
    // 0x040003A3
    bool swigCMemOwn;
    // 0x06000A73  slot 65535  RVA 0x01EE1B60
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A74  slot 65535  RVA 0x01EE1BA0
    internal static System.IntPtr getCPtr(AkRoomParams obj);
    // 0x06000A75  slot 5  RVA 0x01EE1BEC
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A76  slot 1  RVA 0x01EE1C8C
    protected virtual void Finalize();
    // 0x06000A77  slot 4  RVA 0x01EE1C14
    public virtual sealed void Dispose();
    // 0x06000A78  slot 6  RVA 0x01EE1D00
    protected virtual void Dispose(bool disposing);
    // 0x06000A79  slot 65535  RVA 0x01EE1E7C
    public void .ctor();
    // 0x06000A7A  slot 65535  RVA 0x01EE1EFC
    public void .ctor(AkRoomParams in_rhs);
    // 0x06000A7B  slot 65535  RVA 0x01EE1FB4
    public void set_Front(UnityEngine.Vector3 value);
    // 0x06000A7C  slot 65535  RVA 0x01EE2044
    public UnityEngine.Vector3 get_Front();
    // 0x06000A7D  slot 65535  RVA 0x01EE20AC
    public void set_Up(UnityEngine.Vector3 value);
    // 0x06000A7E  slot 65535  RVA 0x01EE213C
    public UnityEngine.Vector3 get_Up();
    // 0x06000A7F  slot 65535  RVA 0x01EE21A4
    public void set_ReverbAuxBus(uint value);
    // 0x06000A80  slot 65535  RVA 0x01EE221C
    public uint get_ReverbAuxBus();
    // 0x06000A81  slot 65535  RVA 0x01EE2284
    public void set_ReverbLevel(float value);
    // 0x06000A82  slot 65535  RVA 0x01EE22FC
    public float get_ReverbLevel();
    // 0x06000A83  slot 65535  RVA 0x01EE2364
    public void set_TransmissionLoss(float value);
    // 0x06000A84  slot 65535  RVA 0x01EE23DC
    public float get_TransmissionLoss();
    // 0x06000A85  slot 65535  RVA 0x01EE2444
    public void set_RoomGameObj_AuxSendLevelToSelf(float value);
    // 0x06000A86  slot 65535  RVA 0x01EE24BC
    public float get_RoomGameObj_AuxSendLevelToSelf();
    // 0x06000A87  slot 65535  RVA 0x01EE2524
    public void set_RoomGameObj_KeepRegistered(bool value);
    // 0x06000A88  slot 65535  RVA 0x01EE259C
    public bool get_RoomGameObj_KeepRegistered();
    // 0x17000118
    public T Front { get; set; }
    // 0x17000119
    public T Up { get; set; }
    // 0x1700011A
    public ArrayType ReverbAuxBus { get; set; }
    // 0x1700011B
    public ReturnType ReverbLevel { get; set; }
    // 0x1700011C
    public FieldType TransmissionLoss { get; set; }
    // 0x1700011D
    public FieldType RoomGameObj_AuxSendLevelToSelf { get; set; }
    // 0x1700011E
    public ReturnType RoomGameObj_KeepRegistered { get; set; }
  }

  // token 0x0200005E
  public class AkSegmentInfo
  {
    // 0x040003A4
    System.IntPtr swigCPtr;
    // 0x040003A5
    bool swigCMemOwn;
    // 0x06000A89  slot 65535  RVA 0x01EE2604
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000A8A  slot 65535  RVA 0x01EE2644
    internal static System.IntPtr getCPtr(AkSegmentInfo obj);
    // 0x06000A8B  slot 5  RVA 0x01EE2690
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000A8C  slot 1  RVA 0x01EE2730
    protected virtual void Finalize();
    // 0x06000A8D  slot 4  RVA 0x01EE26B8
    public virtual sealed void Dispose();
    // 0x06000A8E  slot 6  RVA 0x01EE27A4
    protected virtual void Dispose(bool disposing);
    // 0x06000A8F  slot 65535  RVA 0x01EE2920
    public void set_iCurrentPosition(int value);
    // 0x06000A90  slot 65535  RVA 0x01EE2998
    public int get_iCurrentPosition();
    // 0x06000A91  slot 65535  RVA 0x01EE2A00
    public void set_iPreEntryDuration(int value);
    // 0x06000A92  slot 65535  RVA 0x01EE2A78
    public int get_iPreEntryDuration();
    // 0x06000A93  slot 65535  RVA 0x01EE2AE0
    public void set_iActiveDuration(int value);
    // 0x06000A94  slot 65535  RVA 0x01EE2B58
    public int get_iActiveDuration();
    // 0x06000A95  slot 65535  RVA 0x01EE2BC0
    public void set_iPostExitDuration(int value);
    // 0x06000A96  slot 65535  RVA 0x01EE2C38
    public int get_iPostExitDuration();
    // 0x06000A97  slot 65535  RVA 0x01EE2CA0
    public void set_iRemainingLookAheadTime(int value);
    // 0x06000A98  slot 65535  RVA 0x01EE2D18
    public int get_iRemainingLookAheadTime();
    // 0x06000A99  slot 65535  RVA 0x01EE2D80
    public void set_fBeatDuration(float value);
    // 0x06000A9A  slot 65535  RVA 0x01EE2DF8
    public float get_fBeatDuration();
    // 0x06000A9B  slot 65535  RVA 0x01EE2E60
    public void set_fBarDuration(float value);
    // 0x06000A9C  slot 65535  RVA 0x01EE2ED8
    public float get_fBarDuration();
    // 0x06000A9D  slot 65535  RVA 0x01EE2F40
    public void set_fGridDuration(float value);
    // 0x06000A9E  slot 65535  RVA 0x01EE2FB8
    public float get_fGridDuration();
    // 0x06000A9F  slot 65535  RVA 0x01EE3020
    public void set_fGridOffset(float value);
    // 0x06000AA0  slot 65535  RVA 0x01EE3098
    public float get_fGridOffset();
    // 0x06000AA1  slot 65535  RVA 0x01EE3100
    public void .ctor();
    // 0x1700011F
    public T iCurrentPosition { get; set; }
    // 0x17000120
    public T iPreEntryDuration { get; set; }
    // 0x17000121
    public T iActiveDuration { get; set; }
    // 0x17000122
    public ArrayType iPostExitDuration { get; set; }
    // 0x17000123
    public ReturnType iRemainingLookAheadTime { get; set; }
    // 0x17000124
    public FieldType fBeatDuration { get; set; }
    // 0x17000125
    public FieldType fBarDuration { get; set; }
    // 0x17000126
    public ReturnType fGridDuration { get; set; }
    // 0x17000127
    public ReturnType fGridOffset { get; set; }
  }

  // token 0x0200005F
  public class AkSerializedCallbackHeader
  {
    // 0x040003A6
    System.IntPtr swigCPtr;
    // 0x040003A7
    bool swigCMemOwn;
    // 0x06000AA2  slot 65535  RVA 0x01EE3180
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000AA3  slot 65535  RVA 0x01EE31C0
    internal static System.IntPtr getCPtr(AkSerializedCallbackHeader obj);
    // 0x06000AA4  slot 5  RVA 0x01EE320C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AA5  slot 1  RVA 0x01EE32AC
    protected virtual void Finalize();
    // 0x06000AA6  slot 4  RVA 0x01EE3234
    public virtual sealed void Dispose();
    // 0x06000AA7  slot 6  RVA 0x01EE3320
    protected virtual void Dispose(bool disposing);
    // 0x06000AA8  slot 65535  RVA 0x01EE349C
    public System.IntPtr get_pPackage();
    // 0x06000AA9  slot 65535  RVA 0x01EE3504
    public uint get_eType();
    // 0x06000AAA  slot 65535  RVA 0x01EE356C
    public System.IntPtr GetData();
    // 0x06000AAB  slot 65535  RVA 0x01EE35D4
    public AkSerializedCallbackHeader get_pNext();
    // 0x06000AAC  slot 65535  RVA 0x01EE3698
    public void .ctor();
    // 0x17000128
    public T pPackage { get; set; }
    // 0x17000129
    public T eType { get; set; }
    // 0x1700012A
    public T pNext { get; set; }
  }

  // token 0x02000060
  public sealed enum AkSourceChannelOrdering
  {
    // 0x040003A8
    int value__;
    // 0x040003A9
    AkSourceChannelOrdering SourceChannelOrdering_Standard;
    // 0x040003AA
    AkSourceChannelOrdering SourceChannelOrdering_Film;
    // 0x040003AB
    AkSourceChannelOrdering SourceChannelOrdering_FuMa;
  }

  // token 0x02000061
  public class AkSourceSettings
  {
    // 0x040003AC
    System.IntPtr swigCPtr;
    // 0x040003AD
    bool swigCMemOwn;
    // 0x06000AAD  slot 65535  RVA 0x02EB0C4C
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000AAE  slot 65535  RVA 0x02EB0C8C
    internal static System.IntPtr getCPtr(AkSourceSettings obj);
    // 0x06000AAF  slot 5  RVA 0x02EB0CD8
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AB0  slot 1  RVA 0x02EB0D78
    protected virtual void Finalize();
    // 0x06000AB1  slot 4  RVA 0x02EB0D00
    public virtual sealed void Dispose();
    // 0x06000AB2  slot 6  RVA 0x02EB0DEC
    protected virtual void Dispose(bool disposing);
    // 0x06000AB3  slot 65535  RVA 0x02EB0F64
    public void set_sourceID(uint value);
    // 0x06000AB4  slot 65535  RVA 0x02EB0FD8
    public uint get_sourceID();
    // 0x06000AB5  slot 65535  RVA 0x02EB103C
    public void set_pMediaMemory(System.IntPtr value);
    // 0x06000AB6  slot 65535  RVA 0x02EB10B0
    public System.IntPtr get_pMediaMemory();
    // 0x06000AB7  slot 65535  RVA 0x02EB1114
    public void set_uMediaSize(uint value);
    // 0x06000AB8  slot 65535  RVA 0x02EB1188
    public uint get_uMediaSize();
    // 0x06000AB9  slot 65535  RVA 0x02EB11EC
    public void Clear();
    // 0x06000ABA  slot 65535  RVA 0x02EB1250
    public static int GetSizeOf();
    // 0x06000ABB  slot 65535  RVA 0x02EB12A8
    public void Clone(AkSourceSettings other);
    // 0x06000ABC  slot 65535  RVA 0x02EB1344
    public void .ctor();
    // 0x1700012B
    public T sourceID { get; set; }
    // 0x1700012C
    public T pMediaMemory { get; set; }
    // 0x1700012D
    public T uMediaSize { get; set; }
  }

  // token 0x02000062
  public class AkSpatialAudioInitSettings
  {
    // 0x040003AE
    System.IntPtr swigCPtr;
    // 0x040003AF
    bool swigCMemOwn;
    // 0x06000ABD  slot 65535  RVA 0x02EB15D0
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000ABE  slot 65535  RVA 0x02EB1610
    internal static System.IntPtr getCPtr(AkSpatialAudioInitSettings obj);
    // 0x06000ABF  slot 5  RVA 0x02EB165C
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AC0  slot 1  RVA 0x02EB16FC
    protected virtual void Finalize();
    // 0x06000AC1  slot 4  RVA 0x02EB1684
    public virtual sealed void Dispose();
    // 0x06000AC2  slot 6  RVA 0x02EB1770
    protected virtual void Dispose(bool disposing);
    // 0x06000AC3  slot 65535  RVA 0x02EB18E8
    public void .ctor();
    // 0x06000AC4  slot 65535  RVA 0x02EB1964
    public void set_uMaxSoundPropagationDepth(uint value);
    // 0x06000AC5  slot 65535  RVA 0x02EB19D8
    public uint get_uMaxSoundPropagationDepth();
    // 0x06000AC6  slot 65535  RVA 0x02EB1A3C
    public void set_fMovementThreshold(float value);
    // 0x06000AC7  slot 65535  RVA 0x02EB1AB0
    public float get_fMovementThreshold();
    // 0x06000AC8  slot 65535  RVA 0x02EB1B14
    public void set_uNumberOfPrimaryRays(uint value);
    // 0x06000AC9  slot 65535  RVA 0x02EB1B88
    public uint get_uNumberOfPrimaryRays();
    // 0x06000ACA  slot 65535  RVA 0x02EB1BEC
    public void set_uMaxReflectionOrder(uint value);
    // 0x06000ACB  slot 65535  RVA 0x02EB1C60
    public uint get_uMaxReflectionOrder();
    // 0x06000ACC  slot 65535  RVA 0x02EB1CC4
    public void set_fMaxPathLength(float value);
    // 0x06000ACD  slot 65535  RVA 0x02EB1D38
    public float get_fMaxPathLength();
    // 0x06000ACE  slot 65535  RVA 0x02EB1D9C
    public void set_fCPULimitPercentage(float value);
    // 0x06000ACF  slot 65535  RVA 0x02EB1E10
    public float get_fCPULimitPercentage();
    // 0x06000AD0  slot 65535  RVA 0x02EB1E74
    public void set_bEnableDiffractionOnReflection(bool value);
    // 0x06000AD1  slot 65535  RVA 0x02EB1EE8
    public bool get_bEnableDiffractionOnReflection();
    // 0x06000AD2  slot 65535  RVA 0x02EB1F4C
    public void set_bEnableGeometricDiffractionAndTransmission(bool value);
    // 0x06000AD3  slot 65535  RVA 0x02EB1FC0
    public bool get_bEnableGeometricDiffractionAndTransmission();
    // 0x06000AD4  slot 65535  RVA 0x02EB2024
    public void set_bCalcEmitterVirtualPosition(bool value);
    // 0x06000AD5  slot 65535  RVA 0x02EB2098
    public bool get_bCalcEmitterVirtualPosition();
    // 0x06000AD6  slot 65535  RVA 0x02EB20FC
    public void set_bUseObstruction(bool value);
    // 0x06000AD7  slot 65535  RVA 0x02EB2170
    public bool get_bUseObstruction();
    // 0x06000AD8  slot 65535  RVA 0x02EB21D4
    public void set_bUseOcclusion(bool value);
    // 0x06000AD9  slot 65535  RVA 0x02EB2248
    public bool get_bUseOcclusion();
    // 0x1700012E
    public T uMaxSoundPropagationDepth { get; set; }
    // 0x1700012F
    public T fMovementThreshold { get; set; }
    // 0x17000130
    public TProcessor uNumberOfPrimaryRays { get; set; }
    // 0x17000131
    public FieldType uMaxReflectionOrder { get; set; }
    // 0x17000132
    public ReturnType fMaxPathLength { get; set; }
    // 0x17000133
    public FieldType fCPULimitPercentage { get; set; }
    // 0x17000134
    public FieldType bEnableDiffractionOnReflection { get; set; }
    // 0x17000135
    public ReturnType bEnableGeometricDiffractionAndTransmission { get; set; }
    // 0x17000136
    public ReturnType bCalcEmitterVirtualPosition { get; set; }
    // 0x17000137
    public T bUseObstruction { get; set; }
    // 0x17000138
    public FieldType bUseOcclusion { get; set; }
  }

  // token 0x02000063
  public sealed enum AkSpeakerPanningType
  {
    // 0x040003B0
    int value__;
    // 0x040003B1
    AkSpeakerPanningType AK_DirectSpeakerAssignment;
    // 0x040003B2
    AkSpeakerPanningType AK_BalanceFadeHeight;
    // 0x040003B3
    AkSpeakerPanningType AK_SteeringPanner;
  }

  // token 0x02000064
  public class AkStreamMgrSettings
  {
    // 0x040003B4
    System.IntPtr swigCPtr;
    // 0x040003B5
    bool swigCMemOwn;
    // 0x06000ADA  slot 65535  RVA 0x02EB22AC
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000ADB  slot 65535  RVA 0x02EB22EC
    internal static System.IntPtr getCPtr(AkStreamMgrSettings obj);
    // 0x06000ADC  slot 5  RVA 0x02EB2338
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000ADD  slot 1  RVA 0x02EB23D8
    protected virtual void Finalize();
    // 0x06000ADE  slot 4  RVA 0x02EB2360
    public virtual sealed void Dispose();
    // 0x06000ADF  slot 6  RVA 0x02EB244C
    protected virtual void Dispose(bool disposing);
  }

  // token 0x02000065
  public class AkTaskContext
  {
    // 0x040003B6
    System.IntPtr swigCPtr;
    // 0x040003B7
    bool swigCMemOwn;
    // 0x06000AE0  slot 65535  RVA 0x02EB25C4
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000AE1  slot 65535  RVA 0x02EB2604
    internal static System.IntPtr getCPtr(AkTaskContext obj);
    // 0x06000AE2  slot 5  RVA 0x02EB2650
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AE3  slot 1  RVA 0x02EB26F0
    protected virtual void Finalize();
    // 0x06000AE4  slot 4  RVA 0x02EB2678
    public virtual sealed void Dispose();
    // 0x06000AE5  slot 6  RVA 0x02EB2764
    protected virtual void Dispose(bool disposing);
    // 0x06000AE6  slot 65535  RVA 0x02EB28DC
    public void set_uIdxThread(uint value);
    // 0x06000AE7  slot 65535  RVA 0x02EB2950
    public uint get_uIdxThread();
    // 0x06000AE8  slot 65535  RVA 0x02EB29B4
    public void .ctor();
    // 0x17000139
    public T uIdxThread { get; set; }
  }

  // token 0x02000066
  public class AkTransform
  {
    // 0x040003B8
    System.IntPtr swigCPtr;
    // 0x040003B9
    bool swigCMemOwn;
    // 0x06000AE9  slot 65535  RVA 0x02EB3124
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000AEA  slot 65535  RVA 0x02EB3164
    internal static System.IntPtr getCPtr(AkTransform obj);
    // 0x06000AEB  slot 5  RVA 0x02EB31B0
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AEC  slot 1  RVA 0x02EB3250
    protected virtual void Finalize();
    // 0x06000AED  slot 4  RVA 0x02EB31D8
    public virtual sealed void Dispose();
    // 0x06000AEE  slot 6  RVA 0x02EB32C4
    protected virtual void Dispose(bool disposing);
    // 0x06000AEF  slot 65535  RVA 0x02EB343C
    public UnityEngine.Vector3 Position();
    // 0x06000AF0  slot 65535  RVA 0x02EB34A0
    public UnityEngine.Vector3 OrientationFront();
    // 0x06000AF1  slot 65535  RVA 0x02EB3504
    public UnityEngine.Vector3 OrientationTop();
    // 0x06000AF2  slot 65535  RVA 0x02EB3568
    public void Set(UnityEngine.Vector3 in_position, UnityEngine.Vector3 in_orientationFront, UnityEngine.Vector3 in_orientationTop);
    // 0x06000AF3  slot 65535  RVA 0x02EB3674
    public void Set(float in_positionX, float in_positionY, float in_positionZ, float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ);
    // 0x06000AF4  slot 65535  RVA 0x02EB3798
    public void SetPosition(UnityEngine.Vector3 in_position);
    // 0x06000AF5  slot 65535  RVA 0x02EB3824
    public void SetPosition(float in_x, float in_y, float in_z);
    // 0x06000AF6  slot 65535  RVA 0x02EB38B0
    public void SetOrientation(UnityEngine.Vector3 in_orientationFront, UnityEngine.Vector3 in_orientationTop);
    // 0x06000AF7  slot 65535  RVA 0x02EB395C
    public void SetOrientation(float in_orientFrontX, float in_orientFrontY, float in_orientFrontZ, float in_orientTopX, float in_orientTopY, float in_orientTopZ);
    // 0x06000AF8  slot 65535  RVA 0x02EB3A08
    public void .ctor();
  }

  // token 0x02000067
  public class AkTriangle
  {
    // 0x040003BA
    System.IntPtr swigCPtr;
    // 0x040003BB
    bool swigCMemOwn;
    // 0x06000AF9  slot 65535  RVA 0x02EB3A84
    internal void .ctor(System.IntPtr cPtr, bool cMemoryOwn);
    // 0x06000AFA  slot 65535  RVA 0x02EB3AC4
    internal static System.IntPtr getCPtr(AkTriangle obj);
    // 0x06000AFB  slot 5  RVA 0x02EB3B10
    internal abstract void setCPtr(System.IntPtr cPtr);
    // 0x06000AFC  slot 1  RVA 0x02EB3BB0
    protected virtual void Finalize();
    // 0x06000AFD  slot 4  RVA 0x02EB3B38
    public virtual sealed void Dispose();
    // 0x06000AFE  slot 6  RVA 0x02EB3C24
    protected virtual void Dispose(bool disposing);
    // 0x06000AFF  slot 65535  RVA 0x02EB3D9C
    public void .ctor();
    // 0x06000B00  slot 65535  RVA 0x02EB3E18
    public void .ctor(ushort in_pt0, ushort in_pt1, ushort in_pt2, ushort in_surfaceInfo);
    // 0x06000B01  slot 65535  RVA 0x02EB3EC4
    public void set_point0(ushort value);
    // 0x06000B02  slot 65535  RVA 0x02EB3F38
    public ushort get_point0();
    // 0x06000B03  slot 65535  RVA 0x02EB3F9C
    public void set_point1(ushort value);
    // 0x06000B04  slot 65535  RVA 0x02EB4010
    public ushort get_point1();
    // 0x06000B05  slot 65535  RVA 0x02EB4074
    public void set_point2(ushort value);
    // 0x06000B06  slot 65535  RVA 0x02EB40E8
    public ushort get_point2();
    // 0x06000B07  slot 65535  RVA 0x02EB414C
    public void set_surface(ushort value);
    // 0x06000B08  slot 65535  RVA 0x02EB41C0
    public ushort get_surface();
    // 0x06000B09  slot 65535  RVA 0x02EB4224
    public void Clear();
    // 0x06000B0A  slot 65535  RVA 0x02EB4288
    public static int GetSizeOf();
    // 0x06000B0B  slot 65535  RVA 0x02EB42E0
    public void Clone(AkTriangle other);
    // 0x1700013A
    public T point0 { get; set; }
    // 0x1700013B
    public T point1 { get; set; }
    // 0x1700013C
    public ArrayType point2 { get; set; }
    // 0x1700013D
    public ReturnType surface { get; set; }
  }

  // token 0x02000069
  public sealed class CustomPlatformNameGetter : System.MulticastDelegate
  {
    // 0x06000B1A  slot 65535  RVA 0x02EB94B4
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B1B  slot 13  RVA 0x02EB9514
    public virtual void Invoke(string platformName);
    // 0x06000B1C  slot 14  RVA 0x02EB9744
    public virtual System.IAsyncResult BeginInvoke(string platformName, System.AsyncCallback callback, object object);
    // 0x06000B1D  slot 15  RVA 0x02EB976C
    public virtual void EndInvoke(string platformName, System.IAsyncResult result);
  }

  // token 0x02000068
  public class AkBasePathGetter
  {
    // 0x040003BC
    string DefaultPlatformName;
    // 0x040003BD
    CustomPlatformNameGetter GetCustomPlatformName;
    // 0x040003BE
    string DefaultBasePath;
    // 0x040003BF
    string DecodedBankFolder;
    // 0x040003C0
    bool LogWarnings_Internal;
    // 0x040003C1
    AkBasePathGetter Instance;
    // 0x040003C2
    string <SoundBankBasePath>k__BackingField;
    // 0x040003C3
    string <PersistentDataPath>k__BackingField;
    // 0x040003C4
    string <DecodedBankFullPath>k__BackingField;
    // 0x06000B0C  slot 65535  RVA 0x01EC4A68
    public static string GetPlatformName();
    // 0x06000B0D  slot 65535  RVA 0x01EC4B4C
    public static bool get_LogWarnings();
    // 0x06000B0E  slot 65535  RVA 0x01EC4BB0
    public static void set_LogWarnings(bool value);
    // 0x06000B0F  slot 65535  RVA 0x01EC4C1C
    public static string GetPlatformBasePath();
    // 0x06000B10  slot 65535  RVA 0x01EC4D54
    public static AkBasePathGetter Get();
    // 0x06000B11  slot 65535  RVA 0x01EC4E30
    public void EvaluateGamePaths();
    // 0x06000B12  slot 65535  RVA 0x01EC51C8
    public string get_SoundBankBasePath();
    // 0x06000B13  slot 65535  RVA 0x01EC51D0
    private void set_SoundBankBasePath(string value);
    // 0x06000B14  slot 65535  RVA 0x01EC51D8
    public string get_PersistentDataPath();
    // 0x06000B15  slot 65535  RVA 0x01EC51E0
    private void set_PersistentDataPath(string value);
    // 0x06000B16  slot 65535  RVA 0x01EC51E8
    public string get_DecodedBankFullPath();
    // 0x06000B17  slot 65535  RVA 0x01EC51F0
    private void set_DecodedBankFullPath(string value);
    // 0x06000B18  slot 65535  RVA 0x01EC4E28
    public void .ctor();
    // 0x06000B19  slot 65535  RVA 0x01EC51F8
    private static void .cctor();
    // 0x1700013E
    public T LogWarnings { get; set; }
    // 0x1700013F
    public T SoundBankBasePath { get; set; }
    // 0x17000140
    public T PersistentDataPath { get; set; }
    // 0x17000141
    public T DecodedBankFullPath { get; set; }
  }

  // token 0x0200006B
  public class SpatialAudioSettings
  {
    // 0x040003D0
    uint m_MaxSoundPropagationDepth;
    // 0x040003D1
    float m_MovementThreshold;
    // 0x040003D2
    uint m_NumberOfPrimaryRays;
    // 0x040003D3
    uint m_MaxReflectionOrder;
    // 0x040003D4
    float m_MaxPathLength;
    // 0x040003D5
    float m_CPULimitPercentage;
    // 0x040003D6
    bool m_EnableDiffractionOnReflections;
    // 0x040003D7
    bool m_EnableGeometricDiffractionAndTransmission;
    // 0x040003D8
    bool m_CalcEmitterVirtualPosition;
    // 0x040003D9
    bool m_UseObstruction;
    // 0x040003DA
    bool m_UseOcclusion;
    // 0x06000B29  slot 65535  RVA 0x02EBA788
    public void .ctor();
  }

  // token 0x0200006A
  public class AkCommonUserSettings
  {
    // 0x040003C5
    string m_BasePath;
    // 0x040003C6
    string m_StartupLanguage;
    // 0x040003C7
    bool m_EngineLogging;
    // 0x040003C8
    uint m_MaximumNumberOfPositioningPaths;
    // 0x040003C9
    uint m_CommandQueueSize;
    // 0x040003CA
    uint m_SamplesPerFrame;
    // 0x040003CB
    AkCommonOutputSettings m_MainOutputSettings;
    // 0x040003CC
    float m_StreamingLookAheadRatio;
    // 0x040003CD
    uint m_SampleRate;
    // 0x040003CE
    ushort m_NumberOfRefillsInVoice;
    // 0x040003CF
    SpatialAudioSettings m_SpatialAudioSettings;
    // 0x06000B1E  slot 65535  RVA 0x01ECBE28
    protected static string GetPluginPath();
    // 0x06000B1F  slot 4  RVA 0x01ECBE30
    public virtual void CopyTo(AkInitSettings settings);
    // 0x06000B20  slot 65535  RVA 0x01ECB94C
    public void CopyTo(AkMusicSettings settings);
    // 0x06000B21  slot 65535  RVA 0x01ECB6FC
    public void CopyTo(AkStreamMgrSettings settings);
    // 0x06000B22  slot 5  RVA 0x01ECC314
    public virtual void CopyTo(AkDeviceSettings settings);
    // 0x06000B23  slot 65535  RVA 0x01ECC318
    private void SetSampleRate(AkPlatformInitSettings settings);
    // 0x06000B24  slot 6  RVA 0x01ECC3B0
    public virtual void CopyTo(AkPlatformInitSettings settings);
    // 0x06000B25  slot 7  RVA 0x01ECC464
    public virtual void CopyTo(AkSpatialAudioInitSettings settings);
    // 0x06000B26  slot 8  RVA 0x01ECC590
    public virtual void CopyTo(AkUnityPlatformSpecificSettings settings);
    // 0x06000B27  slot 9  RVA 0x01ECC594
    public virtual void Validate();
    // 0x06000B28  slot 65535  RVA 0x01EBE1E4
    public void .ctor();
  }

  // token 0x0200006E
  public sealed enum AudioAPI
  {
    // 0x040003E0
    int value__;
    // 0x040003E1
    AudioAPI None;
    // 0x040003E2
    AudioAPI AAudio;
    // 0x040003E3
    AudioAPI OpenSL_ES;
    // 0x040003E4
    AudioAPI Default;
  }

  // token 0x0200006D
  public class PlatformAdvancedSettings : AkCommonAdvancedSettings
  {
    // 0x040003DE
    AudioAPI m_AudioAPI;
    // 0x040003DF
    bool m_RoundFrameSizeToHardwareSize;
    // 0x06000B2E  slot 6  RVA 0x02EB7484
    public virtual void CopyTo(AkPlatformInitSettings settings);
    // 0x06000B2F  slot 65535  RVA 0x02EB74C8
    public void .ctor();
  }

  // token 0x0200006C
  public class AkAndroidSettings : PlatformSettings
  {
    // 0x040003DB
    AkCommonUserSettings UserSettings;
    // 0x040003DC
    PlatformAdvancedSettings AdvancedSettings;
    // 0x040003DD
    AkCommonCommSettings CommsSettings;
    // 0x06000B2A  slot 65535  RVA 0x01EBE08C
    public void .ctor();
    // 0x06000B2B  slot 16  RVA 0x01EBE32C
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000B2C  slot 17  RVA 0x01EBE334
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000B2D  slot 18  RVA 0x01EBE33C
    protected virtual AkCommonCommSettings GetCommsSettings();
  }

  // token 0x02000070
  public sealed class AudioFormatDelegate : System.MulticastDelegate
  {
    // 0x06000B38  slot 65535  RVA 0x02EB74E0
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B39  slot 13  RVA 0x02EB7540
    public virtual void Invoke(uint playingID, AkAudioFormat format);
    // 0x06000B3A  slot 14  RVA 0x02EB7780
    public virtual System.IAsyncResult BeginInvoke(uint playingID, AkAudioFormat format, System.AsyncCallback callback, object object);
    // 0x06000B3B  slot 15  RVA 0x02EB7814
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000071
  public sealed class AudioFormatInteropDelegate : System.MulticastDelegate
  {
    // 0x06000B3C  slot 65535  RVA 0x02EB7820
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B3D  slot 13  RVA 0x02EB7880
    public virtual void Invoke(uint playingID, System.IntPtr format);
    // 0x06000B3E  slot 14  RVA 0x02EB7AC0
    public virtual System.IAsyncResult BeginInvoke(uint playingID, System.IntPtr format, System.AsyncCallback callback, object object);
    // 0x06000B3F  slot 15  RVA 0x02EB7B74
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000072
  public sealed class AudioSamplesDelegate : System.MulticastDelegate
  {
    // 0x06000B40  slot 65535  RVA 0x02EB7B80
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B41  slot 13  RVA 0x02EB7BE0
    public virtual bool Invoke(uint playingID, uint channelIndex, float[] samples);
    // 0x06000B42  slot 14  RVA 0x02EB7E48
    public virtual System.IAsyncResult BeginInvoke(uint playingID, uint channelIndex, float[] samples, System.AsyncCallback callback, object object);
    // 0x06000B43  slot 15  RVA 0x02EB7EF4
    public virtual bool EndInvoke(System.IAsyncResult result);
  }

  // token 0x02000073
  public sealed class AudioSamplesInteropDelegate : System.MulticastDelegate
  {
    // 0x06000B44  slot 65535  RVA 0x02EB7F20
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B45  slot 13  RVA 0x02EB7F80
    public virtual bool Invoke(uint playingID, float[] samples, uint channelIndex, uint frames);
    // 0x06000B46  slot 14  RVA 0x02EB81FC
    public virtual System.IAsyncResult BeginInvoke(uint playingID, float[] samples, uint channelIndex, uint frames, System.AsyncCallback callback, object object);
    // 0x06000B47  slot 15  RVA 0x02EB82BC
    public virtual bool EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200006F
  public sealed interface AkAudioInputManager
  {
    // 0x040003E5
    bool initialized;
    // 0x040003E6
    System.Collections.Generic.Dictionary<uint, AudioSamplesDelegate> audioSamplesDelegates;
    // 0x040003E7
    System.Collections.Generic.Dictionary<uint, AudioFormatDelegate> audioFormatDelegates;
    // 0x040003E8
    AkAudioFormat audioFormat;
    // 0x040003E9
    AudioSamplesInteropDelegate audioSamplesDelegate;
    // 0x040003EA
    AudioFormatInteropDelegate audioFormatDelegate;
    // 0x06000B30  slot 65535  RVA 0x01EBF1C8
    public static uint PostAudioInputEvent(uint akEventID, UnityEngine.GameObject gameObject, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate);
    // 0x06000B31  slot 65535  RVA 0x01EBF644
    public static uint PostAudioInputEvent(string akEventName, UnityEngine.GameObject gameObject, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate);
    // 0x06000B32  slot 65535  RVA 0x01EBEF84
    private static bool InternalAudioSamplesDelegate(uint playingID, float[] samples, uint channelIndex, uint frames);
    // 0x06000B33  slot 65535  RVA 0x01EBF098
    private static void InternalAudioFormatDelegate(uint playingID, System.IntPtr format);
    // 0x06000B34  slot 65535  RVA 0x01EBF2E0
    private static void TryInitialize();
    // 0x06000B35  slot 65535  RVA 0x01EBF53C
    private static void AddPlayingID(uint playingID, AudioSamplesDelegate sampleDelegate, AudioFormatDelegate formatDelegate);
    // 0x06000B36  slot 65535  RVA 0x01EBF954
    private static void EventCallback(object cookie, AkCallbackType type, AkCallbackInfo callbackInfo);
    // 0x06000B37  slot 65535  RVA 0x01EBFB00
    private static void .cctor();
  }

  // token 0x02000075
  private class BankHandle
  {
    // 0x040003ED
    string bankName;
    // 0x040003EE
    uint m_BankID;
    // 0x040003EF
    int <RefCount>k__BackingField;
    // 0x06000B51  slot 65535  RVA 0x02EB8324
    public void .ctor(string name);
    // 0x06000B52  slot 65535  RVA 0x02EB8B4C
    public int get_RefCount();
    // 0x06000B53  slot 65535  RVA 0x02EB8B54
    private void set_RefCount(int value);
    // 0x06000B54  slot 4  RVA 0x02EB8B5C
    public virtual AKRESULT DoLoadBank();
    // 0x06000B55  slot 65535  RVA 0x02EB8BCC
    public void LoadBank();
    // 0x06000B56  slot 5  RVA 0x02EB8D2C
    public virtual void UnloadBank(bool remove);
    // 0x06000B57  slot 65535  RVA 0x02EB8C88
    public void IncRef();
    // 0x06000B58  slot 65535  RVA 0x02EB8EE4
    public void DecRef();
    // 0x06000B59  slot 65535  RVA 0x02EB8554
    protected void LogLoadResult(AKRESULT result);
    // 0x17000142
    public T RefCount { get; set; }
  }

  // token 0x02000076
  private class AsyncBankHandle : BankHandle
  {
    // 0x040003F0
    BankCallback bankCallback;
    // 0x06000B5A  slot 65535  RVA 0x02EB82E8
    public void .ctor(string name, BankCallback callback);
    // 0x06000B5B  slot 65535  RVA 0x02EB8350
    private static void GlobalBankCallback(uint in_bankID, System.IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie);
    // 0x06000B5C  slot 4  RVA 0x02EB8A2C
    public virtual AKRESULT DoLoadBank();
  }

  // token 0x02000077
  private class DecodableBankHandle : BankHandle
  {
    // 0x040003F1
    bool decodeBank;
    // 0x040003F2
    string decodedBankPath;
    // 0x040003F3
    bool saveDecodedBank;
    // 0x06000B5D  slot 65535  RVA 0x02EB8F8C
    public void .ctor(string name, bool save);
    // 0x06000B5E  slot 4  RVA 0x02EB9254
    public virtual AKRESULT DoLoadBank();
    // 0x06000B5F  slot 5  RVA 0x02EB9404
    public virtual void UnloadBank(bool remove);
  }

  // token 0x02000074
  public sealed interface AkBankManager
  {
    // 0x040003EB
    System.Collections.Generic.Dictionary<string, BankHandle> m_BankHandles;
    // 0x040003EC
    System.Collections.Generic.List<BankHandle> BanksToUnload;
    // 0x06000B48  slot 65535  RVA 0x01EC2140
    public static void DoUnloadBanks();
    // 0x06000B49  slot 65535  RVA 0x01EC2288
    internal static void Reset();
    // 0x06000B4A  slot 65535  RVA 0x01EC2338
    public static void ReloadAllBanks();
    // 0x06000B4B  slot 65535  RVA 0x01EC272C
    public static void LoadInitBank(bool doReset);
    // 0x06000B4C  slot 65535  RVA 0x01EC26AC
    public static void UnloadInitBank();
    // 0x06000B4D  slot 65535  RVA 0x01EC298C
    public static void LoadBank(string name, bool decodeBank, bool saveDecodedBank);
    // 0x06000B4E  slot 65535  RVA 0x01EC2C14
    public static void LoadBankAsync(string name, BankCallback callback);
    // 0x06000B4F  slot 65535  RVA 0x01EC2E5C
    public static void UnloadBank(string name);
    // 0x06000B50  slot 65535  RVA 0x01EC2FE0
    private static void .cctor();
  }

  // token 0x02000079
  public sealed class EventCallback : System.MulticastDelegate
  {
    // 0x06000B6C  slot 65535  RVA 0x02EB9CBC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B6D  slot 13  RVA 0x02EB9D1C
    public virtual void Invoke(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info);
    // 0x06000B6E  slot 14  RVA 0x02EBA0D4
    public virtual System.IAsyncResult BeginInvoke(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info, System.AsyncCallback callback, object object);
    // 0x06000B6F  slot 15  RVA 0x02EBA170
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007A
  public sealed class MonitoringCallback : System.MulticastDelegate
  {
    // 0x06000B70  slot 65535  RVA 0x02EBA2BC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B71  slot 13  RVA 0x02EBA31C
    public virtual void Invoke(AkMonitorErrorCode in_errorCode, AkMonitorErrorLevel in_errorLevel, uint in_playingID, ulong in_gameObjID, string in_msg);
    // 0x06000B72  slot 14  RVA 0x02EBA5E8
    public virtual System.IAsyncResult BeginInvoke(AkMonitorErrorCode in_errorCode, AkMonitorErrorLevel in_errorLevel, uint in_playingID, ulong in_gameObjID, string in_msg, System.AsyncCallback callback, object object);
    // 0x06000B73  slot 15  RVA 0x02EBA6FC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007B
  public sealed class BankCallback : System.MulticastDelegate
  {
    // 0x06000B74  slot 65535  RVA 0x02EB8AEC
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B75  slot 13  RVA 0x02EB87BC
    public virtual void Invoke(uint in_bankID, System.IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie);
    // 0x06000B76  slot 14  RVA 0x02EB9B08
    public virtual System.IAsyncResult BeginInvoke(uint in_bankID, System.IntPtr in_InMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie, System.AsyncCallback callback, object object);
    // 0x06000B77  slot 15  RVA 0x02EB9BEC
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007C
  public class EventCallbackPackage
  {
    // 0x04000404
    bool m_bNotifyEndOfEvent;
    // 0x04000405
    EventCallback m_Callback;
    // 0x04000406
    object m_Cookie;
    // 0x04000407
    uint m_playingID;
    // 0x06000B78  slot 65535  RVA 0x02EBA17C
    public static EventCallbackPackage Create(EventCallback in_cb, object in_cookie, uint io_Flags);
    // 0x06000B79  slot 65535  RVA 0x02EBA2A4
    public void .ctor();
  }

  // token 0x0200007D
  public class BankCallbackPackage
  {
    // 0x04000408
    BankCallback m_Callback;
    // 0x04000409
    object m_Cookie;
    // 0x06000B7A  slot 65535  RVA 0x02EB9BF8
    public void .ctor(BankCallback in_cb, object in_cookie);
  }

  // token 0x0200007E
  public sealed class BGMCallback : System.MulticastDelegate
  {
    // 0x06000B7B  slot 65535  RVA 0x02EB9794
    public void .ctor(object object, System.IntPtr method);
    // 0x06000B7C  slot 13  RVA 0x02EB97F4
    public virtual AKRESULT Invoke(bool in_bOtherAudioPlaying, object in_Cookie);
    // 0x06000B7D  slot 14  RVA 0x02EB9A3C
    public virtual System.IAsyncResult BeginInvoke(bool in_bOtherAudioPlaying, object in_Cookie, System.AsyncCallback callback, object object);
    // 0x06000B7E  slot 15  RVA 0x02EB9AD4
    public virtual AKRESULT EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200007F
  public class BGMCallbackPackage
  {
    // 0x0400040A
    BGMCallback m_Callback;
    // 0x0400040B
    object m_Cookie;
    // 0x06000B7F  slot 65535  RVA 0x02EB9B00
    public void .ctor();
  }

  // token 0x02000080
  public class InitializationSettings
  {
    // 0x0400040C
    bool DefaultIsLoggingEnabled;
    // 0x0400040D
    bool IsLoggingEnabled;
    // 0x06000B80  slot 65535  RVA 0x02EBA2AC
    public void .ctor();
  }

  // token 0x02000078
  public sealed interface AkCallbackManager
  {
    // 0x040003F4
    bool <IsLoggingEnabled>k__BackingField;
    // 0x040003F5
    AkEventCallbackInfo AkEventCallbackInfo;
    // 0x040003F6
    AkDynamicSequenceItemCallbackInfo AkDynamicSequenceItemCallbackInfo;
    // 0x040003F7
    AkMIDIEventCallbackInfo AkMIDIEventCallbackInfo;
    // 0x040003F8
    AkMarkerCallbackInfo AkMarkerCallbackInfo;
    // 0x040003F9
    AkDurationCallbackInfo AkDurationCallbackInfo;
    // 0x040003FA
    AkMusicSyncCallbackInfo AkMusicSyncCallbackInfo;
    // 0x040003FB
    AkMusicPlaylistCallbackInfo AkMusicPlaylistCallbackInfo;
    // 0x040003FC
    AkAudioSourceChangeCallbackInfo AkAudioSourceChangeCallbackInfo;
    // 0x040003FD
    AkMonitoringCallbackInfo AkMonitoringCallbackInfo;
    // 0x040003FE
    AkBankCallbackInfo AkBankCallbackInfo;
    // 0x040003FF
    System.Collections.Generic.Dictionary<int, EventCallbackPackage> m_mapEventCallbacks;
    // 0x04000400
    System.Collections.Generic.Dictionary<int, BankCallbackPackage> m_mapBankCallbacks;
    // 0x04000401
    EventCallbackPackage m_LastAddedEventPackage;
    // 0x04000402
    MonitoringCallback m_MonitoringCB;
    // 0x04000403
    BGMCallbackPackage ms_sourceChangeCallbackPkg;
    // 0x06000B60  slot 65535  RVA 0x01EC6518
    private static bool get_IsLoggingEnabled();
    // 0x06000B61  slot 65535  RVA 0x01EC657C
    private static void set_IsLoggingEnabled(bool value);
    // 0x06000B62  slot 65535  RVA 0x01EC65E8
    public static void RemoveEventCallback(uint in_playingID);
    // 0x06000B63  slot 65535  RVA 0x01EC67EC
    public static void RemoveEventCallbackCookie(object in_cookie);
    // 0x06000B64  slot 65535  RVA 0x01EC6AE4
    public static void RemoveBankCallback(object in_cookie);
    // 0x06000B65  slot 65535  RVA 0x01EC6DDC
    public static void SetLastAddedPlayingID(uint in_playingID);
    // 0x06000B66  slot 65535  RVA 0x01EC6EA0
    public static void Init(InitializationSettings settings);
    // 0x06000B67  slot 65535  RVA 0x01EC6FB0
    public static void Term();
    // 0x06000B68  slot 65535  RVA 0x01EC7010
    public static void SetMonitoringCallback(AkMonitorErrorLevel in_Level, MonitoringCallback in_CB);
    // 0x06000B69  slot 65535  RVA 0x01EC70F4
    public static void SetBGMCallback(BGMCallback in_CB, object in_cookie);
    // 0x06000B6A  slot 65535  RVA 0x01EC719C
    public static int PostCallbacks();
    // 0x06000B6B  slot 65535  RVA 0x01EC80E8
    private static void .cctor();
    // 0x17000143
    public T IsLoggingEnabled { get; set; }
  }

  // token 0x02000081
  public class AkBasePlatformSettings : UnityEngine.ScriptableObject
  {
    // 0x06000B81  slot 4  RVA 0x01EC52D8
    public virtual AkInitializationSettings get_AkInitializationSettings();
    // 0x06000B82  slot 5  RVA 0x01EC53AC
    public virtual AkSpatialAudioInitSettings get_AkSpatialAudioInitSettings();
    // 0x06000B83  slot 6  RVA 0x01EC5404
    public virtual InitializationSettings get_CallbackManagerInitializationSettings();
    // 0x06000B84  slot 7  RVA 0x01EC545C
    public virtual string get_SoundBankPersistentDataPath();
    // 0x06000B85  slot 8  RVA 0x01EC5464
    public virtual string get_InitialLanguage();
    // 0x06000B86  slot 9  RVA 0x01EC54A8
    public virtual bool get_SuspendAudioDuringFocusLoss();
    // 0x06000B87  slot 10  RVA 0x01EC54B0
    public virtual bool get_RenderDuringFocusLoss();
    // 0x06000B88  slot 11  RVA 0x01EC54B8
    public virtual string get_SoundbankPath();
    // 0x06000B89  slot 12  RVA 0x01EC551C
    public virtual AkCommunicationSettings get_AkCommunicationSettings();
    // 0x06000B8A  slot 13  RVA 0x01EC55F0
    public virtual bool get_UseAsyncOpen();
    // 0x06000B8B  slot 14  RVA 0x01EC55F8
    public virtual uint get_MemoryAllocationSizeLimit();
    // 0x06000B8C  slot 15  RVA 0x01EC5600
    public virtual uint get_MemoryDebugLevel();
    // 0x06000B8D  slot 65535  RVA 0x01EC5608
    public void .ctor();
    // 0x17000144
    public T AkInitializationSettings { get; set; }
    // 0x17000145
    public T AkSpatialAudioInitSettings { get; set; }
    // 0x17000146
    public T CallbackManagerInitializationSettings { get; set; }
    // 0x17000147
    public T SoundBankPersistentDataPath { get; set; }
    // 0x17000148
    public T InitialLanguage { get; set; }
    // 0x17000149
    public T SuspendAudioDuringFocusLoss { get; set; }
    // 0x1700014A
    public T RenderDuringFocusLoss { get; set; }
    // 0x1700014B
    public T SoundbankPath { get; set; }
    // 0x1700014C
    public T AkCommunicationSettings { get; set; }
    // 0x1700014D
    public T UseAsyncOpen { get; set; }
    // 0x1700014E
    public T MemoryAllocationSizeLimit { get; set; }
    // 0x1700014F
    public T MemoryDebugLevel { get; set; }
  }

  // token 0x02000083
  public sealed enum PanningRule
  {
    // 0x04000412
    int value__;
    // 0x04000413
    PanningRule Speakers;
    // 0x04000414
    PanningRule Headphones;
  }

  // token 0x02000085
  public sealed enum ChannelConfigType
  {
    // 0x04000418
    int value__;
    // 0x04000419
    ChannelConfigType Anonymous;
    // 0x0400041A
    ChannelConfigType Standard;
    // 0x0400041B
    ChannelConfigType Ambisonic;
  }

  // token 0x02000086
  public sealed enum ChannelMask
  {
    // 0x0400041C
    int value__;
    // 0x0400041D
    ChannelMask NONE;
    // 0x0400041E
    ChannelMask FRONT_LEFT;
    // 0x0400041F
    ChannelMask FRONT_RIGHT;
    // 0x04000420
    ChannelMask FRONT_CENTER;
    // 0x04000421
    ChannelMask LOW_FREQUENCY;
    // 0x04000422
    ChannelMask BACK_LEFT;
    // 0x04000423
    ChannelMask BACK_RIGHT;
    // 0x04000424
    ChannelMask BACK_CENTER;
    // 0x04000425
    ChannelMask SIDE_LEFT;
    // 0x04000426
    ChannelMask SIDE_RIGHT;
    // 0x04000427
    ChannelMask TOP;
    // 0x04000428
    ChannelMask HEIGHT_FRONT_LEFT;
    // 0x04000429
    ChannelMask HEIGHT_FRONT_CENTER;
    // 0x0400042A
    ChannelMask HEIGHT_FRONT_RIGHT;
    // 0x0400042B
    ChannelMask HEIGHT_BACK_LEFT;
    // 0x0400042C
    ChannelMask HEIGHT_BACK_CENTER;
    // 0x0400042D
    ChannelMask HEIGHT_BACK_RIGHT;
    // 0x0400042E
    ChannelMask SETUP_MONO;
    // 0x0400042F
    ChannelMask SETUP_0POINT1;
    // 0x04000430
    ChannelMask SETUP_1POINT1;
    // 0x04000431
    ChannelMask SETUP_STEREO;
    // 0x04000432
    ChannelMask SETUP_2POINT1;
    // 0x04000433
    ChannelMask SETUP_3STEREO;
    // 0x04000434
    ChannelMask SETUP_3POINT1;
    // 0x04000435
    ChannelMask SETUP_4;
    // 0x04000436
    ChannelMask SETUP_4POINT1;
    // 0x04000437
    ChannelMask SETUP_5;
    // 0x04000438
    ChannelMask SETUP_5POINT1;
    // 0x04000439
    ChannelMask SETUP_6;
    // 0x0400043A
    ChannelMask SETUP_6POINT1;
    // 0x0400043B
    ChannelMask SETUP_7;
    // 0x0400043C
    ChannelMask SETUP_7POINT1;
    // 0x0400043D
    ChannelMask SETUP_SURROUND;
    // 0x0400043E
    ChannelMask SETUP_DPL2;
    // 0x0400043F
    ChannelMask SETUP_HEIGHT_4;
    // 0x04000440
    ChannelMask SETUP_HEIGHT_5;
    // 0x04000441
    ChannelMask SETUP_HEIGHT_ALL;
    // 0x04000442
    ChannelMask SETUP_AURO_222;
    // 0x04000443
    ChannelMask SETUP_AURO_8;
    // 0x04000444
    ChannelMask SETUP_AURO_9;
    // 0x04000445
    ChannelMask SETUP_AURO_9POINT1;
    // 0x04000446
    ChannelMask SETUP_AURO_10;
    // 0x04000447
    ChannelMask SETUP_AURO_10POINT1;
    // 0x04000448
    ChannelMask SETUP_AURO_11;
    // 0x04000449
    ChannelMask SETUP_AURO_11POINT1;
    // 0x0400044A
    ChannelMask SETUP_AURO_11_740;
    // 0x0400044B
    ChannelMask SETUP_AURO_11POINT1_740;
    // 0x0400044C
    ChannelMask SETUP_AURO_13_751;
    // 0x0400044D
    ChannelMask SETUP_AURO_13POINT1_751;
    // 0x0400044E
    ChannelMask SETUP_DOLBY_5_0_2;
    // 0x0400044F
    ChannelMask SETUP_DOLBY_5_1_2;
    // 0x04000450
    ChannelMask SETUP_DOLBY_6_0_2;
    // 0x04000451
    ChannelMask SETUP_DOLBY_6_1_2;
    // 0x04000452
    ChannelMask SETUP_DOLBY_6_0_4;
    // 0x04000453
    ChannelMask SETUP_DOLBY_6_1_4;
    // 0x04000454
    ChannelMask SETUP_DOLBY_7_0_2;
    // 0x04000455
    ChannelMask SETUP_DOLBY_7_1_2;
    // 0x04000456
    ChannelMask SETUP_DOLBY_7_0_4;
    // 0x04000457
    ChannelMask SETUP_DOLBY_7_1_4;
    // 0x04000458
    ChannelMask SETUP_ALL_SPEAKERS;
  }

  // token 0x02000084
  public class ChannelConfiguration
  {
    // 0x04000415
    ChannelConfigType m_ChannelConfigType;
    // 0x04000416
    ChannelMask m_ChannelMask;
    // 0x04000417
    uint m_NumberOfChannels;
    // 0x06000B90  slot 65535  RVA 0x02EBA708
    public void CopyTo(AkChannelConfig config);
    // 0x06000B91  slot 65535  RVA 0x02EB7324
    public void .ctor();
  }

  // token 0x02000082
  public class AkCommonOutputSettings
  {
    // 0x0400040E
    string m_AudioDeviceShareset;
    // 0x0400040F
    uint m_DeviceID;
    // 0x04000410
    PanningRule m_PanningRule;
    // 0x04000411
    ChannelConfiguration m_ChannelConfig;
    // 0x06000B8E  slot 65535  RVA 0x01ECB0DC
    public void CopyTo(AkOutputSettings settings);
    // 0x06000B8F  slot 65535  RVA 0x01EBE2A4
    public void .ctor();
  }

  // token 0x02000087
  public class AkCommonAdvancedSettings
  {
    // 0x04000459
    uint m_IOMemorySize;
    // 0x0400045A
    float m_TargetAutoStreamBufferLengthMs;
    // 0x0400045B
    bool m_UseStreamCache;
    // 0x0400045C
    uint m_MaximumPinnedBytesInCache;
    // 0x0400045D
    bool m_EnableGameSyncPreparation;
    // 0x0400045E
    uint m_ContinuousPlaybackLookAhead;
    // 0x0400045F
    uint m_MonitorQueuePoolSize;
    // 0x04000460
    uint m_MaximumHardwareTimeoutMs;
    // 0x04000461
    bool m_DebugOutOfRangeCheckEnabled;
    // 0x04000462
    float m_DebugOutOfRangeLimit;
    // 0x04000463
    bool m_SuspendAudioDuringFocusLoss;
    // 0x04000464
    bool m_RenderDuringFocusLoss;
    // 0x04000465
    string m_SoundBankPersistentDataPath;
    // 0x04000466
    bool m_UseAsyncOpen;
    // 0x04000467
    uint m_MemoryAllocationSizeLimit;
    // 0x04000468
    uint m_MemoryDebugLevel;
    // 0x06000B92  slot 4  RVA 0x01ECA66C
    public virtual void CopyTo(AkDeviceSettings settings);
    // 0x06000B93  slot 5  RVA 0x01ECA8A0
    public virtual void CopyTo(AkInitSettings settings);
    // 0x06000B94  slot 6  RVA 0x01ECABDC
    public virtual void CopyTo(AkPlatformInitSettings settings);
    // 0x06000B95  slot 7  RVA 0x01ECABE0
    public virtual void CopyTo(AkUnityPlatformSpecificSettings settings);
    // 0x06000B96  slot 65535  RVA 0x01ECABE4
    public void .ctor();
  }

  // token 0x02000088
  public class AkCommonCommSettings
  {
    // 0x04000469
    uint m_PoolSize;
    // 0x0400046A
    ushort DefaultDiscoveryBroadcastPort;
    // 0x0400046B
    ushort m_DiscoveryBroadcastPort;
    // 0x0400046C
    ushort m_CommandPort;
    // 0x0400046D
    ushort m_NotificationPort;
    // 0x0400046E
    bool m_InitializeSystemComms;
    // 0x0400046F
    string m_NetworkName;
    // 0x04000470
    AkCommSystem m_commSystem;
    // 0x06000B97  slot 4  RVA 0x01ECAC24
    public virtual void CopyTo(AkCommunicationSettings settings);
    // 0x06000B98  slot 5  RVA 0x01ECB004
    public virtual void Validate();
    // 0x06000B99  slot 65535  RVA 0x01ECB008
    public void .ctor();
    // 0x06000B9A  slot 65535  RVA 0x01ECB08C
    private static void .cctor();
  }

  // token 0x02000089
  public interface AkCommonPlatformSettings : AkBasePlatformSettings
  {
    // 0x06000B9B  slot 16  no body
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000B9C  slot 17  no body
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000B9D  slot 18  no body
    protected virtual AkCommonCommSettings GetCommsSettings();
    // 0x06000B9E  slot 4  RVA 0x01ECB3E4
    public virtual AkInitializationSettings get_AkInitializationSettings();
    // 0x06000B9F  slot 5  RVA 0x01ECBB94
    public virtual AkSpatialAudioInitSettings get_AkSpatialAudioInitSettings();
    // 0x06000BA0  slot 6  RVA 0x01ECBBE8
    public virtual InitializationSettings get_CallbackManagerInitializationSettings();
    // 0x06000BA1  slot 8  RVA 0x01ECBC6C
    public virtual string get_InitialLanguage();
    // 0x06000BA2  slot 7  RVA 0x01ECBC98
    public virtual string get_SoundBankPersistentDataPath();
    // 0x06000BA3  slot 9  RVA 0x01ECBCC4
    public virtual bool get_SuspendAudioDuringFocusLoss();
    // 0x06000BA4  slot 10  RVA 0x01ECBCF0
    public virtual bool get_RenderDuringFocusLoss();
    // 0x06000BA5  slot 11  RVA 0x01ECBD1C
    public virtual string get_SoundbankPath();
    // 0x06000BA6  slot 13  RVA 0x01ECBD48
    public virtual bool get_UseAsyncOpen();
    // 0x06000BA7  slot 14  RVA 0x01ECBD74
    public virtual uint get_MemoryAllocationSizeLimit();
    // 0x06000BA8  slot 15  RVA 0x01ECBDA0
    public virtual uint get_MemoryDebugLevel();
    // 0x06000BA9  slot 12  RVA 0x01ECBDCC
    public virtual AkCommunicationSettings get_AkCommunicationSettings();
    // 0x06000BAA  slot 65535  RVA 0x01ECBE20
    protected void .ctor();
    // 0x17000150
    public T AkInitializationSettings { get; set; }
    // 0x17000151
    public T AkSpatialAudioInitSettings { get; set; }
    // 0x17000152
    public T CallbackManagerInitializationSettings { get; set; }
    // 0x17000153
    public T InitialLanguage { get; set; }
    // 0x17000154
    public T SoundBankPersistentDataPath { get; set; }
    // 0x17000155
    public T SuspendAudioDuringFocusLoss { get; set; }
    // 0x17000156
    public T RenderDuringFocusLoss { get; set; }
    // 0x17000157
    public T SoundbankPath { get; set; }
    // 0x17000158
    public T UseAsyncOpen { get; set; }
    // 0x17000159
    public TProcessor MemoryAllocationSizeLimit { get; set; }
    // 0x1700015A
    public ArrayType MemoryDebugLevel { get; set; }
    // 0x1700015B
    public FieldType AkCommunicationSettings { get; set; }
  }

  // token 0x0200008A
  public class AkEnumFlagAttribute : UnityEngine.PropertyAttribute
  {
    // 0x04000471
    System.Type Type;
    // 0x06000BAB  slot 65535  RVA 0x01ECFC84
    public void .ctor(System.Type type);
  }

  // token 0x0200008C
  public sealed class ErrorLoggerInteropDelegate : System.MulticastDelegate
  {
    // 0x06000BB5  slot 65535  RVA 0x02EBA7C8
    public void .ctor(object object, System.IntPtr method);
    // 0x06000BB6  slot 13  RVA 0x02EBA828
    public virtual void Invoke(string message);
    // 0x06000BB7  slot 14  RVA 0x02EBABA0
    public virtual System.IAsyncResult BeginInvoke(string message, System.AsyncCallback callback, object object);
    // 0x06000BB8  slot 15  RVA 0x02EBABC4
    public virtual void EndInvoke(System.IAsyncResult result);
  }

  // token 0x0200008B
  public class AkLogger
  {
    // 0x04000472
    AkLogger ms_Instance;
    // 0x04000473
    ErrorLoggerInteropDelegate errorLoggerDelegate;
    // 0x06000BAC  slot 65535  RVA 0x01ED4318
    private void .ctor();
    // 0x06000BAD  slot 65535  RVA 0x01ED449C
    public static AkLogger get_Instance();
    // 0x06000BAE  slot 1  RVA 0x01ED4500
    protected virtual void Finalize();
    // 0x06000BAF  slot 65535  RVA 0x01ED4668
    public void Init();
    // 0x06000BB0  slot 65535  RVA 0x01ED4234
    public static void WwiseInternalLogError(string message);
    // 0x06000BB1  slot 65535  RVA 0x01ED466C
    public static void Message(string message);
    // 0x06000BB2  slot 65535  RVA 0x01ED4750
    public static void Warning(string message);
    // 0x06000BB3  slot 65535  RVA 0x01ED4834
    public static void Error(string message);
    // 0x06000BB4  slot 65535  RVA 0x01ED4918
    private static void .cctor();
    // 0x1700015C
    public T Instance { get; set; }
  }

  // token 0x0200008D
  public class AkShowOnlyAttribute : UnityEngine.PropertyAttribute
  {
    // 0x06000BB9  slot 65535  RVA 0x01EE3718
    public void .ctor();
  }

  // token 0x0200008F
  public class ShortIDGenerator
  {
    // 0x04000474
    uint s_prime32;
    // 0x04000475
    uint s_offsetBasis32;
    // 0x04000476
    byte s_hashSize;
    // 0x04000477
    uint s_mask;
    // 0x06000BBE  slot 65535  RVA 0x02EBDA48
    private static void .cctor();
    // 0x06000BBF  slot 65535  RVA 0x02EBDAD4
    public static byte get_HashSize();
    // 0x06000BC0  slot 65535  RVA 0x02EBDA50
    public static void set_HashSize(byte value);
    // 0x06000BC1  slot 65535  RVA 0x02EBDB38
    public static uint Compute(string in_name);
    // 0x06000BC2  slot 65535  RVA 0x02EBDC74
    public void .ctor();
    // 0x1700015D
    public T HashSize { get; set; }
  }

  // token 0x0200008E
  public class AkUtilities
  {
    // 0x06000BBA  slot 65535  RVA 0x02EB48A4
    public static void FixSlashes(string path, char separatorChar, char badChar, bool addTrailingSlash);
    // 0x06000BBB  slot 65535  RVA 0x02EB49DC
    public static void FixSlashes(string path);
    // 0x06000BBC  slot 65535  RVA 0x02EB4A5C
    public static string GetPathInPackage(string relativePath);
    // 0x06000BBD  slot 65535  RVA 0x02EB4E6C
    public void .ctor();
  }

  // token 0x02000090
  public class AkVector
  {
    // 0x04000478
    UnityEngine.Vector3 Vector;
    // 0x06000BC3  slot 65535  RVA 0x02EB4E74
    public void Zero();
    // 0x06000BC4  slot 65535  RVA 0x02EB4E80
    public void set_X(float value);
    // 0x06000BC5  slot 65535  RVA 0x02EB4E88
    public float get_X();
    // 0x06000BC6  slot 65535  RVA 0x02EB4E90
    public void set_Y(float value);
    // 0x06000BC7  slot 65535  RVA 0x02EB4E98
    public float get_Y();
    // 0x06000BC8  slot 65535  RVA 0x02EB4EA0
    public void set_Z(float value);
    // 0x06000BC9  slot 65535  RVA 0x02EB4EA8
    public float get_Z();
    // 0x06000BCA  slot 65535  RVA 0x02EB4EB0
    public static UnityEngine.Vector3 op_Implicit(AkVector vector);
    // 0x06000BCB  slot 65535  RVA 0x02EB4ECC
    public void .ctor();
    // 0x1700015E
    public T X { get; set; }
    // 0x1700015F
    public T Y { get; set; }
    // 0x17000160
    public T Z { get; set; }
  }

  // token 0x02000091
  public class AkVertex
  {
    // 0x04000479
    UnityEngine.Vector3 Vector;
    // 0x06000BCC  slot 65535  RVA 0x02EB4F00
    public void Zero();
    // 0x06000BCD  slot 65535  RVA 0x02EB4F0C
    public void set_X(float value);
    // 0x06000BCE  slot 65535  RVA 0x02EB4F14
    public float get_X();
    // 0x06000BCF  slot 65535  RVA 0x02EB4F1C
    public void set_Y(float value);
    // 0x06000BD0  slot 65535  RVA 0x02EB4F24
    public float get_Y();
    // 0x06000BD1  slot 65535  RVA 0x02EB4F2C
    public void set_Z(float value);
    // 0x06000BD2  slot 65535  RVA 0x02EB4F34
    public float get_Z();
    // 0x06000BD3  slot 65535  RVA 0x02EB4F3C
    public static UnityEngine.Vector3 op_Implicit(AkVertex vector);
    // 0x06000BD4  slot 65535  RVA 0x02EB4F58
    public void .ctor();
    // 0x06000BD5  slot 65535  RVA 0x02EB4F8C
    public void .ctor(float x, float y, float z);
    // 0x06000BD6  slot 65535  RVA 0x02EB4FE8
    public void Clear();
    // 0x06000BD7  slot 65535  RVA 0x02EB4FF4
    public static int GetSizeOf();
    // 0x06000BD8  slot 65535  RVA 0x02EB4FFC
    public void Clone(AkVertex other);
    // 0x17000161
    public T X { get; set; }
    // 0x17000162
    public T Y { get; set; }
    // 0x17000163
    public T Z { get; set; }
  }

  // token 0x02000092
  public class AkVertexArray : AkBaseArray<AkVertex>
  {
    // 0x06000BD9  slot 65535  RVA 0x02EB5020
    public void .ctor(int count);
    // 0x06000BDA  slot 6  RVA 0x02EB507C
    protected virtual int get_StructureSize();
    // 0x06000BDB  slot 9  RVA 0x02EB5084
    protected virtual AkVertex CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000BDC  slot 10  RVA 0x02EB508C
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkVertex other);
    // 0x17000164
    public T StructureSize { get; set; }
  }

  // token 0x02000094
  public interface PlatformSettings : AkCommonPlatformSettings
  {
    // 0x04000483
    System.Collections.Generic.List<string> IgnorePropertyNameList;
    // 0x04000484
    System.Collections.Generic.List<string> GlobalPropertyNameList;
    // 0x04000485
    System.Collections.Generic.HashSet<string> _GlobalPropertyHashSet;
    // 0x06000BEF  slot 65535  RVA 0x02EB73D8
    public void IgnorePropertyValue(string propertyPath);
    // 0x06000BF0  slot 65535  RVA 0x02EBDCAC
    public bool IsPropertyIgnored(string propertyPath);
    // 0x06000BF1  slot 65535  RVA 0x02EB50AC
    protected void .ctor();
    // 0x06000BF2  slot 65535  RVA 0x02EB732C
    public void SetUseGlobalPropertyValue(string propertyPath, bool use);
    // 0x06000BF3  slot 65535  RVA 0x02EBDD10
    public void SetGlobalPropertyValues(System.Collections.IEnumerable enumerable);
    // 0x06000BF4  slot 65535  RVA 0x02EBE030
    private bool IsUsingGlobalPropertyValue(string propertyPath);
    // 0x06000BF5  slot 65535  RVA 0x02EBE094
    public System.Collections.Generic.HashSet<string> get_GlobalPropertyHashSet();
    // 0x06000BF6  slot 65535  RVA 0x02EBE120
    public void set_GlobalPropertyHashSet(System.Collections.Generic.HashSet<string> value);
    // 0x17000169
    public T GlobalPropertyHashSet { get; set; }
  }

  // token 0x02000095
  public class CommonPlatformSettings : PlatformSettings
  {
    // 0x04000486
    AkCommonUserSettings UserSettings;
    // 0x04000487
    AkCommonAdvancedSettings AdvancedSettings;
    // 0x04000488
    AkCommonCommSettings CommsSettings;
    // 0x06000BF7  slot 16  RVA 0x02EBDC90
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000BF8  slot 17  RVA 0x02EBDC98
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000BF9  slot 18  RVA 0x02EBDCA0
    protected virtual AkCommonCommSettings GetCommsSettings();
    // 0x06000BFA  slot 65535  RVA 0x02EBDCA8
    public void .ctor();
  }

  // token 0x02000093
  public class AkWwiseInitializationSettings : AkCommonPlatformSettings
  {
    // 0x0400047A
    System.Collections.Generic.List<string> PlatformSettingsNameList;
    // 0x0400047B
    System.Collections.Generic.List<PlatformSettings> PlatformSettingsList;
    // 0x0400047C
    System.Collections.Generic.List<string> InvalidReferencePlatforms;
    // 0x0400047D
    AkCommonUserSettings UserSettings;
    // 0x0400047E
    AkCommonAdvancedSettings AdvancedSettings;
    // 0x0400047F
    AkCommonCommSettings CommsSettings;
    // 0x04000480
    string[] AllGlobalValues;
    // 0x04000481
    AkWwiseInitializationSettings m_Instance;
    // 0x04000482
    AkBasePlatformSettings m_ActivePlatformSettings;
    // 0x06000BDD  slot 65535  RVA 0x02EB5184
    public bool get_IsValid();
    // 0x06000BDE  slot 65535  RVA 0x02EB51F0
    public int get_Count();
    // 0x06000BDF  slot 16  RVA 0x02EB523C
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000BE0  slot 17  RVA 0x02EB5244
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000BE1  slot 18  RVA 0x02EB524C
    protected virtual AkCommonCommSettings GetCommsSettings();
    // 0x06000BE2  slot 65535  RVA 0x02EB5254
    public static AkWwiseInitializationSettings get_Instance();
    // 0x06000BE3  slot 65535  RVA 0x02EB53B4
    private static AkBasePlatformSettings GetPlatformSettings(string platformName);
    // 0x06000BE4  slot 65535  RVA 0x02EB55A8
    public static AkBasePlatformSettings get_ActivePlatformSettings();
    // 0x06000BE5  slot 65535  RVA 0x02EB56E4
    private void OnEnable();
    // 0x06000BE6  slot 65535  RVA 0x02EB5868
    public bool InitializeSoundEngine();
    // 0x06000BE7  slot 19  RVA 0x02EB5DBC
    protected virtual void LoadInitBank();
    // 0x06000BE8  slot 20  RVA 0x02EB5E1C
    protected virtual void ClearBanks();
    // 0x06000BE9  slot 21  RVA 0x02EB5E78
    protected virtual void ResetBanks();
    // 0x06000BEA  slot 65535  RVA 0x02EB5ED4
    public bool ResetSoundEngine(bool isPlaying);
    // 0x06000BEB  slot 65535  RVA 0x02EB5FC4
    public void TerminateSoundEngine();
    // 0x06000BEC  slot 65535  RVA 0x02EB61A0
    private static void SleepForMilliseconds(double milliseconds);
    // 0x06000BED  slot 65535  RVA 0x02EB6350
    public void .ctor();
    // 0x06000BEE  slot 65535  RVA 0x02EB6428
    private static void .cctor();
    // 0x17000165
    public T IsValid { get; set; }
    // 0x17000166
    public T Count { get; set; }
    // 0x17000167
    public T Instance { get; set; }
    // 0x17000168
    public T ActivePlatformSettings { get; set; }
  }

  // token 0x02000096
  public class AkAcousticSurfaceArray : AkBaseArray<AkAcousticSurface>
  {
    // 0x06000BFB  slot 65535  RVA 0x01EBDE70
    public void .ctor(int count);
    // 0x06000BFC  slot 6  RVA 0x01EBDECC
    protected virtual int get_StructureSize();
    // 0x06000BFD  slot 7  RVA 0x01EBDF28
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000BFE  slot 9  RVA 0x01EBDF8C
    protected virtual AkAcousticSurface CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000BFF  slot 10  RVA 0x01EBDFF0
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkAcousticSurface other);
    // 0x1700016A
    public T StructureSize { get; set; }
  }

  // token 0x02000097
  public class AkAuxSendArray
  {
    // 0x04000489
    int MAX_COUNT;
    // 0x0400048A
    int SIZE_OF_AKAUXSENDVALUE;
    // 0x0400048B
    System.IntPtr m_Buffer;
    // 0x0400048C
    int m_Count;
    // 0x06000C00  slot 65535  RVA 0x01EC0A04
    public void .ctor();
    // 0x06000C01  slot 65535  RVA 0x01EC0ABC
    public AkAuxSendValue get_Item(int index);
    // 0x06000C02  slot 65535  RVA 0x01EC0C24
    public bool get_isFull();
    // 0x06000C03  slot 4  RVA 0x01EC0C88
    public virtual sealed void Dispose();
    // 0x06000C04  slot 1  RVA 0x01EC0D1C
    protected virtual void Finalize();
    // 0x06000C05  slot 65535  RVA 0x01EC0D84
    public void Reset();
    // 0x06000C06  slot 65535  RVA 0x01EC0D8C
    public bool Add(UnityEngine.GameObject in_listenerGameObj, uint in_AuxBusID, float in_fValue);
    // 0x06000C07  slot 65535  RVA 0x01EC0F20
    public bool Add(uint in_AuxBusID, float in_fValue);
    // 0x06000C08  slot 65535  RVA 0x01EC0FFC
    public bool Contains(UnityEngine.GameObject in_listenerGameObj, uint in_AuxBusID);
    // 0x06000C09  slot 65535  RVA 0x01EC114C
    public bool Contains(uint in_AuxBusID);
    // 0x06000C0A  slot 65535  RVA 0x01EC124C
    public AKRESULT SetValues(UnityEngine.GameObject gameObject);
    // 0x06000C0B  slot 65535  RVA 0x01EC1308
    public AKRESULT GetValues(UnityEngine.GameObject gameObject);
    // 0x06000C0C  slot 65535  RVA 0x01EC13D4
    public System.IntPtr GetBuffer();
    // 0x06000C0D  slot 65535  RVA 0x01EC13DC
    public int Count();
    // 0x06000C0E  slot 65535  RVA 0x01EC0BA8
    private System.IntPtr GetObjectPtr(int index);
    // 0x1700016B
    public T Item { get; set; }
    // 0x1700016C
    public T isFull { get; set; }
  }

  // token 0x02000098
  public interface AkBaseArray`1
  {
    // 0x0400048D
    int <Capacity>k__BackingField;
    // 0x0400048E
    System.IntPtr m_Buffer;
    // 0x06000C0F  slot 65535  no body
    public void .ctor(int capacity);
    // 0x06000C10  slot 4  no body
    public virtual sealed void Dispose();
    // 0x06000C11  slot 1  no body
    protected virtual void Finalize();
    // 0x06000C12  slot 65535  no body
    public int get_Capacity();
    // 0x06000C13  slot 65535  no body
    private void set_Capacity(int value);
    // 0x06000C14  slot 5  no body
    public virtual int Count();
    // 0x06000C15  slot 6  no body
    protected virtual int get_StructureSize();
    // 0x06000C16  slot 7  no body
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C17  slot 8  no body
    protected virtual void ReleaseAllocatedMemoryFromReferenceAtIntPtr(System.IntPtr address);
    // 0x06000C18  slot 9  no body
    protected virtual T CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C19  slot 10  no body
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, T other);
    // 0x06000C1A  slot 65535  no body
    public T get_Item(int index);
    // 0x06000C1B  slot 65535  no body
    public void set_Item(int index, T value);
    // 0x06000C1C  slot 65535  no body
    public System.IntPtr GetBuffer();
    // 0x06000C1D  slot 65535  no body
    protected System.IntPtr GetObjectPtr(int index);
    // 0x1700016D
    public T Capacity { get; set; }
    // 0x1700016E
    public T StructureSize { get; set; }
    // 0x1700016F
    public T Item { get; set; }
  }

  // token 0x02000099
  public class AkChannelEmitterArray
  {
    // 0x0400048F
    System.IntPtr m_Buffer;
    // 0x04000490
    System.IntPtr m_Current;
    // 0x04000491
    uint m_MaxCount;
    // 0x04000492
    uint <Count>k__BackingField;
    // 0x06000C1E  slot 65535  RVA 0x01ECA0C8
    public void .ctor(uint in_Count);
    // 0x06000C1F  slot 65535  RVA 0x01ECA154
    public uint get_Count();
    // 0x06000C20  slot 65535  RVA 0x01ECA15C
    private void set_Count(uint value);
    // 0x06000C21  slot 4  RVA 0x01ECA164
    public virtual sealed void Dispose();
    // 0x06000C22  slot 1  RVA 0x01ECA1F8
    protected virtual void Finalize();
    // 0x06000C23  slot 65535  RVA 0x01ECA260
    public void Reset();
    // 0x06000C24  slot 65535  RVA 0x01ECA270
    public void Add(UnityEngine.Vector3 in_Pos, UnityEngine.Vector3 in_Forward, UnityEngine.Vector3 in_Top, uint in_ChannelMask);
    // 0x17000170
    public T Count { get; set; }
  }

  // token 0x0200009A
  public class AkDeviceDescriptionArray : AkBaseArray<AkDeviceDescription>
  {
    // 0x06000C25  slot 65535  RVA 0x01ECD550
    public void .ctor(int count);
    // 0x06000C26  slot 6  RVA 0x01ECD5AC
    protected virtual int get_StructureSize();
    // 0x06000C27  slot 7  RVA 0x01ECD608
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C28  slot 9  RVA 0x01ECD66C
    protected virtual AkDeviceDescription CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C29  slot 10  RVA 0x01ECD6D0
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkDeviceDescription other);
    // 0x17000171
    public T StructureSize { get; set; }
  }

  // token 0x0200009B
  public class AkDiffractionPathInfoArray : AkBaseArray<AkDiffractionPathInfo>
  {
    // 0x06000C2A  slot 65535  RVA 0x01ECEFD8
    public void .ctor(int count);
    // 0x06000C2B  slot 6  RVA 0x01ECF034
    protected virtual int get_StructureSize();
    // 0x06000C2C  slot 9  RVA 0x01ECF090
    protected virtual AkDiffractionPathInfo CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C2D  slot 10  RVA 0x01ECF0F4
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkDiffractionPathInfo other);
    // 0x17000172
    public T StructureSize { get; set; }
  }

  // token 0x0200009C
  public class AkExternalSourceInfoArray : AkBaseArray<AkExternalSourceInfo>
  {
    // 0x06000C2E  slot 65535  RVA 0x01ED1134
    public void .ctor(int count);
    // 0x06000C2F  slot 6  RVA 0x01ED1190
    protected virtual int get_StructureSize();
    // 0x06000C30  slot 7  RVA 0x01ED11EC
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C31  slot 8  RVA 0x01ED1250
    protected virtual void ReleaseAllocatedMemoryFromReferenceAtIntPtr(System.IntPtr address);
    // 0x06000C32  slot 9  RVA 0x01ED12B8
    protected virtual AkExternalSourceInfo CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C33  slot 10  RVA 0x01ED131C
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkExternalSourceInfo other);
    // 0x17000173
    public T StructureSize { get; set; }
  }

  // token 0x0200009D
  public class AkMIDIPostArray
  {
    // 0x04000493
    int m_Count;
    // 0x04000494
    int SIZE_OF;
    // 0x04000495
    System.IntPtr m_Buffer;
    // 0x06000C34  slot 65535  RVA 0x01ED7A50
    public void .ctor(int size);
    // 0x06000C35  slot 65535  RVA 0x01ED7B24
    public AkMIDIPost get_Item(int index);
    // 0x06000C36  slot 65535  RVA 0x01ED7C48
    public void set_Item(int index, AkMIDIPost value);
    // 0x06000C37  slot 1  RVA 0x01ED7D60
    protected virtual void Finalize();
    // 0x06000C38  slot 65535  RVA 0x01ED7E24
    public void PostOnEvent(uint in_eventID, UnityEngine.GameObject gameObject);
    // 0x06000C39  slot 65535  RVA 0x01ED7EF0
    public void PostOnEvent(uint in_eventID, UnityEngine.GameObject gameObject, int count);
    // 0x06000C3A  slot 65535  RVA 0x01ED8018
    public System.IntPtr GetBuffer();
    // 0x06000C3B  slot 65535  RVA 0x01ED8020
    public int Count();
    // 0x06000C3C  slot 65535  RVA 0x01ED7C0C
    private System.IntPtr GetObjectPtr(int index);
    // 0x17000174
    public T Item { get; set; }
  }

  // token 0x0200009E
  public class AkObjectInfoArray : AkBaseArray<AkObjectInfo>
  {
    // 0x06000C3D  slot 65535  RVA 0x01ED9EC4
    public void .ctor(int count);
    // 0x06000C3E  slot 6  RVA 0x01ED9F20
    protected virtual int get_StructureSize();
    // 0x06000C3F  slot 7  RVA 0x01ED9F7C
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C40  slot 9  RVA 0x01ED9FE0
    protected virtual AkObjectInfo CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C41  slot 10  RVA 0x01EDA044
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkObjectInfo other);
    // 0x17000175
    public T StructureSize { get; set; }
  }

  // token 0x0200009F
  public class AkObstructionOcclusionValuesArray : AkBaseArray<AkObstructionOcclusionValues>
  {
    // 0x06000C42  slot 65535  RVA 0x01EDA7A0
    public void .ctor(int count);
    // 0x06000C43  slot 6  RVA 0x01EDA7FC
    protected virtual int get_StructureSize();
    // 0x06000C44  slot 7  RVA 0x01EDA858
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C45  slot 9  RVA 0x01EDA8BC
    protected virtual AkObstructionOcclusionValues CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C46  slot 10  RVA 0x01EDA920
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkObstructionOcclusionValues other);
    // 0x17000176
    public T StructureSize { get; set; }
  }

  // token 0x020000A0
  public class AkPositionArray
  {
    // 0x04000496
    System.IntPtr m_Buffer;
    // 0x04000497
    System.IntPtr m_Current;
    // 0x04000498
    uint m_MaxCount;
    // 0x04000499
    uint <Count>k__BackingField;
    // 0x06000C47  slot 65535  RVA 0x01EDE0E8
    public void .ctor(uint in_Count);
    // 0x06000C48  slot 65535  RVA 0x01EDE174
    public uint get_Count();
    // 0x06000C49  slot 65535  RVA 0x01EDE17C
    private void set_Count(uint value);
    // 0x06000C4A  slot 4  RVA 0x01EDE184
    public virtual sealed void Dispose();
    // 0x06000C4B  slot 1  RVA 0x01EDE218
    protected virtual void Finalize();
    // 0x06000C4C  slot 65535  RVA 0x01EDE280
    public void Reset();
    // 0x06000C4D  slot 65535  RVA 0x01EDE290
    public void Add(UnityEngine.Vector3 in_Pos, UnityEngine.Vector3 in_Forward, UnityEngine.Vector3 in_Top);
    // 0x17000177
    public T Count { get; set; }
  }

  // token 0x020000A1
  public class AkReflectionPathInfoArray : AkBaseArray<AkReflectionPathInfo>
  {
    // 0x06000C4E  slot 65535  RVA 0x01EE10CC
    public void .ctor(int count);
    // 0x06000C4F  slot 6  RVA 0x01EE1128
    protected virtual int get_StructureSize();
    // 0x06000C50  slot 9  RVA 0x01EE1184
    protected virtual AkReflectionPathInfo CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C51  slot 10  RVA 0x01EE11E8
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkReflectionPathInfo other);
    // 0x17000178
    public T StructureSize { get; set; }
  }

  // token 0x020000A2
  public class AkSourceSettingsArray : AkBaseArray<AkSourceSettings>
  {
    // 0x06000C52  slot 65535  RVA 0x02EB13C0
    public void .ctor(int count);
    // 0x06000C53  slot 6  RVA 0x02EB141C
    protected virtual int get_StructureSize();
    // 0x06000C54  slot 7  RVA 0x02EB1474
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C55  slot 9  RVA 0x02EB14D4
    protected virtual AkSourceSettings CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C56  slot 10  RVA 0x02EB1538
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkSourceSettings other);
    // 0x17000179
    public T StructureSize { get; set; }
  }

  // token 0x020000A3
  public class AkTriangleArray : AkBaseArray<AkTriangle>
  {
    // 0x06000C57  slot 65535  RVA 0x02EB437C
    public void .ctor(int count);
    // 0x06000C58  slot 6  RVA 0x02EB43D8
    protected virtual int get_StructureSize();
    // 0x06000C59  slot 7  RVA 0x02EB4430
    protected virtual void DefaultConstructAtIntPtr(System.IntPtr address);
    // 0x06000C5A  slot 9  RVA 0x02EB4490
    protected virtual AkTriangle CreateNewReferenceFromIntPtr(System.IntPtr address);
    // 0x06000C5B  slot 10  RVA 0x02EB44F4
    protected virtual void CloneIntoReferenceFromIntPtr(System.IntPtr address, AkTriangle other);
    // 0x1700017A
    public T StructureSize { get; set; }
  }

  // token 0x020000A5
  private class AsyncBankHandleEx
  {
    // 0x040004A0
    string eventName;
    // 0x040004A1
    System.Action callback;
    // 0x06000C6F  slot 65535  RVA 0x02EB94A4
    public void Clean();
    // 0x06000C70  slot 65535  RVA 0x02EB94AC
    public void .ctor();
  }

  // token 0x020000A4
  public sealed interface AkBankManagerEx
  {
    // 0x0400049A
    System.Collections.Generic.List<string> m_loadedBanksList;
    // 0x0400049B
    System.Collections.Generic.List<uint> m_loadedBanksIDList;
    // 0x0400049C
    System.Collections.Generic.List<string> m_loadingBanksList;
    // 0x0400049D
    System.Collections.Generic.List<string> m_UnloadingBanksList;
    // 0x0400049E
    string m_initName;
    // 0x0400049F
    System.Collections.Generic.Stack<AsyncBankHandleEx> m_recycleStack;
    // 0x06000C5C  slot 65535  RVA 0x01EC30B0
    public static System.Collections.Generic.List<string> get_LoadedBanksList();
    // 0x06000C5D  slot 65535  RVA 0x01EC3114
    public static System.Collections.Generic.List<string> get_LoadingBanksList();
    // 0x06000C5E  slot 65535  RVA 0x01EC3178
    private static AsyncBankHandleEx _GetAvailable();
    // 0x06000C5F  slot 65535  RVA 0x01EC3274
    private static void RecycleHandle(AsyncBankHandleEx handle);
    // 0x06000C60  slot 65535  RVA 0x01EC3300
    public static void Reset();
    // 0x06000C61  slot 65535  RVA 0x01EC33E0
    public static bool BankLoaded(string bankName, string eventName);
    // 0x06000C62  slot 65535  RVA 0x01EC3694
    private static void _AddLoadedBank(string bankName, uint bankID);
    // 0x06000C63  slot 65535  RVA 0x01EC37C0
    private static void _RemoveLoadedBank(string bankName, uint bankID);
    // 0x06000C64  slot 65535  RVA 0x01EC3888
    private static void _RemoveLoadedBank(int index);
    // 0x06000C65  slot 65535  RVA 0x01EC3944
    private static void _LoadCallback(uint in_bankID, System.IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie);
    // 0x06000C66  slot 65535  RVA 0x01EC3B60
    private static void _UnloadCallback(uint in_bankID, System.IntPtr in_pInMemoryBankPtr, AKRESULT in_eLoadResult, object in_Cookie);
    // 0x06000C67  slot 65535  RVA 0x01EC3D7C
    public static void ReloadAllBanks();
    // 0x06000C68  slot 65535  RVA 0x01EC4200
    public static void LoadInitBank();
    // 0x06000C69  slot 65535  RVA 0x01EC4190
    public static void UnloadInitBank();
    // 0x06000C6A  slot 65535  RVA 0x01EC355C
    public static void LoadBank(string name);
    // 0x06000C6B  slot 65535  RVA 0x01EC4270
    public static void LoadBankAsync(string name, System.Action callback);
    // 0x06000C6C  slot 65535  RVA 0x01EC4000
    public static void UnloadBank(string name);
    // 0x06000C6D  slot 65535  RVA 0x01EC45C8
    public static void UnloadBankAsync(string name, System.Action callback);
    // 0x06000C6E  slot 65535  RVA 0x01EC4908
    private static void .cctor();
    // 0x1700017B
    public T LoadedBanksList { get; set; }
    // 0x1700017C
    public T LoadingBanksList { get; set; }
  }

  // token 0x020000A6
  public class AkMacSettings : CommonPlatformSettings
  {
    // 0x06000C71  slot 65535  RVA 0x01ED8028
    public void .ctor();
  }

  // token 0x020000A8
  public class PlatformAdvancedSettings : AkCommonAdvancedSettings
  {
    // 0x040004A5
    uint MaxSystemAudioObjects;
    // 0x06000C76  slot 6  RVA 0x02EBDC7C
    public virtual void CopyTo(AkPlatformInitSettings settings);
    // 0x06000C77  slot 65535  RVA 0x02EBDC80
    public void .ctor();
  }

  // token 0x020000A7
  public class AkWindowsSettings : PlatformSettings
  {
    // 0x040004A2
    AkCommonUserSettings UserSettings;
    // 0x040004A3
    PlatformAdvancedSettings AdvancedSettings;
    // 0x040004A4
    AkCommonCommSettings CommsSettings;
    // 0x06000C72  slot 16  RVA 0x02EB5090
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000C73  slot 17  RVA 0x02EB5098
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000C74  slot 18  RVA 0x02EB50A0
    protected virtual AkCommonCommSettings GetCommsSettings();
    // 0x06000C75  slot 65535  RVA 0x02EB50A8
    public void .ctor();
  }

  // token 0x020000AB
  public sealed enum Category
  {
    // 0x040004AC
    int value__;
    // 0x040004AD
    Category Ambient;
    // 0x040004AE
    Category SoloAmbient;
    // 0x040004AF
    Category PlayAndRecord;
  }

  // token 0x020000AC
  public sealed enum CategoryOptions
  {
    // 0x040004B0
    int value__;
    // 0x040004B1
    CategoryOptions MixWithOthers;
    // 0x040004B2
    CategoryOptions DuckOthers;
    // 0x040004B3
    CategoryOptions AllowBluetooth;
    // 0x040004B4
    CategoryOptions DefaultToSpeaker;
  }

  // token 0x020000AD
  public sealed enum Mode
  {
    // 0x040004B5
    int value__;
    // 0x040004B6
    Mode Default;
    // 0x040004B7
    Mode VoiceChat;
    // 0x040004B8
    Mode GameChat;
    // 0x040004B9
    Mode VideoRecording;
    // 0x040004BA
    Mode Measurement;
    // 0x040004BB
    Mode MoviePlayback;
    // 0x040004BC
    Mode VideoChat;
  }

  // token 0x020000AA
  public class PlatformAdvancedSettings : AkCommonAdvancedSettings
  {
    // 0x040004A9
    Category m_AudioSessionCategory;
    // 0x040004AA
    CategoryOptions m_AudioSessionCategoryOptions;
    // 0x040004AB
    Mode m_AudioSessionMode;
    // 0x06000C7C  slot 6  RVA 0x02EBE128
    public virtual void CopyTo(AkPlatformInitSettings settings);
    // 0x06000C7D  slot 65535  RVA 0x02EBE12C
    public void .ctor();
  }

  // token 0x020000A9
  public class AkiOSSettings : PlatformSettings
  {
    // 0x040004A6
    AkCommonUserSettings UserSettings;
    // 0x040004A7
    PlatformAdvancedSettings AdvancedSettings;
    // 0x040004A8
    AkCommonCommSettings CommsSettings;
    // 0x06000C78  slot 65535  RVA 0x02EB7194
    public void .ctor();
    // 0x06000C79  slot 16  RVA 0x02EB746C
    protected virtual AkCommonUserSettings GetUserSettings();
    // 0x06000C7A  slot 17  RVA 0x02EB7474
    protected virtual AkCommonAdvancedSettings GetAdvancedSettings();
    // 0x06000C7B  slot 18  RVA 0x02EB747C
    protected virtual AkCommonCommSettings GetCommsSettings();
  }