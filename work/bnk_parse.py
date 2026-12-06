#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""Wwise SoundBank 解析器（Ex Astris / 《来自星尘》 Android，Wwise v140 / bank 版本 140）。

目标：把游戏代码里的 ``AkSoundEngine.PostEvent("Play_XXX", go)`` 事件名
映射到实际音频媒体（Wwise short ID），供 PC 版改用 Unity AudioSource 播放。

数据来源（全部来自 ``raw/base.apk``，不解包整个 APK）：
  * ``assets/Audio/GeneratedSoundBanks/Android/*.bnk``         209 个（113 SFX + 48 Chinese + 48 Japanese）
  * 同名 ``*.txt``                                             Wwise 官方文本导出，含 Event ID→Name、In Memory Audio ID→Name
  * ``assets/Audio/GeneratedSoundBanks/Android/SoundbanksInfo.json``  仅用于交叉验证（可选）

BNK 容器格式（已按本游戏实测确认）
----------------------------------
文件是一串 chunk，每个 chunk 为 ``[4s tag][u32 size][payload]``：

  BKHD  bank header：u32 version(=140) / u32 bankID / u32 languageID / ...
  DIDX  媒体索引：N × 12 字节 ``u32 mediaID / u32 offset / u32 size``（offset 相对 DATA）
  DATA  媒体原始字节
  HIRC  对象表：u32 count，然后 count 个 ``[u8 type][u32 bodySize][body]``

HIRC 对象类型（本工程实际出现）：
  0x01 Settings, 0x02 Sound, 0x03 Action, 0x04 Event, 0x05 Random/Sequence Container,
  0x06 Switch Container, 0x07 Actor-Mixer, 0x08 Audio Bus, 0x09 Blend Container,
  0x0A Music Segment, 0x0B Music Track, 0x0C Music Switch Container,
  0x0D Music Playlist Container, 0x0E Attenuation, 0x10/0x11/0x12/0x15 效果器类

各对象 body 的字段偏移（本游戏 v140 实测，均以 body 起始为 0）
-------------------------------------------------------------
  0x02 Sound        : u32 id @0 | u32 pluginID @4 | u8 streamType @8 | u32 sourceID @9
                      sourceID 即 .wem 的 short ID（媒体 ID）
  0x03 Action       : u32 id @0 | u16 actionType @4 | u32 targetID @6
                      actionType 0x0403 = Play（0x0102/0x0103 = Stop，0x1204 = SetSwitch 等）
  0x04 Event        : u32 id @0 | u8 numActions @4 | u32 actionIDs[] @5
  0x0B Music Track  : u32 id @0；body 内每处 ``u32 pluginID(0x0004xxxx) + u8 streamType +
                      u32 sourceID`` 是一个音源（实测 331/331 轨都能这样定位）
  其余容器（0x05/0x06/0x07/0x09/0x0A/0x0C/0x0D）：子对象列表 = ``u32 count`` 紧跟
                      ``count`` 个 u32 对象 ID，但 count 的位置随 NodeBaseParams 变化，
                      所以这里用“结构性扫描”定位（见 _find_children 的说明）。

父对象校验：容器类的 DirectParentID 在固定偏移（0x05/0x06/0x07/0x09 @13，
0x0A/0x0C/0x0D @14），用它可以交叉验证“容器→容器”边（实测一致率 >99%）。
Sound 的 parent 偏移随 streamType 抖动（25/26），故不用于过滤。

用法：
  python work/bnk_parse.py --apk raw/base.apk --out out/p5/audio
  python work/bnk_parse.py --apk raw/base.apk --out out/p5/audio \
      --ogg-root out/media/ogg/Android --dump-media tmp/bnk_media --check
"""

from __future__ import annotations

import argparse
import json
import os
import struct
import sys
import zipfile
from collections import Counter

# ---------------------------------------------------------------- 常量

BNK_PREFIX = "assets/Audio/GeneratedSoundBanks/Android/"
INFO_JSON = BNK_PREFIX + "SoundbanksInfo.json"

T_SOUND = 0x02
T_ACTION = 0x03
T_EVENT = 0x04
T_RANDOM_SEQ = 0x05
T_SWITCH = 0x06
T_ACTOR_MIXER = 0x07
T_BLEND = 0x09
T_MUSIC_SEG = 0x0A
T_MUSIC_TRACK = 0x0B
T_MUSIC_SWITCH = 0x0C
T_MUSIC_PLAYLIST = 0x0D

# 能持有子对象、需要继续递归的类型
CHILD_TYPES = {
    T_SOUND, T_RANDOM_SEQ, T_SWITCH, T_ACTOR_MIXER, T_BLEND,
    T_MUSIC_SEG, T_MUSIC_TRACK, T_MUSIC_SWITCH, T_MUSIC_PLAYLIST,
}
# 有“子对象列表”的容器类型（Sound/Track 例外，单独处理）
LIST_TYPES = {
    T_RANDOM_SEQ, T_SWITCH, T_ACTOR_MIXER, T_BLEND,
    T_MUSIC_SEG, T_MUSIC_SWITCH, T_MUSIC_PLAYLIST,
}

TYPE_NAMES = {
    0x01: "Settings", 0x02: "Sound", 0x03: "Action", 0x04: "Event",
    0x05: "Random/Sequence", 0x06: "Switch", 0x07: "Actor-Mixer",
    0x08: "AudioBus", 0x09: "Blend", 0x0A: "MusicSegment",
    0x0B: "MusicTrack", 0x0C: "MusicSwitch", 0x0D: "MusicPlaylist",
    0x0E: "Attenuation", 0x0F: "DialogueEvent", 0x10: "MotionBus",
    0x11: "MotionFX", 0x12: "Effect", 0x13: "AuxBus", 0x14: "LFO",
    0x15: "Envelope", 0x16: "AudioDevice", 0x17: "TimeModulator",
}

# AkActionType：只有 Play 会把事件和音频对象连起来
ACTION_PLAY = 0x0403
ACTION_STOP = {0x0102, 0x0103}

# 容器 DirectParentID 偏移（仅用于一致性自检）
PARENT_OFFSET = {
    T_RANDOM_SEQ: 13, T_SWITCH: 13, T_ACTOR_MIXER: 13, T_BLEND: 13,
    T_MUSIC_SEG: 14, T_MUSIC_SWITCH: 14, T_MUSIC_PLAYLIST: 14,
}

# Music Track 里音源的 pluginID 前缀（PCM/Vorbis/ADPCM/...）
SOURCE_PLUGIN_IDS = {0x00040001, 0x00040002, 0x00040003, 0x00040004}

# Sound 的 pluginID 分类：这两个不是“固定媒体”，不能把 sourceID 当媒体 ID
PLUGIN_EXTERNAL_SOURCE = 0x00650002   # Wwise External Source：运行时由代码传文件名
PLUGIN_SILENCE = 0x00080001           # Silence：没有音源


def u32(buf: bytes, off: int) -> int:
    return struct.unpack_from("<I", buf, off)[0]


def u16(buf: bytes, off: int) -> int:
    return struct.unpack_from("<H", buf, off)[0]


# ---------------------------------------------------------------- chunk / bank

def split_chunks(data: bytes):
    """把 bnk 切成 {tag: (offset, size)}，未知 chunk 也保留。"""
    chunks = {}
    off = 0
    n = len(data)
    while off + 8 <= n:
        tag = data[off:off + 4]
        size = u32(data, off + 4)
        if off + 8 + size > n:
            raise ValueError(f"chunk {tag!r} @{off} size {size} 越界（文件 {n} 字节）")
        chunks[tag.decode("latin-1")] = (off + 8, size)
        off += 8 + size
    return chunks


def parse_didx(data: bytes, chunks) -> dict[int, tuple[int, int]]:
    """返回 {mediaID: (DATA 内偏移, 字节数)}。"""
    if "DIDX" not in chunks:
        return {}
    off, size = chunks["DIDX"]
    if size % 12:
        raise ValueError(f"DIDX 长度 {size} 不是 12 的倍数")
    out = {}
    for p in range(off, off + size, 12):
        mid, moff, msize = struct.unpack_from("<III", data, p)
        out[mid] = (moff, msize)
    return out


def parse_hirc(data: bytes, chunks):
    """返回 [(type, body_offset, body_size)]。body_offset 指向 body 起始。"""
    if "HIRC" not in chunks:
        return []
    off, size = chunks["HIRC"]
    count = u32(data, off)
    p = off + 4
    out = []
    end = off + size
    for i in range(count):
        if p + 5 > end:
            raise ValueError(f"HIRC 第 {i} 个对象头越界")
        otype = data[p]
        osize = u32(data, p + 1)
        body = p + 5
        if body + osize > end:
            raise ValueError(f"HIRC 第 {i} 个对象 body 越界（type 0x{otype:02x}）")
        out.append((otype, body, osize))
        p = body + osize
    return out


# ---------------------------------------------------------------- HIRC 对象

def parse_sound(data: bytes, off: int, size: int):
    """Sound: id / pluginID / streamType / sourceID。"""
    if size < 13:
        raise ValueError(f"Sound body 只有 {size} 字节")
    return {
        "id": u32(data, off),
        "plugin_id": u32(data, off + 4),
        "stream_type": data[off + 8],
        "source_id": u32(data, off + 9),
    }


def parse_action(data: bytes, off: int, size: int):
    if size < 10:
        raise ValueError(f"Action body 只有 {size} 字节")
    return {
        "id": u32(data, off),
        "action_type": u16(data, off + 4),
        "target_id": u32(data, off + 6),
    }


def parse_event(data: bytes, off: int, size: int):
    if size < 5:
        raise ValueError(f"Event body 只有 {size} 字节")
    n = data[off + 4]
    if 5 + 4 * n > size:
        raise ValueError(f"Event 声明 {n} 个 action 但 body 只有 {size} 字节")
    acts = [u32(data, off + 5 + 4 * i) for i in range(n)]
    return {"id": u32(data, off), "actions": acts}


def parse_music_track_sources(data: bytes, off: int, size: int):
    """Music Track 没有子对象 ID，body 内直接嵌 AkBankSourceData 序列。

    用 ``u32 pluginID(0x0004xxxx) + u8 streamType + u32 sourceID`` 定位音源；
    实测 331/331 条轨道都能命中，且同一 track 内偏移稳定（@9 起）。
    """
    srcs = []
    end = off + size
    p = off + 4
    while p + 9 <= end:
        if u32(data, p) in SOURCE_PLUGIN_IDS:
            srcs.append({
                "source_id": u32(data, p + 5),
                "stream_type": data[p + 4],
                "plugin_id": u32(data, p),
            })
            p += 9
        else:
            p += 1
    return srcs


def find_children(data: bytes, off: int, size: int, obj_id: int,
                  types: dict[int, int], stats: Counter | None = None):
    """在容器 body 里定位子对象 ID 列表。

    为什么不用固定偏移：NodeBaseParams 长度随 FX / 衰减 / 状态参数变化，
    子列表前面还夹着 playlist、switch 映射等变长段。这里改成“结构扫描”：

      对每个候选位置 q，读 u32 v；若 1 <= v <= 300 且 q+4+4v 不越界，
      并且紧随其后的 v 个 u32 全部是**本 bank 已解析出的对象 ID**、
      类型属于可做子对象的类型、且不等于自己 —— 就认为命中。

    打分：先取子对象数最多的候选；同数取列表结束位置最靠后的候选
    （真正的子列表总在各段参数之后；父对象 ID 之类的小段会被这个规则排除）。

    这个判定不依赖具体版本布局，已用 SoundbanksInfo.json 的 183 个
    “事件→streamed 媒体”集合做外部对拍（183/183 全覆盖）。
    """
    end = off + size
    best = None
    for q in range(off + 8, end - 4):
        v = u32(data, q)
        if v < 1 or v > 300:
            continue
        if q + 4 + 4 * v > end:
            continue
        kids = []
        for j in range(v):
            kid = u32(data, q + 4 + 4 * j)
            ktype = types.get(kid)
            if ktype is None or kid == obj_id or ktype not in CHILD_TYPES:
                break
            kids.append(kid)
        if len(kids) != v:
            continue
        score = (v, q + 4 + 4 * v)
        if best is None or score > best[0]:
            best = (score, kids)
    if stats is not None and best is not None:
        stats["containers_with_children"] += 1
    return best[1] if best else []


def parse_bank(name: str, data: bytes, text: str | None):
    """解析单个 bnk，返回对象表与图信息。"""
    chunks = split_chunks(data)
    if "BKHD" not in chunks:
        raise ValueError("缺少 BKHD")
    bkhd_off, bkhd_size = chunks["BKHD"]
    version = u32(data, bkhd_off)
    bank_id = u32(data, bkhd_off + 4)
    language_id = u32(data, bkhd_off + 8) if bkhd_size >= 12 else 0

    didx = parse_didx(data, chunks)

    objects: dict[int, dict] = {}
    hirc = parse_hirc(data, chunks)
    # 第一遍：先登记所有 ID→类型，供子列表扫描判定
    types: dict[int, int] = {}
    for otype, boff, bsize in hirc:
        if bsize >= 4:
            types[u32(data, boff)] = otype

    stats = Counter()
    for otype, boff, bsize in hirc:
        if bsize < 4:
            continue
        if otype == T_SOUND:
            obj = parse_sound(data, boff, bsize)
            obj["type"] = otype
            objects[obj["id"]] = obj
        elif otype == T_ACTION:
            obj = parse_action(data, boff, bsize)
            obj["type"] = otype
            objects[obj["id"]] = obj
        elif otype == T_EVENT:
            obj = parse_event(data, boff, bsize)
            obj["type"] = otype
            objects[obj["id"]] = obj
        elif otype == T_MUSIC_TRACK:
            obj = {
                "id": u32(data, boff), "type": otype,
                "sources": parse_music_track_sources(data, boff, bsize),
            }
            objects[obj["id"]] = obj
        elif otype in LIST_TYPES:
            oid = u32(data, boff)
            par_off = PARENT_OFFSET.get(otype)
            parent = (u32(data, boff + par_off)
                      if par_off is not None and bsize >= par_off + 4 else None)
            objects[oid] = {
                "id": oid, "type": otype, "parent": parent,
                "children": find_children(data, boff, bsize, oid, types, stats),
            }
        else:
            oid = u32(data, boff) if bsize >= 4 else -1
            if oid >= 0:
                objects[oid] = {"id": oid, "type": otype}

    event_names, memory_names = parse_bank_txt(text) if text else ({}, {})
    return {
        "name": name,
        "version": version,
        "bank_id": bank_id,
        "language_id": language_id,
        "didx": didx,
        "types": types,
        "objects": objects,
        "event_names": event_names,
        "memory_names": memory_names,
        "stats": stats,
        "size": len(data),
    }


# ---------------------------------------------------------------- txt 元数据

def parse_bank_txt(text: str):
    """解析 Wwise 导出的 .txt：

    Event 段：``\\t<ID>\\t<Name>\\t...``
    In Memory Audio 段：``\\t<ID>\\t<Name>\\t<Audio source file>\\t...``
    """
    events, memory = {}, {}
    section = None
    for line in text.splitlines():
        if not line.startswith("\t"):
            section = line.split("\t", 1)[0].strip()
            continue
        if not section:
            continue
        if section == "Event":
            f = line.split("\t")
            if len(f) >= 3 and f[1].strip().isdigit():
                events[int(f[1])] = f[2].strip()
        elif section == "In Memory Audio":
            f = line.split("\t")
            if len(f) >= 3 and f[1].strip().isdigit():
                memory[int(f[1])] = f[2].strip()
    return events, memory


# ---------------------------------------------------------------- 图遍历

def collect_media(bank: dict, obj_id: int, acc: list, seen: set, depth: int = 0):
    """从对象递归收集媒体，acc 里放 (媒体 ID 或 None, streamType, 来源, 说明)。

    * 普通音源（pluginID 0x0004xxxx）：sourceID 就是 .wem 的 short ID。
    * External Source（pluginID 0x00650002）：运行时由代码传文件名，
      sourceID 是插件实例号而不是媒体号，**不能**当媒体 ID 用。
    * Silence（pluginID 0x00080001）：没有音源。
    """
    if obj_id in seen or depth > 32:
        return
    seen.add(obj_id)
    obj = bank["objects"].get(obj_id)
    if obj is None:
        return
    t = obj["type"]
    if t == T_SOUND:
        plug = obj["plugin_id"]
        if plug in SOURCE_PLUGIN_IDS:
            acc.append((obj["source_id"], obj["stream_type"], "Sound", hex(plug)))
        elif plug == PLUGIN_EXTERNAL_SOURCE:
            acc.append((None, obj["stream_type"], "ExternalSource", hex(plug)))
        elif plug == PLUGIN_SILENCE:
            acc.append((None, obj["stream_type"], "Silence", hex(plug)))
        else:
            acc.append((None, obj["stream_type"], "UnknownPlugin", hex(plug)))
    elif t == T_MUSIC_TRACK:
        for s in obj["sources"]:
            if s["source_id"] == 0:
                continue
            acc.append((s["source_id"], s["stream_type"], "MusicTrack", hex(s["plugin_id"])))
    else:
        for kid in obj.get("children", ()):
            collect_media(bank, kid, acc, seen, depth + 1)


def resolve_events(banks, global_index):
    """事件 → 媒体。优先在本 bank 内解析，跨 bank 目标再查全局索引。

    返回 (event_map, 未解析目标计数, 用到外部音源的事件集合, 音源种类计数)。
    """
    result = {}
    unresolved_targets = Counter()
    external_events = set()
    kinds = Counter()
    for bank in banks:
        objs = bank["objects"]
        for eid, obj in objs.items():
            if obj["type"] != T_EVENT:
                continue
            name = bank["event_names"].get(eid)
            if not name:
                continue
            media = []
            for aid in obj["actions"]:
                act = objs.get(aid)
                host = bank
                if act is None:
                    # 极端情况：action 不在此 bank（跨 bank 引用）
                    alt = global_index.get(aid)
                    if not alt:
                        unresolved_targets[aid] += 1
                        continue
                    host, act = alt
                if act["type"] != T_ACTION or act["action_type"] != ACTION_PLAY:
                    continue
                tgt = act["target_id"]
                if tgt not in host["objects"]:
                    alt = global_index.get(tgt)
                    if not alt:
                        unresolved_targets[tgt] += 1
                        continue
                    host = alt[0]
                collect_media(host, tgt, media, set())
            if not media:
                continue
            for m in media:
                kinds[m[2]] += 1
            if any(m[2] == "ExternalSource" for m in media):
                external_events.add(name)
            ids = [m[0] for m in media if m[0] is not None]
            if ids:
                result.setdefault(name, []).extend(ids)
    return result, unresolved_targets, external_events, kinds


# ---------------------------------------------------------------- 媒体落盘

def build_media_index(banks, ogg_roots, streamed_ids=None):
    """媒体 ID → 文件名 / 是否内嵌 / 是否存在 ogg。

    ``ogg_roots`` 是目录列表（按顺序查）：
      * ``<root>/<mediaID>.ogg``                —— streaming 媒体（原名即 short ID）
      * ``<root>/Chinese/cn/<Name>.ogg`` 等     —— 语言资源里按 In Memory Audio 名字命名的外部源

    ``streamed_ids`` 来自 SoundbanksInfo.json 的 StreamedFiles：如果某个 ID 既在
    DIDX 里又是 streaming 文件，那 DIDX 里存的只是它的**头部预取副本**（Prefetch），
    真正能播的是外层 <id>.ogg。
    """
    if isinstance(ogg_roots, str):
        ogg_roots = [ogg_roots]
    ogg_roots = [r for r in ogg_roots if r]
    streamed_ids = streamed_ids or set()
    index = {}
    for bank in banks:
        for mid, (moff, msize) in bank["didx"].items():
            e = index.setdefault(mid, {"id": mid, "banks": [], "embedded": True,
                                       "size": msize})
            e["banks"].append(bank["name"])
            for nm in (bank["memory_names"].get(mid),):
                if nm and "name" not in e:
                    e["name"] = nm
    for bank in banks:
        for obj in bank["objects"].values():
            if obj["type"] == T_SOUND:
                if obj["plugin_id"] not in SOURCE_PLUGIN_IDS:
                    continue  # 外部音源 / 静音：sourceID 不是媒体号
                if obj["source_id"] == 0:
                    continue  # 无音源的占位对象
                e = index.setdefault(obj["source_id"],
                                     {"id": obj["source_id"], "banks": [], "embedded": False})
                if obj["id"] not in e.get("sound_objects", ()):
                    e.setdefault("sound_objects", []).append(obj["id"])
                e.setdefault("stream_types", sorted({obj["stream_type"]}))
                if bank["name"] not in e["banks"]:
                    e["banks"].append(bank["name"])
            elif obj["type"] == T_MUSIC_TRACK:
                for s in obj["sources"]:
                    if s["source_id"] == 0 or s["plugin_id"] not in SOURCE_PLUGIN_IDS:
                        continue
                    e = index.setdefault(s["source_id"],
                                         {"id": s["source_id"], "banks": [], "embedded": False})
                    if bank["name"] not in e["banks"]:
                        e["banks"].append(bank["name"])

    # 语言 → 目录（中文/日文 bank 的内嵌媒体按 In Memory Audio 名字落到 cn/jp）
    lang_dirs = {"Chinese": os.path.join("Chinese", "cn"),
                 "Japanese": os.path.join("Japanese", "jp")}
    for mid, e in index.items():
        e["file"] = None
        if not ogg_roots:
            continue
        for root in ogg_roots:
            numeric = os.path.join(root, f"{mid}.ogg")
            if os.path.isfile(numeric):
                e["file"] = numeric
                e["file_kind"] = "numeric"
                break
        if e["file"]:
            continue
        nm = e.get("name")
        if nm:
            for root in ogg_roots:
                for lang, sub in lang_dirs.items():
                    cand = os.path.join(root, sub, nm + ".ogg")
                    if os.path.isfile(cand):
                        e["file"] = cand
                        e["file_kind"] = "named"
                        break
                if e["file"]:
                    break
    # prefetch：DIDX 里只是 streaming 媒体头部的副本（体积很小），真正可播的是外层 <id>.ogg
    for mid, e in index.items():
        if e.get("embedded") and mid in streamed_ids:
            e["prefetch"] = True
    return index


# ---------------------------------------------------------------- 验证

def load_streamed_ids(zf: zipfile.ZipFile):
    """SoundbanksInfo.json 里登记的 streaming 媒体 ID 集合（用于识别 prefetch 副本）。"""
    if INFO_JSON not in zf.namelist():
        return set()
    info = json.loads(zf.read(INFO_JSON))["SoundBanksInfo"]
    return {int(f["Id"]) for f in info.get("StreamedFiles", [])}


def verify_against_json(zf: zipfile.ZipFile, event_map: dict):
    """用 SoundbanksInfo.json 的 ReferencedStreamedFiles 做外部对拍。

    该字段只列 streaming 媒体（不含 bank 内嵌），所以只检查
    “JSON 的集合 ⊆ 我们解析出的集合”，并报告缺口。
    """
    if INFO_JSON not in zf.namelist():
        return None
    info = json.loads(zf.read(INFO_JSON))["SoundBanksInfo"]
    ref = {}
    for b in info.get("SoundBanks", []):
        for e in b.get("IncludedEvents", []):
            files = e.get("ReferencedStreamedFiles") or []
            if files:
                ref.setdefault(e["Name"], set()).update(int(f["Id"]) for f in files)
    covered = 0
    missing = []
    for name, ids in ref.items():
        ours = set(event_map.get(name, ()))
        if ids <= ours:
            covered += 1
        else:
            missing.append({"event": name, "missing": sorted(ids - ours)})
    return {
        "events_with_streamed_media": len(ref),
        "subset_covered": covered,
        "missing": missing,
        "note": "JSON 只列 streaming 媒体；bank 内嵌媒体不会出现在这里，故用子集判定",
    }


# ---------------------------------------------------------------- 主流程

def main(argv=None):
    ap = argparse.ArgumentParser(description="解析 Wwise SoundBank，产出事件→媒体映射")
    ap.add_argument("--apk", default="raw/base.apk", help="APK 路径")
    ap.add_argument("--out", default="out/p5/audio", help="输出目录")
    ap.add_argument("--ogg-root", action="append", default=None,
                    help="ogg 根目录，可重复；默认 out/media/ogg/Android 与 out/p5/audio/ogg_embedded")
    ap.add_argument("--dump-media", default=None,
                    help="可选：把 bank 内嵌媒体按 <id>.wem 导出到此目录")
    ap.add_argument("--check", action="store_true", help="输出容器父子一致性自检")
    args = ap.parse_args(argv)
    if not args.ogg_root:
        args.ogg_root = ["out/media/ogg/Android",
                         os.path.join(args.out, "ogg_embedded")]
    try:  # Windows 控制台默认 GBK，中文统计会乱码
        sys.stdout.reconfigure(encoding="utf-8", errors="replace")
    except Exception:
        pass

    if os.path.isdir(args.apk):
        apk_path = os.path.join(args.apk, "base.apk")
    else:
        apk_path = args.apk
    if not os.path.isfile(apk_path):
        sys.exit(f"找不到 APK：{apk_path}")

    os.makedirs(args.out, exist_ok=True)
    zf = zipfile.ZipFile(apk_path)
    bnk_names = sorted(n for n in zf.namelist()
                       if n.startswith(BNK_PREFIX) and n.endswith(".bnk"))
    if not bnk_names:
        sys.exit("APK 里没有找到 bnk")

    banks = []
    errors = []
    for n in bnk_names:
        data = zf.read(n)
        txt_name = n[:-4] + ".txt"
        text = zf.read(txt_name).decode("utf-8", "replace") if txt_name in zf.namelist() else None
        short = n[len(BNK_PREFIX):]
        try:
            banks.append(parse_bank(short, data, text))
        except Exception as exc:  # 单 bank 失败不能拖垮整体
            errors.append({"bank": short, "error": f"{type(exc).__name__}: {exc}"})

    # 全局索引（跨 bank 的 Play 目标 / action 引用）
    global_index = {}
    for bank in banks:
        for oid, obj in bank["objects"].items():
            global_index.setdefault(oid, (bank, obj))

    media_by_event, unresolved, external_events, source_kinds = resolve_events(banks, global_index)
    event_map = {name: sorted(set(ids)) for name, ids in sorted(media_by_event.items())}

    media_index = build_media_index(banks, args.ogg_root, load_streamed_ids(zf))
    # 统计
    obj_counter = Counter()
    for bank in banks:
        for obj in bank["objects"].values():
            obj_counter[obj["type"]] += 1
    total_events = sum(1 for b in banks for o in b["objects"].values() if o["type"] == T_EVENT)
    plugin_census = Counter()
    for bank in banks:
        for obj in bank["objects"].values():
            if obj["type"] == T_SOUND:
                p = obj["plugin_id"]
                kind = ("pcm/vorbis" if p in SOURCE_PLUGIN_IDS else
                        "external-source" if p == PLUGIN_EXTERNAL_SOURCE else
                        "silence" if p == PLUGIN_SILENCE else f"other 0x{p:08x}")
                plugin_census[kind] += 1
    play_actions = sum(1 for b in banks for o in b["objects"].values()
                       if o["type"] == T_ACTION and o["action_type"] == ACTION_PLAY)
    stop_actions = sum(1 for b in banks for o in b["objects"].values()
                       if o["type"] == T_ACTION and o["action_type"] in ACTION_STOP)

    # 事件覆盖：有媒体的 / 无媒体的（多为 Stop/Pause/State 类）
    with_media = len(event_map)
    referenced = set()
    for ids in event_map.values():
        referenced.update(ids)
    have_ogg = {m for m in referenced if media_index.get(m, {}).get("file")}
    embedded_ref = {m for m in referenced if media_index.get(m, {}).get("embedded")}
    missing_ref = referenced - have_ogg

    # 全部媒体（不只被事件引用的）
    all_media = set(media_index)
    all_with_ogg = {m for m in all_media if media_index[m].get("file")}

    report = {
        "apk": os.path.abspath(apk_path),
        "banks": len(banks),
        "bank_languages": dict(Counter(b["name"].split("/")[0] if "/" in b["name"] else "SFX"
                                       for b in banks)),
        "bank_version": dict(Counter(b["version"] for b in banks)),
        "banks_failed": errors,
        "objects": {TYPE_NAMES.get(t, f"0x{t:02x}"): c for t, c in sorted(obj_counter.items())},
        "objects_total": sum(obj_counter.values()),
        "events_total": total_events,
        "actions_play": play_actions,
        "actions_stop": stop_actions,
        "sound_plugin_census": dict(plugin_census),
        "source_kinds_reached_by_events": dict(source_kinds),
        "events_with_external_source": len(external_events),
        "events_mapped": with_media,
        "events_unmapped": total_events - with_media,
        "event_media_links": sum(len(v) for v in event_map.values()),
        "media_referenced": len(referenced),
        "media_referenced_with_ogg": len(have_ogg),
        "media_referenced_missing": len(missing_ref),
        "media_referenced_embedded": len(embedded_ref),
        "media_all": len(all_media),
        "media_all_with_ogg": len(all_with_ogg),
        "event_coverage_with_ogg": round(
            sum(1 for ids in event_map.values() if any(m in have_ogg for m in ids)) / with_media, 4)
        if with_media else 0.0,
        "unresolved_targets": len(unresolved),
        "unresolved_target_examples": [f"0x{k:08x}" for k, _ in unresolved.most_common(5)],
    }
    if args.check:
        # 自检：容器→容器边是否与子对象自己的 DirectParentID 一致
        total_edges = kept = 0
        for bank in banks:
            for oid, obj in bank["objects"].items():
                if obj["type"] not in LIST_TYPES:
                    continue
                for kid in obj.get("children", ()):
                    kobj = bank["objects"].get(kid)
                    if not kobj or kobj.get("parent") is None:
                        continue
                    total_edges += 1
                    if kobj["parent"] == oid:
                        kept += 1
        report["parent_consistency"] = {
            "container_edges": total_edges,
            "parent_matches": kept,
            "rate": round(kept / total_edges, 4) if total_edges else None,
            "note": "Sound/Track 的 parent 偏移不稳定，不参与判定；容器边一致率是"
                    "子列表扫描正确性的独立证据",
        }

    ver = verify_against_json(zf, event_map)
    if ver:
        report["verify_soundbanksinfo"] = ver

    with open(os.path.join(args.out, "event_map.json"), "w", encoding="utf-8") as f:
        json.dump(event_map, f, ensure_ascii=False, indent=1, sort_keys=True)

    # 用到 External Source 的事件单独列出来：这些事件播什么由代码传的文件名决定，
    # 光靠 bank 解析不出固定媒体，PC 版必须接对话/剧情表才能放音
    with open(os.path.join(args.out, "external_source_events.json"), "w", encoding="utf-8") as f:
        json.dump(sorted(external_events), f, ensure_ascii=False, indent=1)

    media_out = {}
    for mid, e in sorted(media_index.items()):
        rec = {"id": mid, "embedded": bool(e.get("embedded")),
               "banks": e.get("banks", [])[:6]}
        if e.get("prefetch"):
            rec["prefetch"] = True
        if "size" in e:
            rec["size"] = e["size"]
        if "name" in e:
            rec["name"] = e["name"]
        if "file" in e and e["file"]:
            rec["file"] = e["file"].replace("\\", "/")
            rec["file_kind"] = e.get("file_kind")
        media_out[str(mid)] = rec
    with open(os.path.join(args.out, "media_index.json"), "w", encoding="utf-8") as f:
        json.dump(media_out, f, ensure_ascii=False, indent=1, sort_keys=True)

    with open(os.path.join(args.out, "parse_report.json"), "w", encoding="utf-8") as f:
        json.dump(report, f, ensure_ascii=False, indent=2)

    if args.dump_media:
        os.makedirs(args.dump_media, exist_ok=True)
        dumped = prefetch_skipped = 0
        for bank in banks:
            if not bank["didx"]:
                continue
            data = zf.read(BNK_PREFIX + bank["name"])
            chunks = split_chunks(data)
            if "DATA" not in chunks:
                continue
            doff, dsize = chunks["DATA"]
            for mid, (moff, msize) in bank["didx"].items():
                # prefetch 是一条 streaming 媒体的头部副本，完整音频在外层 <id>.ogg 里，
                # 导出来也转不了，直接跳过
                if media_index.get(mid, {}).get("prefetch"):
                    prefetch_skipped += 1
                    continue
                out = os.path.join(args.dump_media, f"{mid}.wem")
                if os.path.exists(out):
                    continue
                if moff + msize > dsize:
                    errors.append({"bank": bank["name"],
                                   "error": f"DIDX {mid} 越界 ({moff}+{msize}>{dsize})"})
                    continue
                with open(out, "wb") as f:
                    f.write(data[doff + moff: doff + moff + msize])
                dumped += 1
        report["media_dumped"] = dumped
        report["media_prefetch_skipped"] = prefetch_skipped
        with open(os.path.join(args.out, "parse_report.json"), "w", encoding="utf-8") as f:
            json.dump(report, f, ensure_ascii=False, indent=2)

    # 控制台摘要
    print(f"banks           : {len(banks)} (failed {len(errors)})")
    print(f"objects         : {report['objects_total']}")
    print(f"events          : {total_events}  play_actions {play_actions}  stop_actions {stop_actions}")
    print(f"events with media: {with_media}  links {report['event_media_links']}")
    print(f"media referenced : {len(referenced)}  with ogg {len(have_ogg)}  "
          f"missing {len(missing_ref)}  embedded {len(embedded_ref)}")
    print(f"event coverage  : {report['event_coverage_with_ogg'] * 100:.1f}% 的事件至少有一个 ogg")
    if ver:
        print(f"verify json     : {ver['subset_covered']}/{ver['events_with_streamed_media']} "
              f"事件覆盖了 SoundbanksInfo 里的 streaming 媒体集合")
    print(f"written         : {args.out}/event_map.json, media_index.json, parse_report.json")


if __name__ == "__main__":
    main()
