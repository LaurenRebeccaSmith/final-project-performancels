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

    public class Playlist
    {
        public class Node
        {
            public Song Data;
            public Node Next;

            public Node(Song song)
            {
                Data = song;
                Next = null;
            }

        }

        private Node head;
        private int length;
        public int Length => length;

        public void AddSong(Song song)
        {
            Node newNode = new Node(song);
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }

                current.Next = newNode;
            }

            length++;
        }


        public void RemoveSong(Song song)
        {
            if (head == null) return;

            if (head.Data == song)
            {
                head = head.Next;
                length--;
                return;
            }

            Node current = head;
            while (current.Next != null)
            {
                if (current.Next.Data == song)
                {
                    current.Next = current.Next.Next;
                    length--;
                    return;
                }

                current = current.Next;
            }
        }

        private Node currentNode; 
        public Song PlayNext()
        {
            if (head == null) return null;

            if (currentNode == null)
                currentNode = head;
            else
            {

                currentNode = currentNode.Next ?? head;
            }

            return currentNode.Data;
        }

        public List<Song> ShowPlaylist()
        {
            List<Song> result = new List<Song>();
            Node current = head;

            while (current != null)
            {
                result.Add(current.Data);
                current = current.Next;
            }

            return result;
        }
    }
    
    public static class Program
    {
        public static void Main()
        {
            Playlist playlist = new Playlist(); 
            playlist.AddSong(new Song {Title = "Song 1"});
            playlist.AddSong(new Song {Title = "Song 2"});
            Console.WriteLine(playlist.PlayNext()?.Title);

        }
    }


}
    
