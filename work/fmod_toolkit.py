"""Stub for fmod_toolkit: Ex Astris audio is Wwise (.wem), not FMOD banks.

UnityPy.export imports AudioClipConverter which imports this module at load
time; the real implementation needs pyfmodex + the FMOD shared library.
"""
__all__ = ["get_pyfmodex_system_instance", "raw_to_wav", "sound_to_wav", "subsound_to_wav"]


def _unavailable(*args, **kwargs):
    raise NotImplementedError("fmod_toolkit stub: pyfmodex is not installed (Wwise project)")


get_pyfmodex_system_instance = _unavailable
raw_to_wav = _unavailable
sound_to_wav = _unavailable
subsound_to_wav = _unavailable
