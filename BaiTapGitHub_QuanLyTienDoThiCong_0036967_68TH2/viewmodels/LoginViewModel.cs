using System;
using System.ComponentModel;
using System.Windows.Input;

public class LoginViewModel : INotifyPropertyChanged
{
    // 1. D? li?u (Properties)
    public string Username { get; set; }
    public string Password { get; set; }

    // 2. L?nh (Command)
    public ICommand LoginCmd => new RelayCommand(() => {
        if (Username == "admin" && Password == "123")
            System.Windows.MessageBox.Show("OK!");
        else
            System.Windows.MessageBox.Show("Sai r?i!");
    });

    public event PropertyChangedEventHandler PropertyChanged;
}

// L?p h? tr? ?? nút b?m hi?u ???c l?nh t? ViewModel
public class RelayCommand : ICommand
{
    private Action _act;
    public RelayCommand(Action act) => _act = act;
    public bool CanExecute(object p) => true;
    public void Execute(object p) => _act();
    public event EventHandler CanExecuteChanged;
}