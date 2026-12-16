from dataclasses import dataclass


@dataclass
class Track:
    title: str
    seconds: int


class Playlist:
    history = []

    def __init__(self, owner: str, tracks: list[Track] = []):
        self.owner = owner
        self.tracks = tracks

    def add(self, track: Track) -> None:
        self.tracks.append(track)
        self.history.append(track.title)

    def remove_short(self, min_seconds: int) -> None:
        for track in self.tracks:
            if track.seconds < min_seconds:
                self.tracks.remove(track)

    def by_duration(self) -> list[Track]:
        self.tracks.sort(key=lambda t: t.seconds)
        return self.tracks

    def total_seconds(self) -> int:
        return sum(t.seconds for t in self.tracks)
