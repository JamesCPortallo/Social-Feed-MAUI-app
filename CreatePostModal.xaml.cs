using Microsoft.Maui.Storage;

namespace SampleAppV2;


public partial class CreatePostModal : ContentPage
{
    public event Action<SocialFeed> PostCreated;

    public CreatePostModal()
    {
        InitializeComponent();
    }
    string selectedImagePath;
    private async void OnPickImageClicked(object sender, EventArgs e)
{
    var result = await FilePicker.PickAsync(new PickOptions
    {
        PickerTitle = "Select Image",
        FileTypes = FilePickerFileType.Images
    });

    if (result != null)
    {
        selectedImagePath = result.FullPath;

        PreviewImage.Source = selectedImagePath;
        PreviewImage.IsVisible = true;
    }
}

private async void OnPostClicked(object sender, EventArgs e)
{
    var newPost = new SocialFeed
    {
        Author = AuthorEntry.Text,
        Caption = CaptionEditor.Text,
        PublishedDateTime = DateTime.Now,
        IsPublic = IsPublicSwitch.IsToggled,
        ImagePath = selectedImagePath // 🔥 NEW
    };

    SocialFeedPage.Instance?.SocialFeeds.Add(newPost);

    await Shell.Current.GoToAsync("..");
}

private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}