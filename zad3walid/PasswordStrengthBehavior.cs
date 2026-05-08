using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3walid
{
    
        public class PasswordStrengthBehavior : Behavior<Entry>

        {

            public static readonly BindableProperty StrengthLabelProperty =

             BindableProperty.Create(

              "StrengthLabel",

              typeof(Label),

              typeof(PasswordStrengthBehavior),

              null);



            public Label StrengthLabel

            {

                get { return (Label)GetValue(StrengthLabelProperty); }

                set { SetValue(StrengthLabelProperty, value); }

            }



            protected override void OnAttachedTo(Entry entry)

            {

                entry.TextChanged += OnEntryTextChanged;

                base.OnAttachedTo(entry);

            }



            protected override void OnDetachingFrom(Entry entry)

            {

                entry.TextChanged -= OnEntryTextChanged;

                base.OnDetachingFrom(entry);

            }



            private void OnEntryTextChanged(object sender, TextChangedEventArgs e)

            {

                string password = e.NewTextValue ?? string.Empty;

                string strength = EvaluatePasswordStrength(password);



                if (StrengthLabel != null)

                {

                    StrengthLabel.Text = strength;



                    // Zmień kolor w zależności od siły 

                    if (strength == "Słabe")

                        StrengthLabel.TextColor = Colors.Red;

                    else if (strength == "Średnie")

                        StrengthLabel.TextColor = Colors.Orange;

                    else if (strength == "Silne")

                        StrengthLabel.TextColor = Colors.Green;

                }

            }



            private string EvaluatePasswordStrength(string password)

            {

                if (string.IsNullOrEmpty(password))

                    return "";



                bool hasDigit = password.Any(c => char.IsDigit(c));

                bool hasUpperCase = password.Any(c => char.IsUpper(c));



                if (password.Length < 8)

                    return "Słabe";

                else if (hasDigit && hasUpperCase)

                    return "Silne";

                else if (hasDigit)

                    return "Średnie";

                else

                    return "Słabe";

            }

        }
    }

/*
******************************************************************************** 
nazwa           OnAttachedTo


opis            funkcja wywoływana w momencie podłączenia pod kontrolkę

parametry       Entry entry

opis            entry: obiekt w xaml do którego podłączamy zdarzenie

zwracany typ    brak

***********************************************************************************
nazwa           OnDetachingFrom


opis            funkcja wywoływana w momencie odłączenia od kontrolki

parametry       Entry entry

opis            entry: obiekt w xaml do którego podłączamy zdarzenie

zwracany typ    brak
***********************************************************************************
nazwa           OnEntryTextChanged


opis            funkcja która aktualizuje kolor etykiety w czasie rzeczywistym 
                na podstawie siły hasła

parametry       object sender , TextChangedEventArgs e

opis            sender: obiekt który wywołał zdarzenie ; e: informacje o zdarzeniu

 zwracany typ    brak
 ***********************************************************************************
nazwa           EvaluatePasswordStrength


opis            funkcja oseniająca siłę hasła

parametry       string password

opis            hasło w postaci tekstu
 
zwracany typ    string
 
 
 
 
 
 
 */