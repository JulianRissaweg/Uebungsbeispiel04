using System;

struct Album
{
    public string Artist;
    public string Title;
    public int ReleaseYear;
    public int Condition;
}

class Program
{

    static Album CreateAlbum(string artist, string title, int releaseYear, int condition)
    {
        Album album;

        album.Artist = artist;
        album.Title = title;
        album.ReleaseYear = releaseYear;
        album.Condition = condition;

        return album;
    }

    static void SearchByArtist(Album[] shelf, int albumCount, string artist)
    {
        for (int i = 0; i < albumCount; i++)
        {
            if (shelf[i].Artist == artist)
            {
                Console.WriteLine(
                    shelf[i].Artist + " - " +
                    shelf[i].Title + " (" +
                    shelf[i].ReleaseYear + ")"
                    );
            }
        }
    }
    
    static void SearchByTitle(Album[] shelf, int albumCount, string title)
    {
        for (int i = 0; i < albumCount; i++)
        {
            if (shelf[i].Title == title)
            {
                Console.WriteLine(
                    shelf[i].Artist + " - " +
                    shelf[i].Title + " (" +
                    shelf[i].ReleaseYear + ")"
                );
            }
        }
    }
    
    static void SearchBeforeYear(Album[] shelf, int albumCount, int year)
    {
        for (int i = 0; i < albumCount; i++)
        {
            if (shelf[i].ReleaseYear < year)
            {
                Console.WriteLine(
                    shelf[i].Artist + " - " +
                    shelf[i].Title + " (" +
                    shelf[i].ReleaseYear + ")"
                );
            }
        }
    }
    
    static void SearchAfterYear(Album[] shelf, int albumCount, int year)
    {
        for (int i = 0; i < albumCount; i++)
        {
            if (shelf[i].ReleaseYear > year)
            {
                Console.WriteLine(
                    shelf[i].Artist + " - " +
                    shelf[i].Title + " (" +
                    shelf[i].ReleaseYear + ")"
                );
            }
        }
    }

    static void AddAlbum(Album[] shelf, ref int albumCount, string artist, string title, int year, int condition)
    {
        shelf[albumCount] = CreateAlbum(artist, title, year, condition);
        albumCount++;
    }

    static void ShowAllAlbums(Album[] shelf, int albumCount)
    {
        for (int i = 0; i < albumCount; i++)
        {
            Console.WriteLine(
                "Album: " + shelf[i].Title +
                ", Artist: " + shelf[i].Artist +
                ", ReleaseYear: " + shelf[i].ReleaseYear +
                ", Condition: " + shelf[i].Condition
            );
        }
    }

    static void AddAlbumMenu(Album[] shelf, ref int albumCount)
    {
        Console.Write("Artist: ");
        string artist = Console.ReadLine();

        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Release Year: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Condition: ");
        int condition = int.Parse(Console.ReadLine());

        AddAlbum(shelf, ref albumCount, artist, title, year, condition);
    }
    
    static void SearchArtistMenu(Album[] shelf, int albumCount)
    {
        Console.Write("Artist: ");
        string artist = Console.ReadLine();

        SearchByArtist(shelf, albumCount, artist);
    }
    
    static void SearchTitleMenu(Album[] shelf, int albumCount)
    {
        Console.Write("Title: ");
        string title = Console.ReadLine();

        SearchByTitle(shelf, albumCount, title);
    }
    
    static void SearchBeforeYearMenu(Album[] shelf, int albumCount)
    {
        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        SearchBeforeYear(shelf, albumCount, year);
    }
    
    static void SearchAfterYearMenu(Album[] shelf, int albumCount)
    {
        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        SearchAfterYear(shelf, albumCount, year);
    }
    
    static void Main()
    {

        Album[] shelf = new Album[10];
        int albumCount = 0;
        int choice = -1;

        while (choice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("What do you want to do?");
            Console.WriteLine("[1] Add Album");
            Console.WriteLine("[2] Print all available");
            Console.WriteLine("[3] Search By Artist");
            Console.WriteLine("[4] Search By Title");
            Console.WriteLine("[5] Search before Year");
            Console.WriteLine("[6] Search after Year");
            Console.WriteLine("[0] End");

            Console.Write("Choice: ");
            choice = int.Parse(Console.ReadLine());


            switch (choice)
            {
                case 1:
                    AddAlbumMenu(shelf, ref albumCount);
                    break;

                case 2:
                    ShowAllAlbums(shelf, albumCount);
                    break;

                case 3:
                    SearchArtistMenu(shelf, albumCount);
                    break;

                case 4:
                    SearchTitleMenu(shelf, albumCount);
                    break;

                case 5:
                    SearchBeforeYearMenu(shelf, albumCount);
                    break;

                case 6:
                    SearchAfterYearMenu(shelf, albumCount);
                    break;
                

                case 0:
                    Console.WriteLine("Program ended.");
                    break;

                default:
                    Console.WriteLine("Invalid input.");
                    break;
            }
        }
    }
}