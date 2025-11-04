using System;
using System.Windows.Input;

namespace TableauChef.Helpers
{
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        // Constructeur principal qui accepte Action<object?>
        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        // Constructeur surchargé qui accepte Action (sans paramètre)
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
            : this(
                p => execute(),
                canExecute != null ? p => canExecute() : null
            )
        {
            if (execute == null)
                throw new ArgumentNullException(nameof(execute));
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public void Execute(object? parameter) => _execute(parameter);

        public event EventHandler? CanExecuteChanged;

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}