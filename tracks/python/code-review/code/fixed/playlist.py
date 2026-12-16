from dataclasses import dataclass


@dataclass
class Track:
    title: str
    seconds: int


class Playlist:
    def __init__(self, owner: str, tracks: list[Track] | None = None):
        self.owner = owner
        self.tracks = list(tracks or [])
        self.history: list[str] = []

    def add(self, track: Track) -> None:
        self.tracks.append(track)
        self.history.append(track.title)

    def remove_short(self, min_seconds: int) -> None:
        self.tracks = [t for t in self.tracks if t.seconds >= min_seconds]

    def by_duration(self) -> list[Track]:
        return sorted(self.tracks, key=lambda t: t.seconds)

    def total_seconds(self) -> int:
        return sum(t.seconds for t in self.tracks)
