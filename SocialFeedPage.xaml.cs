using System.Collections.ObjectModel;

namespace SampleAppV2;

public partial class SocialFeedPage : ContentPage
{
    public static SocialFeedPage Instance;
    public ObservableCollection<SocialFeed> SocialFeeds { get; set; }

    public SocialFeedPage()
    {
        InitializeComponent();

        SocialFeeds = new ObservableCollection<SocialFeed>();
        BindingContext = this;

        Instance = this;
    }

    private async void OnCreatePostClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CreatePostModal));
    }

    private async void OnPostTapped(object sender, TappedEventArgs e)
{
    if (e.Parameter is SocialFeed selectedPost)
    {
        // 🚫 BLOCK PRIVATE POSTS
        if (!selectedPost.IsPublic)
        {
            await DisplayAlert("Private Post", "You cannot view this post.", "OK");
            return;
        }

        PostDetailModal.SelectedPost = selectedPost;

        await Shell.Current.GoToAsync(nameof(PostDetailModal));
    }
}
}