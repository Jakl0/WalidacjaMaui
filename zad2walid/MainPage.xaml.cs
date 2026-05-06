using System;
using Microsoft.Maui.Graphics;
namespace zad2walid
{
    public partial class MainPage : ContentPage
    {
        bool passValid, mailValid = false;

        public MainPage()
        {
            InitializeComponent();
        }
        
        void OnEmailTextChanged(object sender, TextChangedEventArgs e)
        {
            

            if (!string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                if (EmailEntry.Text.Contains('@')&& EmailEntry.Text.Contains('.'))
                {
                    mailValid = true;
                    EmailErrorLabel.IsVisible = false;
                }
                else
                {
                    mailValid = false;
                    EmailErrorLabel.IsVisible = true;
                }
            }
            else
            {
                mailValid = false;
                EmailErrorLabel.IsVisible = false;
            }
            UpdateLoginButtonColor();
        }
        void OnPasswordTextChanged(object sender, TextChangedEventArgs e)
        {
            
            if (!string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                if (PasswordEntry.Text.Length >= 6)
                {
                    passValid = true;
                    PasswordErrorLabel.IsVisible = false;
                }
                else
                {
                    passValid = false;
                    PasswordErrorLabel.IsVisible = true;
                }
            }
            else
            {
                passValid = false;
                PasswordErrorLabel.IsVisible = false;
            }
            UpdateLoginButtonColor();
        }
        void OnLoginClicked(object sender, EventArgs e)
        {
            if (passValid && mailValid)
            {
                DisplayAlert("Zalogowano pomyślnie!", "😎😎😎", "👍👍👍");
            }
        }
        void UpdateLoginButtonColor()
        {
            if (passValid && mailValid)
            {
                LoginButton.Background = Color.FromHex("#22B14C");
               
            }
            else
            {
                
                LoginButton.Background = Color.FromHex("#808080");
            }
        }
    }
}
