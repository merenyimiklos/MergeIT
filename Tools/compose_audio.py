"""Render the original MergeIT workshop loop and its interface instruments."""
from array import array
from pathlib import Path
import math
import random
import wave

RATE = 22050
BEAT = 60 / 104
TAU = math.tau
OUT = Path(__file__).resolve().parents[1] / "Assets/Resources/Audio"
OUT.mkdir(parents=True, exist_ok=True)

def note(track, start, duration, midi, gain, voice):
    first = round(start * RATE)
    length = round(duration * RATE)
    step = TAU * 440 * 2 ** ((midi - 69) / 12) / RATE
    rng = random.Random(first + midi)
    for i in range(length):
        t = i / RATE
        phase = i * step
        env = min(1, t / .009, (length - i) / (.038 * RATE))
        if voice == "keys":
            sample = (math.sin(phase + .75 * math.exp(-7*t) * math.sin(2*phase))
                      + .18 * math.sin(2*phase)) * math.exp(-3.1*t)
        elif voice == "bass":
            sample = (.8 * math.sin(phase) + .13 * math.sin(2*phase)) * math.exp(-2*t)
        elif voice == "hat":
            sample = rng.uniform(-1, 1) * math.exp(-85*t)
        elif voice == "kick":
            sample = math.sin(TAU*(47*t+1.4*(1-math.exp(-20*t)))) * math.exp(-14*t)
        else:
            sample = math.sin(phase + .17*math.sin(phase*3))*math.exp(-5*t)
        track[(first+i) % len(track)] += gain * sample * env

def render(name, track):
    pcm = array("h", (round(32767*math.tanh(v)) for v in track))
    with wave.open(str(OUT / (name+".wav")), "wb") as file:
        file.setparams((1, 2, RATE, 0, "NONE", ""))
        file.writeframes(pcm.tobytes())

chords = [(48,55,59,64), (45,52,55,60), (41,48,52,57), (43,50,53,59),
          (48,55,59,62), (40,47,50,55), (41,48,52,57), (43,50,55,59)]
melody = [(72,76,79), (76,74,72), (69,72,76), (74,71,67),
          (76,79,83), (79,74,71), (77,76,72), (74,71,67)]
track = array("f", [0]) * round(32 * BEAT * RATE)
for bar, chord in enumerate(chords):
    start = bar * 4 * BEAT
    for beat in (0, 2.5):
        note(track,start+beat*BEAT,BEAT*.95,chord[0] - 12,.22,"bass")
    for beat in (.5, 2, 3.5):
        for pitch in chord[1:]:
            note(track,start+beat*BEAT,BEAT*.63,pitch,.085,"keys")
    for beat, pitch in zip((.25,1.75,3), melody[bar]):
        note(track,start+beat*BEAT,BEAT*.94,pitch,.12,"bell")
        note(track,start+(beat+.34)*BEAT,BEAT*.65,pitch,.027,"bell")
    for beat in (0,2):
        note(track,start+beat*BEAT,.19,36,.15,"kick")
    for beat in (.5,1.5,2.5,3.5):
        note(track,start+beat*BEAT,.07,0,.055,"hat")
render("workshop", track)
for name, notes in {"tap":[74],"produce":[60,67],"merge":[67,71,79],"reward":[67,72,76,84]}.items():
    effect=array("f",[0])*round((len(notes)*.066+.21)*RATE)
    for index, pitch in enumerate(notes):
        note(effect,index*.066,.20,pitch,.32,"keys")
    render(name,effect)
