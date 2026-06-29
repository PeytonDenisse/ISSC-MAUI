namespace TDMPW_2P_P01;

public partial class PersonajePrincipal : ContentPage
{
	public PersonajePrincipal()
	{
		InitializeComponent();


	}

	 private void DislikeButton_Clicked(object sender, EventArgs e)
        {
            FeedbackLabel.Text = "No me gustó el personaje";
        }

        // Evento para cuando se presiona el botón "Like"
        private void LikeButton_Clicked(object sender, EventArgs e)
        {
            FeedbackLabel.Text = "Me gustó el personaje";
        }
}