using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

public class SignInViewModel : INotifyPropertyChanged, IDataErrorInfo
{
    private string _email;
    private string _password;

    public string Email
    {
        get => _email;
        set { _email = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string Error => null;

    public string this[string columnName]
    {
        get
        {
            switch (columnName)
            {
                case nameof(Email):
                    if (string.IsNullOrWhiteSpace(Email))
                        return "Email is required.";
                    if (!Regex.IsMatch(Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                        return "Invalid email format.";
                    break;
                case nameof(Password):
                    if (string.IsNullOrWhiteSpace(Password))
                        return "Password is required.";
                    if (Password.Length < 6)
                        return "Password must be at least 6 characters.";
                    break;
            }
            return null;
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}