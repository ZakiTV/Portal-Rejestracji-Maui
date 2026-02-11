namespace Portal_Rejestracji
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private void ConfirmButton_Clicked(object sender, EventArgs e)
        {
            string email = string.Empty;
            if (Email_Field.Text != null)
                email = Email_Field.Text;

            string password = string.Empty;
            if (PasswordField.Text != null)
                password = PasswordField.Text;

            string repeatpassword = string.Empty;
            if (RepeatPasswordField.Text != null)
                repeatpassword = RepeatPasswordField.Text;

            bool isEmailCorrect;
            if (email.Contains('@'))
                isEmailCorrect = true;
            else
                isEmailCorrect = false;
            if (isEmailCorrect)
            {
                if (password == repeatpassword)
                    AlertLabel.Text = "Witaj  " + email;
                else
                    AlertLabel.Text = "Hasła się różnią";
            }
            else AlertLabel.Text = "Nieprawidłowy adres e-mail";

        }
    }
}
