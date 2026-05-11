using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PasswordGenerator.Core;
using Core = PasswordGenerator.Core;

namespace PasswordGenerator.App;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly Core.PasswordGenerator _generator = new();
    private string _separator = "-";

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => Regenerate();
    }

    private void Mode_Checked(object sender, RoutedEventArgs e)
    {
        if (CharacterOptions is null || PassphraseOptions is null) return;

        bool characters = ModeCharacters.IsChecked == true;
        CharacterOptions.Visibility  = characters ? Visibility.Visible : Visibility.Collapsed;
        PassphraseOptions.Visibility = characters ? Visibility.Collapsed : Visibility.Visible;

        if (HumorousNotice is not null)
        {
            string? notice = null;
            if (ModeHumorous.IsChecked == true)
            {
                notice = "Heads up: PG-13 toilet humor. Funny, but probably don't use it for your work email.";
            }
            else if (ModeRude.IsChecked == true)
            {
                notice = "Warning: R-rated profanity. Strong language, no slurs. Definitely NSFW.";
            }
            else if (ModeInappropriate.IsChecked == true)
            {
                notice = "Warning: NSFW. Crude sexual + scatological language. Use only where appropriate.";
            }
            else if (ModeCaveman.IsChecked == true)
            {
                notice = "Ugg make password. Password good. Smash keys, get phrase.";
            }

            HumorousNotice.Text = notice ?? string.Empty;
            HumorousNotice.Visibility = notice is null ? Visibility.Collapsed : Visibility.Visible;
        }

        Regenerate();
    }

    private void LengthSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (LengthValue is null) return;
        LengthValue.Text = ((int)e.NewValue).ToString();
        Regenerate();
    }

    private void WordsSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (WordsValue is null) return;
        WordsValue.Text = ((int)e.NewValue).ToString();
        Regenerate();
    }

    private void Separator_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (SeparatorBox.SelectedItem is ComboBoxItem item && item.Tag is string s)
        {
            _separator = s;
        }
        Regenerate();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e) => Regenerate();

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrEmpty(OutputBox.Text))
        {
            try
            {
                Clipboard.SetText(OutputBox.Text);
                CopyButton.Content = "Copied!";
                var timer = new System.Windows.Threading.DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(1200)
                };
                timer.Tick += (_, _) =>
                {
                    CopyButton.Content = "Copy";
                    timer.Stop();
                };
                timer.Start();
            }
            catch
            {
                // Clipboard can transiently fail when another app holds it.
            }
        }
    }

    private void Regenerate()
    {
        if (OutputBox is null) return;

        try
        {
            var options = BuildOptions();
            string password = _generator.Generate(options);
            OutputBox.Text = password;
            UpdateStrength(password);
        }
        catch (Exception ex)
        {
            OutputBox.Text = string.Empty;
            StrengthLabel.Text = ex.Message;
            StrengthFill.Width = 0;
        }
    }

    private PasswordOptions BuildOptions()
    {
        if (ModeCharacters.IsChecked == true)
        {
            return new PasswordOptions
            {
                Mode = PasswordMode.Characters,
                Length = (int)LengthSlider.Value,
                IncludeLowercase = UseLower.IsChecked == true,
                IncludeUppercase = UseUpper.IsChecked == true,
                IncludeDigits    = UseDigits.IsChecked == true,
                IncludeSymbols   = UseSymbols.IsChecked == true,
                ExcludeAmbiguous = ExcludeAmbiguous.IsChecked == true
            };
        }

        PasswordMode mode;
        if (ModeCaveman.IsChecked == true)
        {
            mode = PasswordMode.CavemanPassphrase;
        }
        else if (ModeInappropriate.IsChecked == true)
        {
            mode = PasswordMode.InappropriatePassphrase;
        }
        else if (ModeRude.IsChecked == true)
        {
            mode = PasswordMode.RudePassphrase;
        }
        else if (ModeHumorous.IsChecked == true)
        {
            mode = PasswordMode.HumorousPassphrase;
        }
        else
        {
            mode = PasswordMode.Passphrase;
        }

        return new PasswordOptions
        {
            Mode = mode,
            WordCount = (int)WordsSlider.Value,
            Separator = _separator,
            CapitalizeWords = CapitalizeWords.IsChecked == true,
            AppendNumber    = AppendNumber.IsChecked == true
        };
    }

    private void UpdateStrength(string password)
    {
        var strength = PasswordStrengthEstimator.Estimate(password);

        // 0..1 scale, where 128 bits ~= "max" for the visual bar.
        double normalized = Math.Min(1.0, strength.EntropyBits / 128.0);

        // The bar lives inside a container so its parent ActualWidth is what we scale against.
        if (StrengthFill.Parent is FrameworkElement parent)
        {
            StrengthFill.Width = Math.Max(2, parent.ActualWidth * normalized);
        }

        StrengthLabel.Text = $"{strength.Label} ({strength.EntropyBits:0} bits)";
        StrengthLabel.Foreground = strength.Level switch
        {
            PasswordStrengthLevel.VeryWeak  => new SolidColorBrush(Color.FromRgb(0xF3, 0x8B, 0xA8)),
            PasswordStrengthLevel.Weak      => new SolidColorBrush(Color.FromRgb(0xFA, 0xB3, 0x87)),
            PasswordStrengthLevel.Fair      => new SolidColorBrush(Color.FromRgb(0xF9, 0xE2, 0xAF)),
            PasswordStrengthLevel.Strong    => new SolidColorBrush(Color.FromRgb(0xA6, 0xE3, 0xA1)),
            PasswordStrengthLevel.VeryStrong=> new SolidColorBrush(Color.FromRgb(0x94, 0xE2, 0xD5)),
            _ => Brushes.White
        };

        StrengthFill.Background = StrengthLabel.Foreground;
    }
}
