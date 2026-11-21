using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // video 1
        Video video1 = new Video("Little Bride - Full Movie", "Purnendu Shekhar", 5400);
        video1.AddComment(new Comment("Idara", "This is one of my favorite movies!"));
        video1.AddComment(new Comment("Uyai", "The acting in Little Bride was so emotional."));
        video1.AddComment(new Comment("Sunny", "Great acting and breakdown of the storyline."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("C# Abstraction Tutorial", "CodeMaster", 645);
        video2.AddComment(new Comment("Frank", "The video really breakdown the concept."));
        video2.AddComment(new Comment("Emma", "Love it can you do a video on Encapsulation."));
        video2.AddComment(new Comment("Ivy", "Great examples, thank you."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Karate Kid - Full Movie", "Christopher Murphey", 8400);
        video3.AddComment(new Comment("Joana", "The crane kick ending is always my best part."));
        video3.AddComment(new Comment("Mia", "The movie is legendary."));
        video3.AddComment(new Comment("Lanto", "I have rewatched the movie at least five time very interesting"));
        videos.Add(video3);

        // Loop through the list of videos and display everything
        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
        }

    }
}
