# Task 02: each problem is shown on the original code and checked on the fixed one.
from fixed import playlist as new
from original import playlist as old


def test_default_list_is_shared():
    a, b = old.Playlist("a"), old.Playlist("b")
    a.add(old.Track("x", 100))
    assert len(b.tracks) == 1

    a, b = new.Playlist("a"), new.Playlist("b")
    a.add(new.Track("x", 100))
    assert b.tracks == []


def test_history_is_shared():
    a, b = old.Playlist("a", []), old.Playlist("b", [])
    a.add(old.Track("x", 100))
    assert "x" in b.history

    a, b = new.Playlist("a"), new.Playlist("b")
    a.add(new.Track("x", 100))
    assert b.history == []


def test_neighbouring_short_tracks():
    def make(mod):
        return mod.Playlist("a", [mod.Track("1", 10), mod.Track("2", 10), mod.Track("3", 100)])

    first = make(old)
    first.remove_short(60)
    assert [t.title for t in first.tracks] == ["2", "3"]

    second = make(new)
    second.remove_short(60)
    assert [t.title for t in second.tracks] == ["3"]


def test_sorting_changes_the_playlist():
    for mod, expected in ((old, ["2", "1"]), (new, ["1", "2"])):
        playlist = mod.Playlist("a", [mod.Track("1", 200), mod.Track("2", 100)])
        assert [t.title for t in playlist.by_duration()] == ["2", "1"]
        assert [t.title for t in playlist.tracks] == expected
