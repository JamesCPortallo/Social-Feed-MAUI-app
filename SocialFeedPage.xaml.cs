using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class SocialFeedPage : ContentPage
{
    public static SocialFeedPage Instance;

    public ObservableCollection<SocialFeed> SocialFeeds { get; set; }
    private DatabaseService _db;

    //private readonly DatabaseService _db;

    public SocialFeedPage()
    {
        InitializeComponent();

        _db = new DatabaseService();

        SocialFeeds = new ObservableCollection<SocialFeed>();
        BindingContext = this;

        Instance = this;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            if (_db == null)
                _db = new DatabaseService();

            await _db.Init();

            var posts = await _db.GetPostsAsync();

            SocialFeeds.Clear();
            foreach (var post in posts)
                SocialFeeds.Add(post);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.ToString());

            await DisplayAlert("CRASH", ex.ToString(), "OK");
        }
    }

    private async void OnCreatePostClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreatePostModal));
    }

    private async void OnPostTapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is SocialFeed selectedPost)
        {
            if (!selectedPost.IsPublic)
            {
                await DisplayAlert("Private Post", "You cannot view this post.", "OK");
                return;
            }

            PostDetailModal.SelectedPost = selectedPost;

            await Shell.Current.GoToAsync(nameof(PostDetailModal));
        }
    }
    private async void OnDeletePostClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var post = button?.CommandParameter as SocialFeed;

        if (post == null) return;

        bool confirm = await DisplayAlert("Delete", "Delete this post?", "Yes", "No");
        if (!confirm) return;

        await _db.DeletePostAsync(post);

        SocialFeeds.Remove(post);
    }
}