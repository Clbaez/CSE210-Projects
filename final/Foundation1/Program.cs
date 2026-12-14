using System;

class Program
{
    static void Main(string[] args)
    {
        List<Comment> commentList1 = new List<Comment>();
        Video video1 = new Video("Meow", "Markiplier", 56, commentList1);
        Comment comment1 = new Comment("beethebee8", "director of the #1 film in america right now");
        Comment comment2 = new Comment("JustAHat", "they played this before iron lung at my theater");
        Comment comment3 = new Comment("TradeMark11", "I love how the community collective decided to just not let Mark forget this exists");
        commentList1.Add(comment1);
        commentList1.Add(comment2);
        commentList1.Add(comment3);

        List<Comment> commentList2 = new List<Comment>();
        Video video2 = new Video("The 5 Most Dangerous Chemicals on Earth", "SciShow", 644, commentList2);
        Comment comment4 = new Comment("efoxe2890", "Fluorine: “your electron, hand it over.”");
        Comment comment5 = new Comment("swordsmancs", "Fluorine: “That's a nice electron you've got there, it'd be a shame if somethin were to happen to it”");
        Comment comment6 = new Comment("HalfElfHalfling", @"“It will kill you now, and later”
        
Yep");
        commentList2.Add(comment4);
        commentList2.Add(comment5);
        commentList2.Add(comment6);

        List<Comment> commentList3 = new List<Comment>();
        Video video3 = new Video("Veggietales predicts modern internet humour", "Tibees", 70, commentList3);
        Comment comment7 = new Comment("tibees", @"Last week I was going to take this video down because it had no views and is not like my other vids, but now people are watching it so hello everyone please subscribe to learn the true answer to 2+2 😂 The clip is from a 2003 episode called The Wonderful World of Auto-Tainment. Have a nice day





w e e d e a t e r");
        Comment comment8 = new Comment("OakenTokens", "I'd just like to point out the fact that YouTube's recommendation algorithm basically proved this video's point");
        Comment comment9 = new Comment("Gikksy", "A man walks into a bar. The bartender says, “Weed Eater”.");
        commentList3.Add(comment7);
        commentList3.Add(comment8);
        commentList3.Add(comment9);

        List<Video> videoList = new List<Video>();
        videoList.Add(video1);
        videoList.Add(video2);
        videoList.Add(video3);

        Console.WriteLine();
        foreach (Video video in videoList)
        {
            Console.WriteLine();
            Console.WriteLine();
            video.DisplayTitle();
            video.DisplayAuthor();
            video.DisplayLength();
            int comment_count = video.GetComments().Count();
            Console.WriteLine($"{comment_count} comments");
            
            Console.WriteLine();
            List<Comment> commentList = video.GetComments();
            foreach (Comment comment in commentList)
            {
                comment.DisplayComment();
                Console.WriteLine();
            }
        }
    }
}