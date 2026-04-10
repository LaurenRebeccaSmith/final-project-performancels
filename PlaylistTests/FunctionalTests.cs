using NUnit.Framework;
using System.Diagnostics;
using final_project_performance;

public class FunctionalTests
{
    [Test]
    public void TestAddSongExample()
    {
        var playlist = new NoDataStructurePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        
        Assert.That(playlist.Length, Is.EqualTo(1));
    }
    
    [Test]
    public void TestRemoveSongExample()
    {
        var playlist = new NoDataStructurePlaylist();
        var song = new Song() { Artist = "Rick Astley", Length = 1.2, Title = "Never Gonna Give You Up" };
        playlist.AddSong(song);
        // Note that the Song object is different from the object that was added
        Assert.That(playlist.RemoveSong(new Song() { Title = "Always Gonna Give You Up" }), Is.False);
        
        Assert.That(playlist.Length, Is.EqualTo(1));
    }
    
    public void MoveSongUp()
    {
        var playlist = new NoDataStructurePlaylist();
        var song1 = new Song() { Title = "Song 1" }; 
        var song2 = new Song() { Title = "Song 2" }; 

        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.MoveSongUp(song2);

        var list = playlist.ShowPlaylist();
        Assert.That(list[0], Is.EqualTo(song2));
        Assert.That(list[1], Is.EqualTo(song1));

    }
    
    // MoveSongDown(song)
    public void MoveSongDown()
    {
        var playlist = new NoDataStructurePlaylist();
        var song1 = new Song() { Title = "Song 1" }; 
        var song2 = new Song() { Title = "Song 2" }; 

        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.MoveSongDown(song1);

        var list = playlist.ShowPlaylist();
        Assert.That(list[0], Is.EqualTo(song2));
        Assert.That(list[1], Is.EqualTo(song1));

        
    }
    // ShowPlaylist()
    
    public void ShowPlaylist()
    {
        var playlist = new NoDataStructurePlaylist();
        var song1 = new Song() { Title = "Song 1" }; 
        var song2 = new Song() { Title = "Song 1" }; 

        playlist.AddSong(song1);
        playlist.AddSong(song2);
        playlist.MoveSongUp(song2);

        var list = playlist.ShowPlaylist();

        Assert.That(list.Count, Is.EqualTo(2)); 
        Assert.That(list[0], Is.EqualTo(song2));
        Assert.That(list[1], Is.EqualTo(song2));
        
        Assert.That(playlist.Length, Is.EqualTo(1));
    }

    public void AddSong_linked()
    {
        var playlist = new Playlist();
        var song = new Song { Title = "A" };
        playlist.AddSong(song);
        Assert.That(playlist.Length, Is.EqualTo(1));
        var list = playlist.ShowPlaylist();
        Assert.That(list[0], Is.EqualTo(song));
    }
    
    public void PlayNextLinked()
    {
        var playlist = new Playlist();
        var song1 = new Song { Title = "A" };
        var song2 = new Song { Title = "B" };

        playlist.AddSong(song1);
        playlist.AddSong(song2);

        var first = playlist.PlayNext();
        var second = playlist.PlayNext();
        var third = playlist.PlayNext();

        Assert.That(first, Is.EqualTo(song1));
        Assert.That(first, Is.EqualTo(song2));
        Assert.That(first, Is.EqualTo(song1));

    }
    
    public void PlayNextLinked()
    {
        var playlist = new Playlist();
        var song1 = new Song { Title = "A" };
        var song2 = new Song { Title = "B" };

        playlist.AddSong(song1);
        playlist.AddSong(song2);
        var list = playlist.ShowPlaylist();
        Assert.That(list.Count, Is.EqualTo(2));
        Assert.That(list[0], Is.EqualTo(song1)); 
        Assert.That(list[1], Is.EqualTo(song2)); 

    }
}
