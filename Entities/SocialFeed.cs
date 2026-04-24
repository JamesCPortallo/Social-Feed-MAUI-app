using SQLite;

public class Comment
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int PostId { get; set; }

    public string Author { get; set; }
    public string Text { get; set; }
    public DateTime Date { get; set; }

    public string DateFormatted => Date.ToString("MMM dd, HH:mm");
}

public class SocialFeed
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }   // 🔥 THIS MUST EXIST

    public string Author { get; set; }
    public string Caption { get; set; }
    public DateTime PublishedDateTime { get; set; }
    public bool IsPublic { get; set; }
    public string ImagePath { get; set; }
    public string VisibilityText => IsPublic ? "PUBLIC" : "PRIVATE";

}