using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class PostDetailModal : ContentPage
{
    // 🔥 STATIC HOLDER
    public static SocialFeed SelectedPost { get; set; }

    private DatabaseService _db = new DatabaseService();

    public ObservableCollection<Comment> Comments { get; set; }

    public PostDetailModal()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _db.Init();

        if (SelectedPost != null)
        {
            var dbComments = await _db.GetCommentsAsync(SelectedPost.Id);

            Comments = new ObservableCollection<Comment>(dbComments);

            BindingContext = new
            {
                SelectedPost.Author,
                SelectedPost.Caption,
                SelectedPost.PublishedDateTime,
                SelectedPost.ImagePath, // 🔥 ADD THIS
                Comments
            };
        }
    }



    private async void OnSendClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentEntry.Text))
            return;

        var newComment = new Comment
        {
            PostId = SelectedPost.Id,
            Author = "You",
            Text = CommentEntry.Text,
            Date = DateTime.Now
        };

        await _db.AddCommentAsync(newComment);

        Comments.Add(newComment);

        CommentEntry.Text = string.Empty;
    }
}