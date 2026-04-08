
using System.Collections.ObjectModel;
namespace SampleAppV2;

public partial class SocialFeedPage : ContentPage
{

	public ObservableCollection<SocialFeed> SocialFeeds { get; set; }


    public SocialFeedPage()
	{
		InitializeComponent();


		SocialFeeds = new ObservableCollection<SocialFeed> 
		{ 
		
			new SocialFeed { Author = "Andrei", Caption = "Hello World", PublishedDateTime = "30 Minutes age", IsPublic = true},

            new SocialFeed { Author = "Kurt", Caption = "Lorem ipsum dolor sit amet consectetur, adipisicing elit. Laboriosam qui rerum similique quam quod praesentium earum. Odio harum iure consequuntur repellendus aut?", PublishedDateTime = "30 Minutes age", IsPublic = true}
        };

        BindingContext = this;
    }


}