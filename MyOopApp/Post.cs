namespace MyOopApp;

public class Post
{
    private List<string> comments = new List<string>();
    private int likes = 0;
    private string ?text;

    public void SetPost(string text)
    {
        this.text = text;
    }
    public void AddLike()
    {
        likes++;
    }
    public void AddComment(string comment)
    {
        comments.Add(comment);
    }
    public void GetInfo()
    {
        Console.WriteLine($"Post has this text \"{text}\".");
        Console.WriteLine($"The post has {likes} likes.");
        Console.WriteLine("All the comment:");
        foreach (var item in comments)
        {
            Console.WriteLine(item);
        }
    }
}
