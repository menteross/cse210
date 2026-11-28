using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("Morning Desk Setup & Gear Tour", "TechWithLiam", 645);
        video1.AddComment(new Comment("Faith Wanjiku", "Toasting the whole spices first makes the aroma incredible."));
        video1.AddComment(new Comment("Brian Otieno", "Tried this for Sunday lunch and the rice came out perfectly fluffy."));
        video1.AddComment(new Comment("Amina Hassan", "Kachumbari on the side is a must with this recipe."));
        video1.AddComment(new Comment("Kevin Mutua", "Clear measurements and easy to follow step by step."));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Beginner C# Classes & Objects Explained", "CodeCrafted", 945);
        video2.AddComment(new Comment("Grace Njeri", "The analogy between a blueprint and an object finally clicked for me."));
        video2.AddComment(new Comment("Daniel Kiprop", "Can you cover constructors and private fields in the next video?"));
        video2.AddComment(new Comment("Esther Mwangi", "Watched this right before my programming lab—super helpful."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("Top 5 Budget Wireless Earbuds Under $50", "SoundCheckDaily", 580);
        video3.AddComment(new Comment("Victor Kamau", "The mic test in windy outdoor conditions really sold me on #2."));
        video3.AddComment(new Comment("Sharon Achieng", "How is the battery life after three hours of continuous calls?"));
        video3.AddComment(new Comment("Peter Njoroge", "Appreciate that you tested bass clarity instead of just reading specs."));
        video3.AddComment(new Comment("Lydia Chebet", "Bought the runner-up pair last month and they have been solid."));
        videos.Add(video3);

        // Display each video and its comments
        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
            Console.WriteLine();
        }
    }
}