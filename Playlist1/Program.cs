using System; 
using System.Collections.Generic;
// This program allows me to run my NotFiningPlaylist and interact with the application
// Each of your playlists should also have a Program.cs file which will create a new
// Menu class and then call menu.Display() to show the program. menu.Display() should work
// with any of the playlists that you create.
// create the playlist

// pass the playlist to the common Menu class

// call Display on that newly created menu
namespace final_project_performance
{
    // public static class Program
    // {
    //     private static List<string> playlist = new List<string>();
    //
    //     public static void Main()
    //     {
    //         string[] Menu = { "Add song", "Remove song", "Play next", "move song up", "move song down", "Show playlist"};
    //     }
    //     
    //     while (true) {
    //         
    //         Console.WriteLine("Playlist menu");
    //         
    //         for (int i = 0; i < menuItems.Length; i++)
    //         {
    //             Console.WriteLine($"{i + 1}. {menuItems[i]}"); 
    //         }
    //         
    //
    //     }

    public static class Program
    {

        public static void Main()
        {
            Playlist playlist = new Playlist();

            playlist.AddSong("Song 1");
            playlist.AddSong("Song 2");

            Console.WriteLine(playlist.PlayNext());
            Console.WriteLine(playlist.PlayNext());

        }

    }


    public class Playlist
    {
        private List<string> songs = new List<string>();
        private int currentIndex = 0;

        public void AddSong(string song)
        {
            songs.Add(song);
        }

        public void RemoveSong(string song)
        {
            songs.Remove(song);
        }

        public string PlayNext()
        {
            string currentSong = songs[currentIndex];
            currentIndex = (currentIndex + 1) % songs.Count;
            return currentSong;
        }

        public void MoveSongUp(string song)
        {
            int index = songs.IndexOf(song);
            if (index > 0)
            {
                (songs[index - 1], songs[index]) = (songs[index], songs[index - 1]);

            }
        }

        public void MoveSongDown(string song)
        {
            int index = songs.IndexOf(song);
            if (index >= 0 && index < songs.Count - 1)
            {
                (songs[index + 1], songs[index]) = (songs[index], songs[index + 1]);

            }
        }

        public List<string> ShowPlaylist()
            {
                return new List<string>(songs);
            }
        }
    }

// list or array internally 
// add to code 
// AddSong(song)
// RemoveSong(song)
// PlayNext()
// MoveSongUp(song)
// MoveSongDown(song)
// ShowPlaylist()